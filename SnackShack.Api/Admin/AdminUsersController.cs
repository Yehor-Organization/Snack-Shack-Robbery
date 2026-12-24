using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnackShack.Api.Auth;
using SnackShack.Api.Controllers;
using SnackShack.Api.Data;
using SnackShack.Api.Game;
using SnackShack.Shared;

namespace SnackShack.Api.Admin;

/// <summary>One account in the web admin's Players list.</summary>
/// <param name="Disabled">Disabled by an admin (or an email rule); <paramref name="LockedOut"/>: locked for a while after wrong passwords.</param>
public record AdminUserRow(string Id, string Email, DateTimeOffset CreatedAt, bool EmailVerified, bool Disabled, bool LockedOut,
    int Cash, int Unlocked, bool Paying, List<string> Roles, List<string> Logins, DateTimeOffset? LastActiveAt);

/// <summary>An account's page: how it signs in, its game, and what was given, bought and done.</summary>
public record AdminUserDetail(AdminUserRow User, bool HasPassword, int ActiveSessions, bool IsSelf, PlayerState? Game, string Platform, string AppVersion,
    DateTimeOffset? SyncedAt, List<AdminGrantRow> Grants, List<AdminPurchaseRow> Purchases, List<AdminOpRow> Ops, List<AdminPiece> Pieces);

public record AdminGrantRow(string Source, int Cash, int Sugar, string Note, DateTimeOffset At);
public record AdminPurchaseRow(Guid Id, string? UserId, string? Email, string Store, string ProductId, string? OrderId, int Cash, bool Test, DateTimeOffset At, DateTimeOffset? RefundedAt);
public record AdminOpRow(string Kind, string Target, int Amount, DateTimeOffset At, string? Error);
public record AdminPiece(string Id, string Name, string Slot);

public record SetDisabledRequest(bool Disabled);
public record SetEmailVerifiedRequest(bool Verified);
public record GiveRequest(int Cash, int Sugar, string? Note);
public record SetPieceRequest(string Piece, bool Owned);

/// <summary>
/// Every account, and what an admin can do about it (as in Gym Book's admin). Admins can't act on themselves (so nobody
/// locks themselves out); only a SuperAdmin can act on another admin's account.
/// </summary>
[ApiController]
[Route("api/admin/users")]
[Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.Users)]
public class AdminUsersController(
    ApiDbContext db,
    UserManager<AppUser> users,
    TokenService tokens,
    EmailSender email,
    Players players,
    AdminAccess access,
    TimeProvider time,
    ILogger<AdminUsersController> log) : ControllerBase
{
    const int ListLimit = 300;

    /// <summary>
    /// Newest first. <paramref name="q"/> matches the email; <paramref name="filter"/> is admins, paying, disabled,
    /// unverified, new (joined in the last 7 days), active (signed in or refreshed in the last 7 days) or inactive (not in 30).
    /// </summary>
    [HttpGet]
    public async Task<List<AdminUserRow>> List([FromQuery] string? q, [FromQuery] string? filter, CancellationToken ct)
    {
        var now = time.GetUtcNow();
        var weekAgo = now.AddDays(-7);
        var monthAgo = now.AddDays(-30);
        IQueryable<AppUser> query = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pattern = $"%{q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            query = query.Where(u => EF.Functions.ILike(u.Email!, pattern));
        }
        query = filter switch
        {
            "admins" => query.Where(u => db.AdminUserRoles.Any(r => r.UserId == u.Id)),
            "paying" => query.Where(u => db.StorePurchases.Any(p => p.UserId == u.Id && !p.Test && p.RefundedAt == null)),
            "disabled" => query.Where(u => u.LockoutEnd >= AccountStatus.DisabledThreshold),
            "unverified" => query.Where(u => !u.EmailConfirmed),
            "new" => query.Where(u => u.CreatedAt > weekAgo),
            "active" => query.Where(u => db.RefreshTokens.Any(t => t.UserId == u.Id && t.CreatedAt > weekAgo)),
            "inactive" => query.Where(u => !db.RefreshTokens.Any(t => t.UserId == u.Id && t.CreatedAt > monthAgo)),
            _ => query,
        };
        return await RowsAsync(query.OrderByDescending(u => u.CreatedAt).Take(ListLimit), now, ct);
    }

    async Task<List<AdminUserRow>> RowsAsync(IQueryable<AppUser> query, DateTimeOffset now, CancellationToken ct)
    {
        var rows = await query.Select(u => new
            {
                u.Id,
                u.Email,
                u.CreatedAt,
                u.EmailConfirmed,
                u.LockoutEnd,
                Game = db.Players.Where(p => p.UserId == u.Id).Select(p => new { p.Cash, p.Unlocked }).FirstOrDefault(),
                Paying = db.StorePurchases.Any(p => p.UserId == u.Id && !p.Test && p.RefundedAt == null),
                Roles = db.AdminUserRoles.Where(r => r.UserId == u.Id).OrderBy(r => r.RoleName).Select(r => r.RoleName).ToList(),
                Logins = db.UserLogins.Where(l => l.UserId == u.Id).Select(l => l.LoginProvider).ToList(),
                LastActive = db.RefreshTokens.Where(t => t.UserId == u.Id).Max(t => (DateTimeOffset?)t.CreatedAt),
            })
            .ToListAsync(ct);
        return [.. rows.Select(r => new AdminUserRow(r.Id, r.Email ?? "", r.CreatedAt, r.EmailConfirmed,
            r.LockoutEnd >= AccountStatus.DisabledThreshold, r.LockoutEnd > now && r.LockoutEnd < AccountStatus.DisabledThreshold,
            r.Game?.Cash ?? 0, r.Game?.Unlocked ?? 0, r.Paying, r.Roles, r.Logins, r.LastActive))];
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AdminUserDetail>> Get(string id, CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
        if (user == null)
            return NotFoundProblem();
        var now = time.GetUtcNow();
        var row = (await RowsAsync(db.Users.Where(u => u.Id == id), now, ct))[0];
        var sessions = await db.RefreshTokens.Where(t => t.UserId == id && t.RevokedAt == null && t.ExpiresAt > now)
            .Select(t => t.FamilyId).Distinct().CountAsync(ct);
        var player = await db.Players.AsNoTracking().FirstOrDefaultAsync(p => p.UserId == id, ct);
        var grants = await db.PlayerGrants.AsNoTracking().Where(g => g.UserId == id && g.Source != "").OrderByDescending(g => g.At).Take(50)
            .Select(g => new AdminGrantRow(g.Source, g.Cash, g.Sugar, g.Note, g.At)).ToListAsync(ct);
        var bought = await db.StorePurchases.AsNoTracking().Where(p => p.UserId == id).OrderByDescending(p => p.At).Take(100)
            .Select(p => new AdminPurchaseRow(p.Id, p.UserId, user.Email, p.Store, p.ProductId, p.OrderId, p.Cash, p.Test, p.At, p.RefundedAt)).ToListAsync(ct);
        var ops = await db.PlayerOps.AsNoTracking().Where(o => o.UserId == id).OrderByDescending(o => o.ReceivedAt).ThenByDescending(o => o.At).Take(50)
            .Select(o => new AdminOpRow(o.Kind, o.Target, o.Amount, o.At, o.Error)).ToListAsync(ct);
        return new AdminUserDetail(row, user.PasswordHash != null, sessions, id == CallerId, player?.State, player?.Platform ?? "", player?.AppVersion ?? "",
            player?.UpdatedAt, grants, bought, ops, [.. Catalog.Pieces.Select(p => new AdminPiece(p.Id, p.Name, p.Slot.ToString()))]);
    }

    /// <summary>Gives cash and sugar, or takes them (below zero). Allowed on your own account, for trying things out.</summary>
    [HttpPost("{id}/give")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.PlayersEdit)]
    public async Task<IActionResult> Give(string id, GiveRequest request, CancellationToken ct)
    {
        if (Math.Abs((long)request.Cash) > 1_000_000 || Math.Abs((long)request.Sugar) > 500)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "At most 1,000,000 cash and 500 sugar at a time.");
        if (await FindPlayerAsync(id, ct) is { } error)
            return error;
        await players.GrantAsync(id, "admin", request.Cash, request.Sugar, request.Note?.Trim() ?? "", ct);
        log.LogInformation("Admin {Admin} gave {User} {Cash} cash and {Sugar} sugar", CallerId, id, request.Cash, request.Sugar);
        return NoContent();
    }

    /// <summary>Gives one thing to wear or use, or takes it back.</summary>
    [HttpPost("{id}/piece")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.PlayersEdit)]
    public async Task<IActionResult> SetPiece(string id, SetPieceRequest request, CancellationToken ct)
    {
        if (Catalog.Find(request.Piece) == null)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "There's no such thing.");
        if (await FindPlayerAsync(id, ct) is { } error)
            return error;
        await players.SetOwnedAsync(id, request.Piece, request.Owned, ct);
        log.LogInformation("Admin {Admin} set {Piece} of {User} to {Owned}", CallerId, request.Piece, id, request.Owned);
        return NoContent();
    }

    /// <summary>Starts the player's game over. What they bought for real money goes too, so give that back by hand.</summary>
    [HttpPost("{id}/reset")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.PlayersEdit)]
    public async Task<IActionResult> Reset(string id, CancellationToken ct)
    {
        if (await FindPlayerAsync(id, ct) is { } error)
            return error;
        await players.ResetAsync(id, ct);
        log.LogInformation("Admin {Admin} reset the game of {User}", CallerId, id);
        return NoContent();
    }

    async Task<ActionResult?> FindPlayerAsync(string id, CancellationToken ct) =>
        id == CallerId ? null : (await FindTargetAsync(id, ct)).Error;

    /// <summary>Disables (or re-enables) the account. Disabling also signs it out everywhere.</summary>
    [HttpPost("{id}/disabled")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.UsersManage)]
    public async Task<IActionResult> SetDisabled(string id, SetDisabledRequest request, CancellationToken ct)
    {
        var (user, error) = await FindTargetAsync(id, ct);
        if (user == null)
            return error!;
        if (request.Disabled)
        {
            await users.SetLockoutEnabledAsync(user, true);
            await users.SetLockoutEndDateAsync(user, AccountStatus.DisabledUntil);
            await tokens.RevokeAllAsync(user.Id, ct);
        }
        else
        {
            await users.SetLockoutEndDateAsync(user, null);
            await users.ResetAccessFailedCountAsync(user);
        }
        log.LogInformation("Admin {Admin} {Action} account {User}", CallerId, request.Disabled ? "disabled" : "enabled", user.Id);
        return NoContent();
    }

    /// <summary>Marks the email verified or not; it shows in the account's next session refresh.</summary>
    [HttpPost("{id}/email-verified")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.UsersManage)]
    public async Task<IActionResult> SetEmailVerified(string id, SetEmailVerifiedRequest request, CancellationToken ct)
    {
        var (user, error) = await FindTargetAsync(id, ct);
        if (user == null)
            return error!;
        user.EmailConfirmed = request.Verified;
        await users.UpdateAsync(user);
        log.LogInformation("Admin {Admin} set email verified={Verified} on {User}", CallerId, request.Verified, user.Id);
        return NoContent();
    }

    /// <summary>Signs the account out on every device (each at its next session refresh).</summary>
    [HttpPost("{id}/sign-out")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.UsersManage)]
    public async Task<IActionResult> SignOutEverywhere(string id, CancellationToken ct)
    {
        var (user, error) = await FindTargetAsync(id, ct);
        if (user == null)
            return error!;
        await tokens.RevokeAllAsync(user.Id, ct);
        log.LogInformation("Admin {Admin} signed out {User} everywhere", CallerId, user.Id);
        return NoContent();
    }

    /// <summary>Emails the user a password reset code, the same one "Forgot password?" sends.</summary>
    [HttpPost("{id}/password-reset-email")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.UsersManage)]
    public async Task<IActionResult> SendPasswordReset(string id, CancellationToken ct)
    {
        var (user, error) = await FindTargetAsync(id, ct);
        if (user == null)
            return error!;
        if (!email.IsAvailable || user.Email == null)
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: EmailSender.NotSetUp);
        var code = await users.GeneratePasswordResetTokenAsync(user);
        bool sent;
        try
        {
            sent = await email.SendCodeAsync(user.Email, "reset-password", new CodeEmail(
                "Your Snack Shack Robbery password reset code",
                "Reset your password",
                "Open Snack Shack Robbery, tap \"Forgot password?\" on the sign-in screen, enter your email and this code, then choose a new password.",
                code,
                "Snack Shack Robbery support sent this at your request. If you didn't ask for it, you can ignore this email. Your password stays as it is."), ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogError(e, "Couldn't send a password reset email");
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Couldn't send the email. Please try again later.");
        }
        if (!sent)
            return Problem(statusCode: StatusCodes.Status429TooManyRequests, title: email.WaitMessage(user.Email, "reset-password", Response));
        log.LogInformation("Admin {Admin} sent a password reset email to {User}", CallerId, user.Id);
        return NoContent();
    }

    /// <summary>Deletes the account and its game for good, the same as "Delete account" in the app.</summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.UsersDelete)]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var (user, error) = await FindTargetAsync(id, ct);
        if (user == null)
            return error!;
        await tokens.RevokeAllAsync(user.Id, ct);
        var result = await users.DeleteAsync(user);
        access.UserChanged(user.Id);
        if (!result.Succeeded)
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Couldn't delete the account.");
        log.LogInformation("Admin {Admin} deleted account {User}", CallerId, user.Id);
        return NoContent();
    }

    /// <summary>The account to act on, or why not: not found, yourself, or another admin's account (SuperAdmins only).</summary>
    async Task<(AppUser? User, ActionResult? Error)> FindTargetAsync(string id, CancellationToken ct)
    {
        if (id == CallerId)
            return (null, Problem(statusCode: StatusCodes.Status400BadRequest, title: "You can't do this to your own account."));
        var user = await users.FindByIdAsync(id);
        if (user == null)
            return (null, NotFoundProblem());
        if (await access.OfUserAsync(id, ct) != null && (await access.OfAsync(User, ct))?.IsSuperAdmin != true)
            return (null, Problem(statusCode: StatusCodes.Status403Forbidden, title: "Only a SuperAdmin can change another admin's account."));
        return (user, null);
    }

    ObjectResult NotFoundProblem() => Problem(statusCode: StatusCodes.Status404NotFound, title: "User not found.");

    string CallerId => User.FindFirst("sub")?.Value ?? "";
}
