using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SnackShack.Shared;

namespace SnackShack.Api.Purchases;

/// <summary>MicrosoftStore__*: a Microsoft Entra app linked to the game in Partner Center (Product collections and purchases).</summary>
public class MicrosoftStoreOptions
{
    public string TenantId { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
}

/// <summary>A cash pack that's paid for and not used up yet.</summary>
public record MicrosoftItem(string ItemId, StoreReceipt Receipt);

/// <summary>
/// Cash packs bought in the Microsoft Store. The game turns <see cref="TicketAsync"/>'s token into a key for the signed-in
/// Windows user (StoreContext.GetCustomerCollectionsIdAsync), and with it the store lists what they bought.
/// </summary>
public class MicrosoftStore(HttpClient http, MicrosoftStoreOptions options, ILogger<MicrosoftStore> log)
{
    const string Api = "https://collections.mp.microsoft.com/v6.0/collections/", ApiAudience = "https://onestore.microsoft.com",
        KeyAudience = "https://onestore.microsoft.com/b2b/keys/create/collections";

    public bool IsConfigured => options.TenantId.Length > 0 && options.ClientId.Length > 0 && options.ClientSecret.Length > 0;

    public Task<string> TicketAsync(CancellationToken ct) => TokenAsync(KeyAudience, ct);

    public async Task<List<MicrosoftItem>> UnusedAsync(string key, CancellationToken ct)
    {
        using var response = await SendAsync("query", new
        {
            maxPageSize = 100, beneficiaries = new[] { Who(key) }, productTypes = new[] { "UnmanagedConsumable" }, validityType = "Valid",
        }, ct);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        var found = new List<MicrosoftItem>();
        foreach (var item in json.RootElement.GetProperty("items").EnumerateArray())
        {
            string? Text(string name) => item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
            // The product id chosen in Partner Center, which is the pack's id.
            if (Text("status") == "Active" && Text("itemId") is { } id && Text("transactionId") is { } transaction && Catalog.FindPack(Text("inAppOfferToken") ?? "") is { } pack)
                found.Add(new MicrosoftItem(id, new StoreReceipt(transaction, pack.Id, Text("orderId"), false)));
        }
        return found;
    }

    /// <summary>Lets the pack be bought again. The same tracking id each time, so repeating it is harmless.</summary>
    public async Task UseUpAsync(string key, MicrosoftItem item, CancellationToken ct)
    {
        var tracking = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(item.Receipt.TransactionId)).AsSpan(0, 16));
        using var _ = await SendAsync("consume", new { beneficiary = Who(key), itemId = item.ItemId, trackingId = tracking }, ct);
    }

    static object Who(string key) => new { localTicketReference = "player", identityValue = key, identityType = "b2b" };

    async Task<HttpResponseMessage> SendAsync(string what, object body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, Api + what) { Content = JsonContent.Create(body) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await TokenAsync(ApiAudience, ct));
        // Sent with its length: the store's API doesn't document chunked bodies.
        await request.Content.LoadIntoBufferAsync(ct);
        var response = await http.SendAsync(request, ct);
        if (response.IsSuccessStatusCode) return response;
        log.LogError("The Microsoft Store answered {Status} to {What}: {Body}", (int)response.StatusCode, what, await response.Content.ReadAsStringAsync(ct));
        response.Dispose();
        throw new StoreUnavailableException("The Microsoft Store couldn't be reached. Please try again later.");
    }

    async Task<string> TokenAsync(string audience, CancellationToken ct)
    {
        if (!IsConfigured) throw new StoreUnavailableException("Microsoft Store purchases can't be checked right now. Please try again later.");
        using var response = await http.PostAsync($"https://login.microsoftonline.com/{Uri.EscapeDataString(options.TenantId)}/oauth2/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials", ["client_id"] = options.ClientId, ["client_secret"] = options.ClientSecret, ["resource"] = audience,
            }), ct);
        if (!response.IsSuccessStatusCode)
        {
            log.LogError("Microsoft Entra refused a store token: {Status}", (int)response.StatusCode);
            throw new StoreUnavailableException("The Microsoft Store couldn't be reached. Please try again later.");
        }
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        return json.RootElement.GetProperty("access_token").GetString()!;
    }
}
