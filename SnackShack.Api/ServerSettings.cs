using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SnackShack.Api.Data;
using SnackShack.Shared;

namespace SnackShack.Api;

/// <summary>A setting admins change from the web admin while the server runs (server_settings), by key.</summary>
public class ServerSetting
{
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
    public DateTimeOffset UpdatedAt { get; set; }
}

/// <summary>One setting on the web admin's Settings screen (the kit's ConfigSetting; GET api/admin/config).</summary>
public record ConfigSetting(string Key, string Group, string Label, string Description, string Kind, string Value, string Default, string[]? Options);

/// <summary>The rewarded ads' settings. A kind is "sugar" or "cash"; its amount is 0 while it isn't offered.</summary>
public sealed record AdSettings(bool Enabled, int PerDay, int Sugar, int Cash, string AndroidUnit, string IosUnit)
{
    public string Unit(string platform) => platform switch { "android" => AndroidUnit, "ios" => IosUnit, _ => "" };
}

/// <summary>
/// The game's numbers, prices and ads, changed on the web admin's Settings. A setting nobody has changed has its default.
/// Players get new ones the next time their game syncs.
/// </summary>
public class ServerSettings(ApiDbContext db, TimeProvider time)
{
    const string On = "on", Off = "off";
    const string StartingCash = "game.starting_cash", SugarMax = "sugar.max", SugarMinutes = "sugar.minutes",
        AdsEnabled = "ads.enabled", AdsPerDay = "ads.per_day", AdSugar = "ads.sugar", AdCash = "ads.cash",
        AndroidUnit = "ads.unit.android", IosUnit = "ads.unit.ios", PacksEnabled = "packs.enabled", Price = "price.",
        FinanceCurrency = "finance.currency";

    record Definition(string Key, string Group, string Label, string Description, string Kind, string Default, string[]? Options, Func<string, string?> Check);

    static readonly GameConfig Usual = new();

    static readonly Definition[] Definitions =
    [
        Number(SugarMax, "Sugar", "Most sugar lumps", "Every job takes one lump. Lumps from ads or admins can go over this.", Usual.SugarMax, 1, 50),
        Number(SugarMinutes, "Sugar", "Minutes for a new lump", "How long one lump takes to come back.", Usual.SugarMinutes, 1, 1440),
        Number(StartingCash, "Money", "Starting cash", "What a new player begins with.", Usual.StartingCash, 0, 100000),
        new(PacksEnabled, "Money", "Sell cash packs", "On: the game's shop sells cash for real money, at the prices set in each store. Set the products up in the stores first.",
            "choice", Off, [On, Off], Switch),
        new(AdsEnabled, "Ads", "Offer ads", "On: players on Android and iPhone may watch an ad for sugar or cash. Needs the ad units below.", "choice", Off, [On, Off], Switch),
        Number(AdsPerDay, "Ads", "Ads a day", "How many ads one player may be rewarded for in 24 hours.", 10, 0, 100),
        Number(AdSugar, "Ads", "Sugar for an ad", "Lumps one ad gives (0: not offered).", Usual.AdSugar, 0, 50),
        Number(AdCash, "Ads", "Cash for an ad", "Stolen cash one ad gives (0: not offered).", Usual.AdCash, 0, 100000),
        Unit(AndroidUnit, "Android rewarded ad unit"),
        Unit(IosUnit, "iPhone rewarded ad unit"),
        .. Catalog.Pieces.Select(p => Number(Price + p.Id, "Prices", p.Name,
            p.FoundIn.Length > 0 ? $"Stolen in {p.FoundIn}. 0: it can't be bought." : p.Text, p.Price, 0, 1_000_000)),
    ];

    static Definition Number(string key, string group, string label, string description, int usual, int min, int max) =>
        new(key, group, label, description, "number", usual.ToString(CultureInfo.InvariantCulture), null,
            v => int.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n >= min && n <= max ? null : $"a whole number from {min} to {max}");

    static Definition Unit(string key, string label) =>
        new(key, "Ads", label, "An AdMob ad unit id (ca-app-pub-.../...). Empty: no ads there.", "text", "", null,
            v => v.Length == 0 || Regex.IsMatch(v, @"^ca-app-pub-\d{16}/\d{10}$") ? null : "an id like ca-app-pub-1234567890123456/1234567890, or empty");

    static string? Switch(string v) => v is On or Off ? null : "on or off";

    async Task<Func<string, string>> ReadAsync(CancellationToken ct)
    {
        var stored = await db.Settings.AsNoTracking().ToDictionaryAsync(s => s.Key, s => s.Value, ct);
        return key => stored.GetValueOrDefault(key) ?? Definitions.First(d => d.Key == key).Default;
    }

    static int Int(string value) => int.Parse(value, CultureInfo.InvariantCulture);

    /// <summary>The numbers the game plays with.</summary>
    public async Task<GameConfig> GameAsync(CancellationToken ct)
    {
        var get = await ReadAsync(ct);
        return new GameConfig
        {
            StartingCash = Int(get(StartingCash)), SugarMax = Int(get(SugarMax)), SugarMinutes = Int(get(SugarMinutes)),
            AdSugar = Int(get(AdSugar)), AdCash = Int(get(AdCash)),
            Prices = Catalog.Pieces.Select(p => (p, Now: Int(get(Price + p.Id)))).Where(x => x.Now != x.p.Price).ToDictionary(x => x.p.Id, x => x.Now),
        };
    }

    public async Task<AdSettings> AdsAsync(CancellationToken ct)
    {
        var get = await ReadAsync(ct);
        return new AdSettings(get(AdsEnabled) == On, Int(get(AdsPerDay)), Int(get(AdSugar)), Int(get(AdCash)), get(AndroidUnit), get(IosUnit));
    }

    public async Task<bool> PacksAsync(CancellationToken ct) => (await ReadAsync(ct))(PacksEnabled) == On;

    /// <summary>Every setting with its value, for the web admin's Settings screen.</summary>
    public async Task<List<ConfigSetting>> ListAsync(CancellationToken ct)
    {
        var get = await ReadAsync(ct);
        return [.. Definitions.Select(d => new ConfigSetting(d.Key, d.Group, d.Label, d.Description, d.Kind, get(d.Key), d.Default, d.Options))];
    }

    /// <summary>Changes the given settings, all or none: the first value that isn't allowed is the error.</summary>
    public async Task<string?> SetAsync(IReadOnlyDictionary<string, string> values, CancellationToken ct)
    {
        foreach (var (key, raw) in values)
        {
            if (Definitions.FirstOrDefault(d => d.Key == key) is not { } definition) return $"There's no setting {key}.";
            if (definition.Check((raw ?? "").Trim()) is { } wanted) return $"{definition.Label}: {wanted}.";
        }
        foreach (var (key, value) in values) await PutAsync(key, value.Trim(), ct);
        await db.SaveChangesAsync(ct);
        return null;
    }

    /// <summary>Back to their defaults: the given settings, or all of them.</summary>
    public async Task ResetAsync(IReadOnlyCollection<string>? keys, CancellationToken ct)
    {
        var all = Definitions.Select(d => d.Key).ToArray();
        var reset = keys is { Count: > 0 } ? all.Intersect(keys).ToArray() : all;
        await db.Settings.Where(s => reset.Contains(s.Key)).ExecuteDeleteAsync(ct);
    }

    /// <summary>The currency every amount on the Finances screen is in; USD until set.</summary>
    public async Task<string> FinanceCurrencyAsync(CancellationToken ct) =>
        await db.Settings.Where(s => s.Key == FinanceCurrency).Select(s => s.Value).FirstOrDefaultAsync(ct) ?? "USD";

    public async Task SetFinanceCurrencyAsync(string currency, CancellationToken ct)
    {
        await PutAsync(FinanceCurrency, currency, ct);
        await db.SaveChangesAsync(ct);
    }

    async Task PutAsync(string key, string value, CancellationToken ct)
    {
        var row = await db.Settings.FirstOrDefaultAsync(s => s.Key == key, ct);
        if (row == null) db.Settings.Add(row = new ServerSetting { Key = key });
        row.Value = value;
        row.UpdatedAt = time.GetUtcNow();
    }
}
