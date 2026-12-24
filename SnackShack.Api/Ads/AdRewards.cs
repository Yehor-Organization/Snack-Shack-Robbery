using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SnackShack.Api.Data;
using SnackShack.Api.Game;

namespace SnackShack.Api.Ads;

/// <summary>
/// A rewarded ad (ad_rewards): made when the game is about to show one (a token), and paid out once AdMob's servers say it
/// was watched. The game saying so never pays anything.
/// </summary>
public class AdReward
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "";
    /// <summary>"sugar" or "cash".</summary>
    public string Kind { get; set; } = "";
    public int Amount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    /// <summary>When AdMob confirmed it; null until then, and for good for an ad never finished.</summary>
    public DateTimeOffset? GrantedAt { get; set; }
    /// <summary>AdMob's id for the reward, so the same callback can't pay twice.</summary>
    public string? TransactionId { get; set; }
}

/// <summary>What the game may offer: the ad unit (empty: no ads here), what one gives, and how many are left today.</summary>
public record AdsResponse(string Unit, int Sugar, int Cash, int LeftToday);

/// <summary>The token to hand the ad as its custom data.</summary>
public record AdTokenResponse(string Token, int Amount);

public class AdRewards(ApiDbContext db, ServerSettings settings, Players players, TimeProvider time)
{
    public const string Sugar = "sugar", Cash = "cash";

    public async Task<AdsResponse> StatusAsync(string userId, string platform, CancellationToken ct)
    {
        var s = await settings.AdsAsync(ct);
        return s.Enabled && s.Unit(platform) is { Length: > 0 } unit
            ? new AdsResponse(unit, s.Sugar, s.Cash, Math.Max(0, s.PerDay - await TodayAsync(userId, ct)))
            : new AdsResponse("", 0, 0, 0);
    }

    Task<int> TodayAsync(string userId, CancellationToken ct)
    {
        var since = time.GetUtcNow().AddDays(-1);
        return db.AdRewards.CountAsync(r => r.UserId == userId && r.GrantedAt > since, ct);
    }

    /// <summary>A token for an ad about to be shown; null when it wouldn't pay anything.</summary>
    public async Task<AdTokenResponse?> StartAsync(string userId, string kind, CancellationToken ct)
    {
        var s = await settings.AdsAsync(ct);
        var amount = kind switch { Sugar => s.Sugar, Cash => s.Cash, _ => 0 };
        if (!s.Enabled || amount <= 0 || await TodayAsync(userId, ct) >= s.PerDay)
            return null;
        var now = time.GetUtcNow();
        // Ads never finished leave their token behind.
        await db.AdRewards.Where(r => r.UserId == userId && r.GrantedAt == null && r.CreatedAt < now.AddDays(-1)).ExecuteDeleteAsync(ct);
        var reward = new AdReward { UserId = userId, Kind = kind, Amount = amount, CreatedAt = now };
        db.AdRewards.Add(reward);
        await db.SaveChangesAsync(ct);
        return new AdTokenResponse(reward.Id.ToString("N"), amount);
    }

    /// <summary>AdMob's servers say the ad was watched. False when the token isn't ours, is too old, or was paid already.</summary>
    public async Task<bool> GrantAsync(string token, string transactionId, CancellationToken ct)
    {
        if (!Guid.TryParseExact(token, "N", out var id) || transactionId is not { Length: > 0 and <= 128 }
            || await db.AdRewards.AnyAsync(r => r.TransactionId == transactionId, ct))
            return false;
        var now = time.GetUtcNow();
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);
            if (await db.AdRewards.Where(r => r.Id == id && r.GrantedAt == null && r.CreatedAt > now.AddHours(-2))
                    .ExecuteUpdateAsync(u => u.SetProperty(r => r.GrantedAt, now).SetProperty(r => r.TransactionId, transactionId), ct) != 1)
                return false;
            var reward = await db.AdRewards.AsNoTracking().SingleAsync(r => r.Id == id, ct);
            await players.GrantAsync(reward.UserId, "ad", reward.Kind == Cash ? reward.Amount : 0, reward.Kind == Sugar ? reward.Amount : 0, "", ct);
            await tx.CommitAsync(ct);
            return true;
        }
        catch (Npgsql.PostgresException e) when (e.SqlState == Npgsql.PostgresErrorCodes.UniqueViolation)
        {
            // The same callback twice at once.
            return false;
        }
    }
}

/// <summary>
/// Checks AdMob's server-side verification callbacks: the query string up to "&amp;signature=" is signed (ECDSA, SHA-256)
/// with one of Google's keys, published at <see cref="KeysUrl"/> and fetched again once a day or for a key not seen.
/// </summary>
public class AdMobVerifier(HttpClient http, TimeProvider time, ILogger<AdMobVerifier> log)
{
    const string KeysUrl = "https://www.gstatic.com/admob/reward/verifier-keys.json";

    static readonly SemaphoreSlim Lock = new(1, 1);
    static Dictionary<string, byte[]> _keys = [];
    static DateTimeOffset _fetchedAt;

    /// <summary>True when <paramref name="query"/> (the raw query string, without "?") is signed by AdMob.</summary>
    public async Task<bool> VerifyAsync(string query, CancellationToken ct)
    {
        var at = query.IndexOf("&signature=", StringComparison.Ordinal);
        if (at < 0)
        {
            if (query != "")
                log.LogWarning("AdMob reward callback without a signature: {Query}", query);
            return false;
        }
        // AdMob signs the decoded query ("reward_item=AI uses"), not the URL-encoded one it sends ("AI%20uses").
        var signed = Uri.UnescapeDataString(query[..at]);
        var rest = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery("?" + query[(at + 1)..]);
        var signature = rest.TryGetValue("signature", out var sig) ? sig.ToString() : "";
        var keyId = rest.TryGetValue("key_id", out var k) ? k.ToString() : "";
        if (signature == "" || keyId == "")
            return false;

        var key = await KeyAsync(keyId, ct);
        if (key == null)
        {
            log.LogWarning("AdMob reward callback signed with unknown key {KeyId}", keyId);
            return false;
        }
        try
        {
            using var ecdsa = ECDsa.Create();
            ecdsa.ImportSubjectPublicKeyInfo(key, out _);
            if (ecdsa.VerifyData(Encoding.UTF8.GetBytes(signed), Base64Url(signature), HashAlgorithmName.SHA256,
                    DSASignatureFormat.Rfc3279DerSequence))
                return true;
            log.LogWarning("AdMob reward callback signature doesn't match (key {KeyId}): {Query}", keyId, query);
            return false;
        }
        catch (Exception e) when (e is CryptographicException or FormatException)
        {
            log.LogWarning(e, "AdMob reward callback signature unreadable (key {KeyId}): {Query}", keyId, query);
            return false;
        }
    }

    async Task<byte[]?> KeyAsync(string keyId, CancellationToken ct)
    {
        var stale = time.GetUtcNow() - _fetchedAt > TimeSpan.FromDays(1);
        if (!stale && _keys.TryGetValue(keyId, out var known))
            return known;
        await Lock.WaitAsync(ct);
        try
        {
            // A key not seen yet: fetched again at most every few minutes, so junk callbacks can't hammer Google.
            if (stale || (!_keys.ContainsKey(keyId) && time.GetUtcNow() - _fetchedAt > TimeSpan.FromMinutes(5)))
            {
                using var doc = JsonDocument.Parse(await http.GetStringAsync(KeysUrl, ct));
                var keys = new Dictionary<string, byte[]>();
                foreach (var item in doc.RootElement.GetProperty("keys").EnumerateArray())
                    keys[item.GetProperty("keyId").ToString()] = Convert.FromBase64String(item.GetProperty("base64").GetString()!);
                _keys = keys;
                _fetchedAt = time.GetUtcNow();
            }
        }
        catch (Exception e) when (e is HttpRequestException or JsonException or TaskCanceledException or KeyNotFoundException or FormatException)
        {
            log.LogWarning(e, "Couldn't fetch AdMob's reward verification keys");
        }
        finally
        {
            Lock.Release();
        }
        return _keys.TryGetValue(keyId, out var key) ? key : null;
    }

    static byte[] Base64Url(string s)
    {
        var b = s.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(b.PadRight(b.Length + (4 - b.Length % 4) % 4, '='));
    }
}
