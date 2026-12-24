using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SnackShack.Api.Purchases;

/// <summary>AppStore__*: an In-App Purchase key from App Store Connect, not the key that uploads builds.</summary>
public class AppStoreOptions
{
    public string BundleId { get; set; } = "com.yehorskudilov.snackshackrobbery";
    public string IssuerId { get; set; } = "";
    public string KeyId { get; set; } = "";
    /// <summary>The .p8 key's contents (PEM): as they are, with \n for line breaks, or base64-encoded.</summary>
    public string PrivateKey { get; set; } = "";
}

/// <summary>
/// Checks cash packs bought in the App Store, on iPhone, iPad and Mac (App Store Server API, Get Transaction Info).
/// TestFlight and App Review buy in Apple's sandbox, so both places are asked.
/// </summary>
public class AppStore(HttpClient http, AppStoreOptions options, ILogger<AppStore> log)
{
    const string Production = "https://api.storekit.apple.com", Sandbox = "https://api.storekit-sandbox.apple.com";

    public bool IsConfigured => options.IssuerId.Length > 0 && options.KeyId.Length > 0 && options.PrivateKey.Length > 0;

    public async Task<StoreReceipt> CheckAsync(string userId, string transactionId, CancellationToken ct)
    {
        var (bought, sandbox) = await FindAsync(transactionId, ct) ?? throw new PurchaseRefusedException("The App Store doesn't know that purchase.");
        if (Text(bought, "bundleId") != options.BundleId) throw new PurchaseRefusedException("That purchase is from another app.");
        if (bought.TryGetProperty("revocationDate", out _)) throw new PurchaseRefusedException("The App Store refunded that purchase.");
        if (Text(bought, "appAccountToken") is { } account && Guid.TryParse(account, out var buyer) && Guid.TryParse(userId, out var user) && buyer != user)
            throw new PurchaseRefusedException("This purchase was made from another account.");
        return new StoreReceipt(Text(bought, "transactionId")!, Text(bought, "productId") ?? "", null, sandbox);
    }

    public async Task<bool> WasRefundedAsync(string transactionId, CancellationToken ct) =>
        await FindAsync(transactionId, ct) is { } found && found.Bought.TryGetProperty("revocationDate", out _);

    async Task<(JsonElement Bought, bool Sandbox)?> FindAsync(string transactionId, CancellationToken ct)
    {
        if (!IsConfigured) throw new StoreUnavailableException("App Store purchases can't be checked right now. Please try again later.");
        foreach (var host in new[] { Production, Sandbox })
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{host}/inApps/v1/transactions/{Uri.EscapeDataString(transactionId)}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token());
            using var response = await http.SendAsync(request, ct);
            var body = await response.Content.ReadAsStringAsync(ct);
            if (response.IsSuccessStatusCode)
            {
                using var json = JsonDocument.Parse(body);
                // Straight from Apple over TLS, so its signature needn't be checked again.
                return (Payload(json.RootElement.GetProperty("signedTransactionInfo").GetString()!), host == Sandbox);
            }
            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest) continue;
            // Production refuses everything until the app has a release; the sandbox may still know it.
            log.LogError("The App Store answered {Status} from {Host}: {Body}", (int)response.StatusCode, host, body);
            if (host == Sandbox || response.StatusCode != HttpStatusCode.Unauthorized)
                throw new StoreUnavailableException("The App Store couldn't be reached. Please try again later.");
        }
        return null;
    }

    static string? Text(JsonElement from, string name) => from.TryGetProperty(name, out var value) ? value.GetString() : null;

    static JsonElement Payload(string jws)
    {
        using var json = JsonDocument.Parse(System.Buffers.Text.Base64Url.DecodeFromChars(jws.Split('.')[1]));
        return json.RootElement.Clone();
    }

    /// <summary>Signed with the In-App Purchase key (ES256), good for ten minutes.</summary>
    string Token()
    {
        using var key = ECDsa.Create();
        var pem = options.PrivateKey.Trim();
        key.ImportFromPem(pem.StartsWith("-----", StringComparison.Ordinal) ? pem.Replace("\\n", "\n") : Encoding.UTF8.GetString(Convert.FromBase64String(pem)));
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        static string Part(object value) => System.Buffers.Text.Base64Url.EncodeToString(JsonSerializer.SerializeToUtf8Bytes(value));
        var text = Part(new { alg = "ES256", kid = options.KeyId, typ = "JWT" }) + "." +
            Part(new { iss = options.IssuerId, iat = now, exp = now + 600, aud = "appstoreconnect-v1", bid = options.BundleId });
        return text + "." + System.Buffers.Text.Base64Url.EncodeToString(key.SignData(Encoding.ASCII.GetBytes(text), HashAlgorithmName.SHA256));
    }
}
