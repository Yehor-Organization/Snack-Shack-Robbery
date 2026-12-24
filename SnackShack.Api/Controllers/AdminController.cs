using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnackShack.Api.Admin;
using SnackShack.Api.Data;
using SnackShack.Api.Purchases;
using SnackShack.Shared;

namespace SnackShack.Api.Controllers;

public record JobCount(string Scene, int Started, int Passed);
public record AdminOverview(int Accounts, int NewThisWeek, int ActiveToday, int ActiveThisWeek, int JobsToday, int AdsToday, int PacksThisMonth,
    bool GooglePlay, bool AppStore, bool MicrosoftStore, List<JobCount> Jobs);

/// <summary>The game's own admin screens; the shared ones (logs, stats, deployments) are AppSkeleton.Server's.</summary>
[ApiController]
[Route("api/admin")]
public class AdminController(ApiDbContext db, GooglePlayStore google, AppStore apple, MicrosoftStore microsoft, TimeProvider time) : ControllerBase
{
    /// <summary>How many play, and which jobs are started and passed (the last 30 days).</summary>
    [HttpGet("overview")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.Overview)]
    public async Task<AdminOverview> Overview(CancellationToken ct)
    {
        var now = time.GetUtcNow();
        DateTimeOffset day = now.AddDays(-1), week = now.AddDays(-7), month = now.AddDays(-30);
        var jobs = await db.PlayerOps.Where(o => o.ReceivedAt > month && o.Error == null && (o.Kind == OpKinds.Start || o.Kind == OpKinds.Pass)).GroupBy(o => o.Amount)
            .Select(g => new { g.Key, Started = g.Count(o => o.Kind == OpKinds.Start), Passed = g.Count(o => o.Kind == OpKinds.Pass) }).ToListAsync(ct);
        return new AdminOverview(
            await db.Users.CountAsync(ct), await db.Users.CountAsync(u => u.CreatedAt > week, ct),
            await db.Players.CountAsync(p => p.UpdatedAt > day, ct), await db.Players.CountAsync(p => p.UpdatedAt > week, ct),
            await db.PlayerOps.CountAsync(o => o.ReceivedAt > day && o.Kind == OpKinds.Start && o.Error == null, ct),
            await db.AdRewards.CountAsync(r => r.GrantedAt > day, ct),
            await db.StorePurchases.CountAsync(p => p.At > month && !p.Test && p.RefundedAt == null, ct),
            google.IsConfigured, apple.IsConfigured, microsoft.IsConfigured,
            [.. Catalog.Missions.Select((m, i) => jobs.FirstOrDefault(j => j.Key == i) is { } found ? new JobCount(m.Scene, found.Started, found.Passed) : new JobCount(m.Scene, 0, 0))]);
    }

    /// <summary>The latest cash packs, newest first.</summary>
    [HttpGet("purchases")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.Purchases)]
    public Task<List<AdminPurchaseRow>> Purchases(CancellationToken ct) =>
        db.StorePurchases.AsNoTracking().OrderByDescending(p => p.At).Take(300)
            .Select(p => new AdminPurchaseRow(p.Id, p.UserId, db.Users.Where(u => u.Id == p.UserId).Select(u => u.Email).FirstOrDefault(),
                p.Store, p.ProductId, p.OrderId, p.Cash, p.Test, p.At, p.RefundedAt)).ToListAsync(ct);
}
