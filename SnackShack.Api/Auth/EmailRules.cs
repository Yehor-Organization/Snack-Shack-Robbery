using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using SnackShack.Api.Admin;
using SnackShack.Api.Data;

namespace SnackShack.Api.Auth;

/// <summary>
/// Settings for an email that outlive its account (web admin › Email rules, as in Gym Book): whatever account has the
/// email now or later gets them, at sign-up, sign-in and every session refresh (<see cref="EmailRules"/>), so one deleted
/// and made again (the stores' reviewers do that with the test account) is set up again straight away. Each setting only
/// adds to the account: taking it off the rule leaves the account as it is.
/// </summary>
public class EmailRule
{
    /// <summary>The email as Identity normalises it (upper case, trimmed): what accounts are matched by.</summary>
    public string NormalizedEmail { get; set; } = "";
    /// <summary>The email as typed when added, to show.</summary>
    public string Email { get; set; } = "";
    /// <summary>Why it's here ("App Store review account").</summary>
    public string? Note { get; set; }
    /// <summary>Never asked to verify the email: the account is marked verified.</summary>
    public bool SkipVerification { get; set; }
    /// <summary>The account is disabled: it can't sign in, and an account made with the email can't either.</summary>
    public bool Disabled { get; set; }
    /// <summary>Web admin roles the account always has (comma-separated names); null for none.</summary>
    public string? AdminRoles { get; set; }
    public DateTimeOffset AddedAt { get; set; }
    /// <summary>The admin who added it (their user id); null once they're gone.</summary>
    public string? AddedBy { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public IReadOnlyList<string> RoleNames => AdminRoles is { Length: > 0 } r ? r.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) : [];

    public static string Normalize(string email) => email.Trim().ToUpperInvariant();
}

/// <summary>A disabled account: locked out until a date nobody reaches (an ordinary lockout lasts minutes).</summary>
public static class AccountStatus
{
    public static readonly DateTimeOffset DisabledUntil = new(9999, 1, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>Lockouts this far out are a disable, not wrong passwords.</summary>
    public static readonly DateTimeOffset DisabledThreshold = new(9000, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static bool IsDisabled(AppUser user) => user.LockoutEnd >= DisabledThreshold;
}

/// <summary>Thrown when an email rule disables the account being signed in; answered as 403 (see <see cref="AccountDisabledFilter"/>).</summary>
public class AccountDisabledException() : Exception("This account has been disabled.");

/// <summary>
/// Applies an email's rule (<see cref="EmailRule"/>) to the account with it: marks it verified, gives roles (never less
/// than it has), gives the admin roles, or disables it. Run before every token is issued, and when a rule is saved.
/// </summary>
public class EmailRules(ApiDbContext db, AdminAccess admins)
{
    /// <summary>
    /// The rule for <paramref name="user"/>'s email applied to it (saved). Throws <see cref="AccountDisabledException"/>
    /// when the rule disables it, after signing it out everywhere.
    /// </summary>
    public async Task ApplyAsync(AppUser user, CancellationToken ct = default)
    {
        if (user.NormalizedEmail is not { Length: > 0 } key
            || await db.EmailRules.AsNoTracking().FirstOrDefaultAsync(r => r.NormalizedEmail == key, ct) is not { } rule)
            return;
        await ApplyAsync(rule, user, ct);
    }

    /// <summary><paramref name="rule"/> applied to <paramref name="user"/> (saved).</summary>
    public async Task ApplyAsync(EmailRule rule, AppUser user, CancellationToken ct = default)
    {
        if (rule.SkipVerification && !user.EmailConfirmed)
        {
            await db.Users.Where(u => u.Id == user.Id).ExecuteUpdateAsync(u => u.SetProperty(x => x.EmailConfirmed, true), ct);
            user.EmailConfirmed = true;
        }
        if (rule.RoleNames.Count > 0)
        {
            var known = await admins.RolesAsync(ct);
            var has = await db.AdminUserRoles.Where(r => r.UserId == user.Id).Select(r => r.RoleName).ToListAsync(ct);
            var missing = rule.RoleNames.Where(n => known.ContainsKey(n) && !has.Contains(n, StringComparer.OrdinalIgnoreCase)).ToList();
            if (missing.Count > 0)
            {
                await db.AdminUserRoles.AddRangeAsync(missing.Select(n => new AdminUserRole { UserId = user.Id, RoleName = known[n].Name }), ct);
                await db.SaveChangesAsync(ct);
                admins.UserChanged(user.Id);
            }
        }
        if (rule.Disabled)
        {
            if (!AccountStatus.IsDisabled(user))
            {
                await db.Users.Where(u => u.Id == user.Id).ExecuteUpdateAsync(u => u
                    .SetProperty(x => x.LockoutEnabled, true)
                    .SetProperty(x => x.LockoutEnd, AccountStatus.DisabledUntil), ct);
                user.LockoutEnabled = true;
                user.LockoutEnd = AccountStatus.DisabledUntil;
            }
            await db.RefreshTokens.Where(t => t.UserId == user.Id && t.RevokedAt == null)
                .ExecuteUpdateAsync(t => t.SetProperty(x => x.RevokedAt, DateTimeOffset.UtcNow), ct);
            throw new AccountDisabledException();
        }
    }
}

/// <summary>Answers <see cref="AccountDisabledException"/> as a 403 refusal, not a server error.</summary>
public class AccountDisabledFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not AccountDisabledException e)
            return;
        context.Result = new ObjectResult(new ProblemDetails { Status = StatusCodes.Status403Forbidden, Title = e.Message }) { StatusCode = StatusCodes.Status403Forbidden };
        context.ExceptionHandled = true;
    }
}
