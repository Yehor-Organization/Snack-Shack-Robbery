using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SnackShack.Api.Admin;
using SnackShack.Api.Data;

namespace SnackShack.Api.Auth;

/// <summary>Data__Path: the folder for the few files kept outside the database (keys).</summary>
public class DataOptions
{
    public string Path { get; set; } = "data";
}

/// <summary>Jwt__* in .env. Only the signing key is usually set; the rest have defaults.</summary>
public class JwtOptions
{
    public const string Issuer = "snackshackrobbery-api";
    public const string Audience = "snackshackrobbery-admin";

    /// <summary>HMAC-SHA256 key, at least 32 characters. Empty: a random key, made once and kept in the data volume.</summary>
    public string SigningKey { get; set; } = "";

    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 30;

    /// <summary>Fails startup rather than running with lifetimes that make no sense.</summary>
    public void Validate()
    {
        if (AccessTokenMinutes is < 1 or > 60 || RefreshTokenDays is < 1 or > 90)
            throw new InvalidOperationException("Jwt token lifetimes are out of range.");
    }
}

/// <summary>The key access tokens are signed with: Jwt__SigningKey, or one made once and kept in the data volume.</summary>
public class JwtKey
{
    public JwtKey(JwtOptions jwt, DataOptions data, ILogger<JwtKey> log) => Key = new SymmetricSecurityKey(LoadOrCreate(jwt, data, log));

    public SymmetricSecurityKey Key { get; }

    /// <summary>
    /// Jwt__SigningKey when it's long enough; otherwise a random one kept in the data volume, so
    /// sessions outlive a restart.
    /// </summary>
    static byte[] LoadOrCreate(JwtOptions jwt, DataOptions data, ILogger log)
    {
        if (jwt.SigningKey.Trim() is { Length: >= 32 } configured)
            return Encoding.UTF8.GetBytes(configured);
        if (jwt.SigningKey.Trim().Length > 0)
            log.LogWarning("Jwt__SigningKey is shorter than 32 characters; using the key kept in the data folder instead.");

        Directory.CreateDirectory(data.Path);
        var path = System.IO.Path.Combine(data.Path, "jwt-signing.key");
        if (File.Exists(path))
            return Convert.FromBase64String(File.ReadAllText(path).Trim());
        var key = RandomNumberGenerator.GetBytes(64);
        File.WriteAllText(path, Convert.ToBase64String(key));
        return key;
    }
}

/// <summary>
/// Issues short-lived JWT access tokens and opaque, rotating refresh tokens. Refresh tokens are stored only as hashes;
/// presenting one that was already rotated is treated as theft and revokes the whole family.
/// </summary>
public class TokenService(JwtOptions options, JwtKey key, ApiDbContext db, TimeProvider clock, IConfiguration config, AdminAccess admins,
    EmailRules rules)
{
    public async Task<AuthResponse> IssueAsync(AppUser user, Guid? familyId = null, CancellationToken ct = default)
    {
        // The email's rule (web admin › Email rules): verified, roles, or disabled (throws, answered 403).
        await rules.ApplyAsync(user, ct);
        // A bootstrap email whose account was made after startup (AdminBootstrapper only sees accounts that existed then).
        if (AdminBootstrapper.IsBootstrapEmail(config, user.Email) && !await db.AdminUserRoles.AnyAsync(r => r.UserId == user.Id, ct))
        {
            db.AdminUserRoles.Add(new AdminUserRole { UserId = user.Id, RoleName = AdminRoles.SuperAdmin });
            await db.SaveChangesAsync(ct);
            admins.UserChanged(user.Id);
        }
        var now = clock.GetUtcNow();
        var accessExpires = now.AddMinutes(options.AccessTokenMinutes);
        var claims = new Dictionary<string, object>
        {
            [JwtRegisteredClaimNames.Sub] = user.Id,
            [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N"),
            [AuthPolicies.EmailVerifiedClaim] = user.EmailConfirmed ? "true" : "false",
        };
        // Their web admin roles (one claim each), read on every sign-in and refresh. They only say it's an admin: what
        // their roles allow is looked up on each request (AdminAccess), so a change takes effect at once.
        if (await admins.OfUserAsync(user.Id, ct) is { } roles)
            claims[AuthPolicies.RoleClaim] = roles.Names.Count == 1 ? roles.Names[0] : roles.Names.ToArray();
        var accessToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtOptions.Issuer,
            Audience = JwtOptions.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = accessExpires.UtcDateTime,
            Claims = claims,
            SigningCredentials = new SigningCredentials(key.Key, SecurityAlgorithms.HmacSha256),
        });

        var refreshToken = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
        var refreshExpires = now.AddDays(options.RefreshTokenDays);
        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = Hash(refreshToken),
            FamilyId = familyId ?? Guid.NewGuid(),
            CreatedAt = now,
            ExpiresAt = refreshExpires,
        });
        await db.SaveChangesAsync(ct);

        return new AuthResponse(user.Id, user.Email ?? "", accessToken, accessExpires, refreshToken, refreshExpires, user.EmailConfirmed);
    }

    /// <summary>Exchanges a refresh token for a new pair. Returns null for anything invalid, expired, revoked or reused.</summary>
    public async Task<AuthResponse?> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow();
        var hash = Hash(refreshToken);
        var stored = await db.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (stored == null)
            return null;

        if (stored.RevokedAt != null)
        {
            // A token that was already exchanged is being replayed: someone else may hold this session.
            await RevokeFamilyAsync(stored.FamilyId, ct);
            return null;
        }
        if (stored.ExpiresAt <= now)
            return null;

        // Claim the token atomically so two concurrent refreshes with the same token can't both succeed.
        var claimed = await db.RefreshTokens
            .Where(t => t.Id == stored.Id && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);
        if (claimed == 0)
        {
            await RevokeFamilyAsync(stored.FamilyId, ct);
            return null;
        }

        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == stored.UserId, ct);
        if (user == null || (user.LockoutEnd != null && user.LockoutEnd > now))
            return null;
        return await IssueAsync(user, stored.FamilyId, ct);
    }

    /// <summary>Signs out the session <paramref name="refreshToken"/> belongs to. Unknown tokens are ignored.</summary>
    public async Task RevokeAsync(string refreshToken, CancellationToken ct = default)
    {
        var hash = Hash(refreshToken);
        var familyId = await db.RefreshTokens.Where(t => t.TokenHash == hash).Select(t => (Guid?)t.FamilyId).FirstOrDefaultAsync(ct);
        if (familyId is { } family)
            await RevokeFamilyAsync(family, ct);
    }

    /// <summary>Signs the user out everywhere, e.g. after the password changed.</summary>
    public Task RevokeAllAsync(string userId, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow();
        return db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);
    }

    Task RevokeFamilyAsync(Guid familyId, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        return db.RefreshTokens
            .Where(t => t.FamilyId == familyId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);
    }

    static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}

public static class AuthPolicies
{
    /// <summary>In the access token: "true" once the account's email is verified. The admin endpoints require it.</summary>
    public const string EmailVerifiedClaim = "email_verified";

    /// <summary>Signed in, verified or not: for the account endpoints, where the email gets verified.</summary>
    public const string AnyAccount = "any-account";

    /// <summary>In the access token of admins only: the names of their web admin roles (AdminUserRole).</summary>
    public const string RoleClaim = "role";

    /// <summary>The web admin's endpoints: anyone with an admin role and a verified email.</summary>
    public const string AdminAccess = "admin-access";
}

/// <summary>
/// What sign-in, sign-up, a refresh, a password reset or change answers (the web admin kit's identityAuth reads it).
/// <see cref="IsNew"/>: the account was made by this request (signing up, or a first Google, Apple or Microsoft sign-in),
/// so the app shows its first-run setup.
/// </summary>
public record AuthResponse(
    string UserId,
    string Email,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    bool EmailVerified,
    bool IsNew = false);

/// <summary>The least a password can be: length over composition rules (NIST SP 800-63B); lockout and rate limits handle guessing.</summary>
public static class AuthLimits
{
    public const int MinPasswordLength = 8;
}

public record RegisterRequest(string Email, string Password);
public record LoginRequest(string Email, string Password);
public record RefreshRequest(string RefreshToken);
public record ExternalSignInRequest(string IdToken);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string Code, string NewPassword);
public record VerifyEmailRequest(string Code);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

/// <summary>Your own account (GET api/account).</summary>
public record AccountResponse(string UserId, string Email, DateTimeOffset CreatedAt, bool HasPassword, bool EmailVerified, List<string> Logins);
