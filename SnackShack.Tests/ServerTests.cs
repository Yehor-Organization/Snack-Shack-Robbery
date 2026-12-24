using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SnackShack.Api;
using SnackShack.Api.Ads;
using SnackShack.Api.Auth;
using SnackShack.Api.Data;
using SnackShack.Api.Game;
using SnackShack.Api.Purchases;
using SnackShack.Shared;

namespace SnackShack.Tests;

/// <summary>The real server on a database of its own, made from its migrations and dropped afterwards.</summary>
public sealed class Server : WebApplicationFactory<Program>
{
    public static readonly string? Database = Environment.GetEnvironmentVariable("TEST_DATABASE");
    public const string Boss = "boss@example.com";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", $"{Database};Database=snackshack_test_{Guid.NewGuid():N}");
        builder.UseSetting("Jwt:SigningKey", new string('k', 48));
        builder.UseSetting("Data:Path", Path.Combine(Path.GetTempPath(), "snackshack-tests"));
        builder.UseSetting("Admin:BootstrapEmails", Boss);
        builder.UseSetting("RateLimiting:PerMinute", "100000");
        builder.UseSetting("RateLimiting:AuthPerMinute", "100000");
    }

    public async Task<T> With<S, T>(Func<S, Task<T>> use) where S : notnull
    {
        using var scope = Services.CreateScope();
        return await use(scope.ServiceProvider.GetRequiredService<S>());
    }

    /// <summary>A new account, signed in.</summary>
    public async Task<(HttpClient Client, AuthResponse Account)> JoinAsync(string? email = null)
    {
        var client = CreateClient();
        var answer = await client.PostAsJsonAsync("api/auth/register", new RegisterRequest(email ?? $"{Guid.NewGuid():N}@example.com", "Str0ng-enough!pass"));
        Assert.True(answer.IsSuccessStatusCode, await answer.Content.ReadAsStringAsync());
        var account = (await answer.Content.ReadFromJsonAsync<AuthResponse>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", account.AccessToken);
        return (client, account);
    }

    public override async ValueTask DisposeAsync()
    {
        if (Database != null) await With<ApiDbContext, bool>(db => db.Database.EnsureDeletedAsync());
        await base.DisposeAsync();
    }
}

public class ServerTests(Server server) : IClassFixture<Server>
{
    static readonly CancellationToken None = CancellationToken.None;

    static void NeedsDatabase() => Assert.SkipWhen(Server.Database == null, "TEST_DATABASE isn't set.");

    static GameOp Op(string kind, int amount = 0, string target = "", int secondsAgo = 0) => new()
    {
        Id = Guid.NewGuid().ToString("N"), Kind = kind, Amount = amount, Target = target, At = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - secondsAgo,
    };

    static async Task<SyncResponse> Sync(HttpClient client, params GameOp[] ops)
    {
        var answer = await client.PostAsJsonAsync("api/game/sync", new SyncRequest { Ops = [.. ops], Platform = "test", AppVersion = "1" });
        Assert.True(answer.IsSuccessStatusCode, await answer.Content.ReadAsStringAsync());
        return (await answer.Content.ReadFromJsonAsync<SyncResponse>())!;
    }

    [Fact]
    public async Task What_was_done_offline_counts_once_however_often_it_is_sent()
    {
        NeedsDatabase();
        var (client, _) = await server.JoinAsync();
        GameOp[] ops = [Op(OpKinds.Start, secondsAgo: 100), Op(OpKinds.Pass, secondsAgo: 40), Op(OpKinds.Buy, target: "nothing")];
        var first = await Sync(client, ops);
        Assert.Equal((70, 2, 5), (first.State.Cash, first.State.Unlocked, first.State.Sugar));
        Assert.Equal(ops[2].Id, Assert.Single(first.Rejected).Id);
        var again = await Sync(client, ops);
        Assert.Equal(70, again.State.Cash);
        Assert.Equal(ops[2].Id, Assert.Single(again.Rejected).Id);
        // Another device sees the same game.
        Assert.Equal(70, (await Sync(client)).State.Cash);
    }

    [Fact]
    public async Task Devices_syncing_at_once_lose_nothing()
    {
        NeedsDatabase();
        var (client, account) = await server.JoinAsync();
        await Task.WhenAll(Enumerable.Range(0, 12).Select(_ =>
            server.With<Players, PlayerState>(p => p.GrantAsync(account.UserId, "admin", 10, 0, "", None))));
        Assert.Equal(50 + 120, (await Sync(client)).State.Cash);
    }

    [Fact]
    public async Task A_device_with_its_clock_ahead_gains_no_sugar()
    {
        NeedsDatabase();
        var (client, _) = await server.JoinAsync();
        for (var i = 0; i < 5; i++) await Sync(client, Op(OpKinds.Start, secondsAgo: -86400 * i));
        var state = await Sync(client, Op(OpKinds.Start, secondsAgo: -86400 * 30));
        Assert.Equal(0, state.State.Sugar);
        Assert.Equal("Out of sugar.", Assert.Single(state.Rejected).Error);
    }

    [Fact]
    public async Task Signed_out_nobody_gets_in()
    {
        NeedsDatabase();
        var client = server.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("api/game/sync", new SyncRequest())).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("api/admin/overview")).StatusCode);
        var (player, _) = await server.JoinAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await player.GetAsync("api/admin/overview")).StatusCode);
        // Unsigned: not from AdMob.
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("api/ads/reward?custom_data=x&transaction_id=y")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("health")).StatusCode);
    }

    [Fact]
    public async Task A_session_is_renewed_and_a_deleted_account_is_gone()
    {
        NeedsDatabase();
        var (client, account) = await server.JoinAsync();
        await Sync(client);
        var renewed = await client.PostAsJsonAsync("api/auth/refresh", new { refreshToken = account.RefreshToken });
        Assert.True(renewed.IsSuccessStatusCode, await renewed.Content.ReadAsStringAsync());
        Assert.Contains("\"logins\":[]", await client.GetStringAsync("api/account"));
        await server.With<ApiDbContext, int>(db => db.Users.Where(u => u.Id == account.UserId).ExecuteDeleteAsync());
        Assert.False(await server.With<ApiDbContext, bool>(db => db.Players.AnyAsync(p => p.UserId == account.UserId)));
    }

    [Fact]
    public async Task An_ad_pays_once_and_only_after_AdMob_says_so()
    {
        NeedsDatabase();
        var (client, account) = await server.JoinAsync();
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("api/ads/token", new { kind = "cash" })).StatusCode);
        Assert.Null(await server.With<ServerSettings, string?>(s => s.SetAsync(new Dictionary<string, string>
        {
            ["ads.enabled"] = "on", ["ads.unit.android"] = "ca-app-pub-3940256099942544/5224354917",
        }, None)));
        var offer = (await client.GetFromJsonAsync<AdsResponse>("api/ads?platform=android"))!;
        Assert.Equal((40, 1, 10), (offer.Cash, offer.Sugar, offer.LeftToday));
        Assert.Equal("", (await client.GetFromJsonAsync<AdsResponse>("api/ads?platform=windows"))!.Unit);
        var token = (await (await client.PostAsJsonAsync("api/ads/token", new { kind = "cash" })).Content.ReadFromJsonAsync<AdTokenResponse>())!;
        Assert.Equal(50, (await Sync(client)).State.Cash);
        var transaction = Guid.NewGuid().ToString("N");
        var paid = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => server.With<AdRewards, bool>(a => a.GrantAsync(token.Token, transaction, None))));
        Assert.Single(paid, true);
        Assert.Equal(90, (await Sync(client)).State.Cash);
        Assert.Equal(9, (await client.GetFromJsonAsync<AdsResponse>("api/ads?platform=android"))!.LeftToday);
    }

    [Fact]
    public async Task Admins_give_cash_change_prices_and_see_everything()
    {
        NeedsDatabase();
        var (_, boss) = await server.JoinAsync(Server.Boss);
        await server.With<ApiDbContext, int>(db => db.Users.Where(u => u.Id == boss.UserId).ExecuteUpdateAsync(u => u.SetProperty(x => x.EmailConfirmed, true)));
        var admin = server.CreateClient();
        var signedIn = (await (await admin.PostAsJsonAsync("api/auth/login", new LoginRequest(Server.Boss, "Str0ng-enough!pass"))).Content.ReadFromJsonAsync<AuthResponse>())!;
        admin.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", signedIn.AccessToken);

        var (client, player) = await server.JoinAsync();
        await Sync(client, Op(OpKinds.Start));
        async Task Ok(Task<HttpResponseMessage> call)
        {
            var answer = await call;
            Assert.True(answer.IsSuccessStatusCode, $"{answer.RequestMessage!.RequestUri} {(int)answer.StatusCode} {await answer.Content.ReadAsStringAsync()}");
        }
        await Ok(admin.PostAsJsonAsync($"api/admin/users/{player.UserId}/give", new { cash = 500, sugar = 2, note = "Sorry" }));
        await Ok(admin.PostAsJsonAsync($"api/admin/users/{player.UserId}/piece", new { piece = "hat_crown", owned = true }));
        var state = (await Sync(client)).State;
        Assert.Equal((550, 6), (state.Cash, state.Sugar));
        Assert.Contains("hat_crown", state.Owned);

        Assert.NotNull(await server.With<ServerSettings, string?>(s => s.SetAsync(new Dictionary<string, string> { ["sugar.max"] = "lots" }, None)));
        Assert.Null(await server.With<ServerSettings, string?>(s => s.SetAsync(new Dictionary<string, string> { ["price.shoes"] = "7" }, None)));
        var bought = await Sync(client, Op(OpKinds.Buy, target: "shoes"));
        Assert.Equal((543, 7), (bought.State.Cash, bought.Config.Prices["shoes"]));

        foreach (var page in new[] { "overview", "purchases", "users", "users?filter=paying", "users?filter=admins", $"users/{player.UserId}", "email-rules", "config", "finances", "bugs", "roles" })
        {
            var answer = await admin.GetAsync("api/admin/" + page);
            Assert.True(answer.StatusCode is HttpStatusCode.OK or HttpStatusCode.NotFound, $"{page}: {(int)answer.StatusCode} {await answer.Content.ReadAsStringAsync()}");
            if (page is not ("bugs" or "roles")) Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        }
        await Ok(admin.PostAsJsonAsync($"api/admin/users/{player.UserId}/reset", new { }));
        Assert.Equal(50, (await Sync(client)).State.Cash);
        await Ok(admin.DeleteAsync($"api/admin/users/{player.UserId}"));
    }

    [Fact]
    public async Task A_refund_takes_the_cash_back_once()
    {
        NeedsDatabase();
        var (client, account) = await server.JoinAsync();
        await Sync(client);
        await server.With<Players, PlayerState>(p => p.GrantAsync(account.UserId, "purchase", 500, 0, "", None));
        await server.With<ApiDbContext, int>(db =>
        {
            db.StorePurchases.Add(new StorePurchase { UserId = account.UserId, Store = Stores.Google, TransactionId = "t1", ProductId = "cash_small", Cash = 500, At = DateTimeOffset.UtcNow });
            return db.SaveChangesAsync();
        });
        Assert.True(await server.With<StorePurchases, bool>(p => p.RefundAsync(Stores.Google, "t1", None)));
        Assert.False(await server.With<StorePurchases, bool>(p => p.RefundAsync(Stores.Google, "t1", None)));
        Assert.Equal(50, (await Sync(client)).State.Cash);
    }

    [Fact]
    public async Task Buying_with_no_store_set_up_is_put_off_not_refused()
    {
        NeedsDatabase();
        var (client, _) = await server.JoinAsync();
        foreach (var store in new[] { Stores.Google, Stores.Apple, Stores.Microsoft })
            Assert.Equal(HttpStatusCode.BadGateway, (await client.PostAsJsonAsync("api/purchases/redeem", new { store, productId = "cash_small", token = "x" })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("api/purchases/redeem", new { store = "Corner", productId = "cash_small", token = "x" })).StatusCode);
    }
}
