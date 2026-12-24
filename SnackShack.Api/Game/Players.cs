using Microsoft.EntityFrameworkCore;
using SnackShack.Api.Data;
using SnackShack.Shared;

namespace SnackShack.Api.Game;

/// <summary>
/// The one place players' games change. Each change locks the player's row, so two devices, an ad and a purchase at the
/// same moment can't overwrite each other.
/// </summary>
public class Players(ApiDbContext db, ServerSettings settings, TimeProvider time)
{
    public const int MaxOps = 500;

    /// <summary>
    /// Takes what a device did while it was offline, in its order. Things already taken are skipped, and things that
    /// aren't allowed are refused one by one; the answer's state is the truth either way.
    /// </summary>
    public async Task<SyncResponse> SyncAsync(string userId, SyncRequest request, CancellationToken ct)
    {
        var config = await settings.GameAsync(ct);
        var rejected = new List<RejectedOp>();
        var state = await ChangeAsync(userId, config, async (player, now) =>
        {
            player.Platform = Cut(request.Platform, 32);
            player.AppVersion = Cut(request.AppVersion, 64);
            var ids = request.Ops.Select(o => o.Id).ToList();
            var known = await db.PlayerOps.Where(o => o.UserId == userId && ids.Contains(o.OpId))
                .ToDictionaryAsync(o => o.OpId, o => o.Error, ct);
            foreach (var op in request.Ops)
            {
                if (known.TryGetValue(op.Id, out var before))
                {
                    if (before != null) rejected.Add(new RejectedOp(op.Id, before));
                    continue;
                }
                // The device's clock is only believed between the last thing done and now.
                var at = Math.Clamp(op.At, Math.Min(player.LastOpAt, now), now);
                var error = GameRules.Apply(player.State, op, config, at);
                player.LastOpAt = at;
                known[op.Id] = error;
                if (error != null) rejected.Add(new RejectedOp(op.Id, error));
                db.PlayerOps.Add(new PlayerOp
                {
                    UserId = userId, OpId = op.Id, Kind = Cut(op.Kind, 16), Target = Cut(op.Target, 64), Amount = op.Amount,
                    At = DateTimeOffset.FromUnixTimeSeconds(at), ReceivedAt = time.GetUtcNow(), Error = error,
                });
            }
        }, ct);
        return new SyncResponse(state, config, rejected, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Cash and sugar from outside the game, written down as a <see cref="PlayerGrant"/>.</summary>
    public async Task<PlayerState> GrantAsync(string userId, string source, int cash, int sugar, string note, CancellationToken ct) =>
        await ChangeAsync(userId, await settings.GameAsync(ct), (player, _) =>
        {
            GameRules.Give(player.State, cash, sugar);
            db.PlayerGrants.Add(new PlayerGrant { UserId = userId, Source = source, Cash = cash, Sugar = sugar, Note = Cut(note, 300), At = time.GetUtcNow() });
            return Task.CompletedTask;
        }, ct);

    /// <summary>Gives or takes back one piece.</summary>
    public async Task<PlayerState> SetOwnedAsync(string userId, string pieceId, bool owned, CancellationToken ct) =>
        await ChangeAsync(userId, await settings.GameAsync(ct), (player, _) =>
        {
            player.State.Owned.Remove(pieceId);
            if (owned) player.State.Owned.Add(pieceId);
            else player.State.Worn.Remove(pieceId);
            return Task.CompletedTask;
        }, ct);

    /// <summary>Back to a new game. Old progress on the device can't come back in.</summary>
    public async Task<PlayerState> ResetAsync(string userId, CancellationToken ct)
    {
        var config = await settings.GameAsync(ct);
        return await ChangeAsync(userId, config, (player, now) =>
        {
            player.State = GameRules.New(config, now);
            player.State.Imported = true;
            player.LastOpAt = now;
            return Task.CompletedTask;
        }, ct);
    }

    /// <summary>
    /// Runs <paramref name="change"/> on the player's locked row and saves. Joins the caller's transaction if there is
    /// one, so a purchase and its cash are saved together or not at all.
    /// </summary>
    async Task<PlayerState> ChangeAsync(string userId, GameConfig config, Func<Player, long, Task> change, CancellationToken ct)
    {
        await using var own = db.Database.CurrentTransaction == null ? await db.Database.BeginTransactionAsync(ct) : null;
        var at = time.GetUtcNow();
        var now = at.ToUnixTimeSeconds();
        var fresh = System.Text.Json.JsonSerializer.Serialize(GameRules.New(config, now));
        await db.Database.ExecuteSqlAsync(
            $"""
            INSERT INTO players ("UserId", "State", "Cash", "Unlocked", "CreatedAt", "UpdatedAt", "LastOpAt", "Platform", "AppVersion")
            VALUES ({userId}, {fresh}::jsonb, {config.StartingCash}, 1, {at}, {at}, 0, '', '') ON CONFLICT DO NOTHING
            """, ct);
        var player = await db.Players.FromSql($"""SELECT * FROM players WHERE "UserId" = {userId} FOR UPDATE""").SingleAsync(ct);
        await db.Entry(player).ReloadAsync(ct);
        player.State = player.State.Clone();
        GameRules.Refill(player.State, config, now);
        await change(player, now);
        player.Cash = player.State.Cash;
        player.Unlocked = player.State.Unlocked;
        player.UpdatedAt = at;
        await db.SaveChangesAsync(ct);
        if (own != null) await own.CommitAsync(ct);
        return player.State;
    }

    static string Cut(string? text, int length) => text == null ? "" : text.Length <= length ? text : text[..length];
}

/// <summary>What the device did since it last got through, oldest first.</summary>
public class SyncRequest
{
    public List<GameOp> Ops { get; set; } = [];
    public string Platform { get; set; } = "";
    public string AppVersion { get; set; } = "";
}

public record RejectedOp(string Id, string Error);

/// <summary>The player's game as it is, the numbers to play with, and what didn't count.</summary>
public record SyncResponse(PlayerState State, GameConfig Config, List<RejectedOp> Rejected, long Now);
