using Microsoft.EntityFrameworkCore;
using SnackShack.Api.Data;
using SnackShack.Api.Game;
using SnackShack.Shared;

namespace SnackShack.Api.Purchases;

/// <summary>A cash pack bought in a store and confirmed by it (store_purchases).</summary>
public class StorePurchase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>Empty once the account is gone.</summary>
    public string? UserId { get; set; }
    public string Store { get; set; } = "";
    /// <summary>The store's own id: Google's purchase token, Apple's and Microsoft's transaction id.</summary>
    public string TransactionId { get; set; } = "";
    public string? OrderId { get; set; }
    public string ProductId { get; set; } = "";
    public int Cash { get; set; }
    /// <summary>A sandbox or tester's purchase: no real money.</summary>
    public bool Test { get; set; }
    public DateTimeOffset At { get; set; }
    public DateTimeOffset? RefundedAt { get; set; }
}

public static class Stores
{
    public const string Google = "GooglePlay", Apple = "AppStore", Microsoft = "MicrosoftStore";
}

/// <summary>What a store says about a purchase.</summary>
public record StoreReceipt(string TransactionId, string ProductId, string? OrderId, bool Test);

/// <summary>The purchase itself is no good. The message can be shown.</summary>
public class PurchaseRefusedException(string message) : Exception(message);

/// <summary>The store couldn't be asked: not the purchase's fault, so the game keeps it and tries again.</summary>
public class StoreUnavailableException(string message) : Exception(message);

/// <summary>
/// Cash packs: the game sends what the store gave it, the store is asked, and only then is the cash given, once per
/// purchase. The game tells the store it's done with the purchase after this answers.
/// </summary>
public class StorePurchases(ApiDbContext db, Players players, GooglePlayStore google, AppStore apple, MicrosoftStore microsoft, TimeProvider time)
{
    public async Task<PlayerState?> RedeemAsync(string userId, string store, string productId, string token, CancellationToken ct)
    {
        switch (store)
        {
            case Stores.Google: return await GiveAsync(userId, store, await google.CheckAsync(userId, productId, token, ct), ct);
            case Stores.Apple: return await GiveAsync(userId, store, await apple.CheckAsync(userId, token, ct), ct);
            case Stores.Microsoft:
                PlayerState? state = null;
                foreach (var item in await microsoft.UnusedAsync(token, ct))
                {
                    state = await GiveAsync(userId, store, item.Receipt, ct);
                    // After the cash is safely given. If this fails, the next try finds it given and only does this again.
                    await microsoft.UseUpAsync(token, item, ct);
                }
                return state;
            default: throw new PurchaseRefusedException("That isn't a store this game sells in.");
        }
    }

    async Task<PlayerState> GiveAsync(string userId, string store, StoreReceipt receipt, CancellationToken ct)
    {
        if (Catalog.FindPack(receipt.ProductId) is not { } pack)
            throw new PurchaseRefusedException("That isn't one of the cash packs.");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        // The unique index decides: the same purchase sent twice at once is only given once.
        var added = await db.Database.ExecuteSqlAsync(
            $"""
            INSERT INTO store_purchases ("Id", "UserId", "Store", "TransactionId", "OrderId", "ProductId", "Cash", "Test", "At")
            VALUES ({Guid.NewGuid()}, {userId}, {store}, {receipt.TransactionId}, {receipt.OrderId}, {pack.Id}, {pack.Cash}, {receipt.Test}, {time.GetUtcNow()})
            ON CONFLICT ("Store", "TransactionId") DO NOTHING
            """, ct);
        if (added == 0)
        {
            var owner = await db.StorePurchases.Where(p => p.Store == store && p.TransactionId == receipt.TransactionId).Select(p => p.UserId).SingleAsync(ct);
            if (owner != userId) throw new PurchaseRefusedException("This purchase was already used on another account.");
        }
        var state = await players.GrantAsync(userId, added == 0 ? "" : "purchase", added == 0 ? 0 : pack.Cash, 0, pack.Name, ct);
        await tx.CommitAsync(ct);
        return state;
    }

    /// <summary>A refund takes the cash back, as far as there's any left.</summary>
    public async Task<bool> RefundAsync(string store, string transactionId, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var now = time.GetUtcNow();
        var marked = await db.StorePurchases.Where(p => p.Store == store && p.TransactionId == transactionId && p.RefundedAt == null)
            .ExecuteUpdateAsync(u => u.SetProperty(p => p.RefundedAt, now), ct);
        if (marked == 0) return false;
        var purchase = await db.StorePurchases.AsNoTracking().SingleAsync(p => p.Store == store && p.TransactionId == transactionId, ct);
        if (purchase.UserId != null) await players.GrantAsync(purchase.UserId, "refund", -purchase.Cash, 0, purchase.ProductId, ct);
        await tx.CommitAsync(ct);
        return true;
    }
}

/// <summary>Asks the stores every few hours for refunds.</summary>
public class RefundChecker(IServiceScopeFactory scopes, ILogger<RefundChecker> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stopping)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(6));
        do
        {
            try { await RunAsync(stopping); }
            catch (Exception e) when (e is not OperationCanceledException) { log.LogError(e, "Couldn't check the stores for refunds"); }
        }
        while (await timer.WaitForNextTickAsync(stopping));
    }

    async Task RunAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var purchases = scope.ServiceProvider.GetRequiredService<StorePurchases>();
        var google = scope.ServiceProvider.GetRequiredService<GooglePlayStore>();
        var apple = scope.ServiceProvider.GetRequiredService<AppStore>();
        var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
        var since = DateTimeOffset.UtcNow.AddDays(-29);
        if (google.IsConfigured)
            foreach (var token in await google.RefundedAsync(since, ct)) await purchases.RefundAsync(Stores.Google, token, ct);
        if (apple.IsConfigured)
        {
            var recent = await db.StorePurchases.Where(p => p.Store == Stores.Apple && p.RefundedAt == null && p.At > since).Select(p => p.TransactionId).ToListAsync(ct);
            foreach (var id in recent)
                if (await apple.WasRefundedAsync(id, ct)) await purchases.RefundAsync(Stores.Apple, id, ct);
        }
    }
}
