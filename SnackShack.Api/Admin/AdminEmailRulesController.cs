using System.ComponentModel.DataAnnotations;
using SnackShack.Api.Auth;
using SnackShack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SnackShack.Api.Admin;

/// <summary>An email's rule, and the account with the email now (if any).</summary>
public record EmailRuleRow(string Email, string? Note, bool SkipVerification, DateTimeOffset? ProUntil, bool Disabled, IReadOnlyList<string> AdminRoles,
    DateTimeOffset AddedAt, string? AddedBy, DateTimeOffset UpdatedAt, string? UserId, bool? Verified, DateTimeOffset? JoinedAt);

/// <summary>A rule to add, or a rule's new settings (matched by <see cref="Email"/>).</summary>
public record EmailRuleRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [MaxLength(200)] string? Note,
    bool SkipVerification,
    DateTimeOffset? ProUntil,
    bool Disabled,
    IReadOnlyList<string>? AdminRoles);

/// <summary>
/// Email rules: settings kept for an email whatever account has it (no verification, admin roles, disabled), kept
/// apart from the users list and its own actions. A rule is applied to the account with the email when it's saved, and
/// on every sign-up, sign-in and refresh (<see cref="EmailRules"/>), so an account deleted and made again with the email
/// gets it straight away. A setting taken off a rule leaves the account as it is.
/// </summary>
[ApiController]
[Route("api/admin/email-rules")]
[Authorize(Policy = AuthPolicies.AdminAccess)]
[Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.EmailRules)]
public class AdminEmailRulesController(ApiDbContext db, EmailRules rules, AdminAccess access, ILogger<AdminEmailRulesController> log, TimeProvider clock)
    : ControllerBase
{
    /// <summary>Every rule, newest first, with its account's state.</summary>
    [HttpGet]
    public async Task<List<EmailRuleRow>> Get(CancellationToken ct)
    {
        var all = await db.EmailRules.OrderByDescending(e => e.AddedAt).ToListAsync(ct);
        var keys = all.Select(e => e.NormalizedEmail).ToList();
        var accounts = await db.Users.Where(u => u.NormalizedEmail != null && keys.Contains(u.NormalizedEmail))
            .Select(u => new { u.Id, u.NormalizedEmail, u.EmailConfirmed, u.CreatedAt })
            .ToListAsync(ct);
        var adminIds = all.Select(e => e.AddedBy).OfType<string>().Distinct().ToList();
        var admins = await db.Users.Where(u => adminIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.Email, ct);
        return [.. all.Select(e =>
        {
            var account = accounts.FirstOrDefault(a => a.NormalizedEmail == e.NormalizedEmail);
            return new EmailRuleRow(e.Email, e.Note, e.SkipVerification, null, e.Disabled, e.RoleNames, e.AddedAt,
                e.AddedBy is { } by ? admins.GetValueOrDefault(by) ?? by : null, e.UpdatedAt, account?.Id, account?.EmailConfirmed, account?.CreatedAt);
        })];
    }

    /// <summary>Adds a rule for an email, and applies it to its account if there's one.</summary>
    [HttpPost]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.EmailRulesManage)]
    public async Task<IActionResult> Add(EmailRuleRequest request, CancellationToken ct)
    {
        var key = EmailRule.Normalize(request.Email);
        if (await db.EmailRules.AnyAsync(e => e.NormalizedEmail == key, ct))
            return Problem(409, "That email already has a rule: change it in the list.");
        var now = clock.GetUtcNow();
        var rule = new EmailRule { NormalizedEmail = key, Email = request.Email.Trim(), AddedAt = now, AddedBy = CallerId };
        if (await SetAsync(rule, request, null, ct) is { } problem)
            return problem;
        db.EmailRules.Add(rule);
        await db.SaveChangesAsync(ct);
        await ApplyNowAsync(rule, ct);
        log.LogInformation("Admin {Admin} added an email rule for {Email}", CallerId, rule.Email);
        return NoContent();
    }

    /// <summary>Changes a rule's settings, and applies it to its account if there's one.</summary>
    [HttpPut]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.EmailRulesManage)]
    public async Task<IActionResult> Update(EmailRuleRequest request, CancellationToken ct)
    {
        var key = EmailRule.Normalize(request.Email);
        if (await db.EmailRules.FirstOrDefaultAsync(e => e.NormalizedEmail == key, ct) is not { } rule)
            return Problem(404, "There's no rule for that email.");
        var before = new EmailRule { AdminRoles = rule.AdminRoles };
        if (await SetAsync(rule, request, before, ct) is { } problem)
            return problem;
        await db.SaveChangesAsync(ct);
        await ApplyNowAsync(rule, ct);
        log.LogInformation("Admin {Admin} changed the email rule for {Email}", CallerId, rule.Email);
        return NoContent();
    }

    /// <summary>Removes a rule. Its account stays as the rule left it (change it in Users).</summary>
    [HttpDelete]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.EmailRulesManage)]
    public async Task<IActionResult> Remove([FromQuery] string email, CancellationToken ct)
    {
        var key = EmailRule.Normalize(email);
        if (await db.EmailRules.Where(e => e.NormalizedEmail == key).ExecuteDeleteAsync(ct) == 0)
            return NotFound();
        log.LogInformation("Admin {Admin} removed the email rule for {Email}", CallerId, email.Trim());
        return NoContent();
    }

    /// <summary>
    /// <paramref name="request"/>'s settings put in <paramref name="rule"/>, or why not: admin roles need
    /// Manage admin access, SuperAdmin a SuperAdmin; only what changes from <paramref name="before"/> is checked.
    /// </summary>
    async Task<ObjectResult?> SetAsync(EmailRule rule, EmailRuleRequest request, EmailRule? before, CancellationToken ct)
    {
        var me = await access.OfAsync(User, ct);
        var known = await access.RolesAsync(ct);
        var roles = new List<string>();
        foreach (var name in (request.AdminRoles ?? []).Where(n => !string.IsNullOrWhiteSpace(n)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (known.GetValueOrDefault(name.Trim()) is not { } role)
                return Problem(400, $"There's no role called {name}.");
            roles.Add(role.Name);
        }
        var joined = roles.Count > 0 ? string.Join(",", roles) : null;
        if (joined != before?.AdminRoles)
        {
            if (me?.Can(AdminPermissions.AccessManage) != true)
                return Problem(403, "Giving admin roles needs the Manage admin access permission.");
            var touchesSuper = roles.Contains(AdminRoles.SuperAdmin) || (before?.RoleNames.Contains(AdminRoles.SuperAdmin) ?? false);
            if (touchesSuper && me?.IsSuperAdmin != true)
                return Problem(403, "Only a SuperAdmin can give SuperAdmin.");
        }
        rule.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        rule.SkipVerification = request.SkipVerification;
        rule.Disabled = request.Disabled;
        rule.AdminRoles = joined;
        rule.UpdatedAt = clock.GetUtcNow();
        return null;
    }

    // The account with the email, if there's one, gets the rule now (disabled: signed out everywhere).
    async Task ApplyNowAsync(EmailRule rule, CancellationToken ct)
    {
        if (await db.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == rule.NormalizedEmail, ct) is not { } user)
            return;
        try
        {
            await rules.ApplyAsync(rule, user, ct);
        }
        catch (AccountDisabledException)
        {
            // Disabled, as asked.
        }
    }

    ObjectResult Problem(int status, string title) => Problem(title: title, statusCode: status);

    string CallerId => User.FindFirst("sub")?.Value ?? "";
}
