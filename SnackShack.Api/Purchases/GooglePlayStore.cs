using System.Net;
using Google.Apis.AndroidPublisher.v3;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;

namespace SnackShack.Api.Purchases;

/// <summary>GooglePlay__*: a service account with access to the game in Play Console, its JSON key base64-encoded.</summary>
public class GooglePlayOptions
{
    public string ServiceAccountJsonBase64 { get; set; } = "";
    public string PackageName { get; set; } = "com.yehorskudilov.snackshackrobbery";
}

/// <summary>Checks cash packs bought in Google Play (Android Publisher API, purchases.products).</summary>
public class GooglePlayStore(GooglePlayOptions options, ILogger<GooglePlayStore> log)
{
    readonly Lock gate = new();
    AndroidPublisherService? client;

    public bool IsConfigured => options.ServiceAccountJsonBase64.Length > 0;

    AndroidPublisherService Client()
    {
        if (!IsConfigured) throw new StoreUnavailableException("Google Play purchases can't be checked right now. Please try again later.");
        lock (gate)
            return client ??= new AndroidPublisherService(new BaseClientService.Initializer
            {
                HttpClientInitializer = CredentialFactory.FromStream<ServiceAccountCredential>(new MemoryStream(Convert.FromBase64String(options.ServiceAccountJsonBase64)))
                    .ToGoogleCredential().CreateScoped(AndroidPublisherService.Scope.Androidpublisher),
                ApplicationName = "SnackShack.Api",
            });
    }

    public async Task<StoreReceipt> CheckAsync(string userId, string productId, string token, CancellationToken ct)
    {
        try
        {
            var bought = await Client().Purchases.Products.Get(options.PackageName, productId, token).ExecuteAsync(ct);
            // 0 bought, 1 cancelled, 2 still being paid for.
            if (bought.PurchaseState == 2) throw new StoreUnavailableException("Google Play is still waiting for the payment.");
            if (bought.PurchaseState != 0) throw new PurchaseRefusedException("Google Play says that purchase was cancelled.");
            if (bought.ObfuscatedExternalAccountId is { Length: > 0 } account && account != userId)
                throw new PurchaseRefusedException("This purchase was made from another account.");
            return new StoreReceipt(token, productId, bought.OrderId, bought.PurchaseType == 0);
        }
        catch (Google.GoogleApiException e) when (e.HttpStatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest or HttpStatusCode.Gone)
        {
            throw new PurchaseRefusedException("Google Play doesn't know that purchase.");
        }
        catch (Google.GoogleApiException e)
        {
            log.LogError(e, "Google Play couldn't check a purchase");
            throw new StoreUnavailableException("Google Play couldn't be reached. Please try again later.");
        }
    }

    /// <summary>The purchase tokens refunded or charged back since then (30 days at most).</summary>
    public async Task<List<string>> RefundedAsync(DateTimeOffset since, CancellationToken ct)
    {
        var found = new List<string>();
        string? page = null;
        do
        {
            var request = Client().Purchases.Voidedpurchases.List(options.PackageName);
            request.StartTime = since.ToUnixTimeMilliseconds();
            request.Token = page;
            var answer = await request.ExecuteAsync(ct);
            found.AddRange((answer.VoidedPurchases ?? []).Select(v => v.PurchaseToken).OfType<string>());
            page = answer.TokenPagination?.NextPageToken;
        }
        while (!string.IsNullOrEmpty(page));
        return found;
    }
}
