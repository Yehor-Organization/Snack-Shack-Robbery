using System.Buffers.Text;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using AppSkeleton.Server.Auth;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.JsonWebTokens;

namespace SnackShack.Api.Auth;

/// <summary>What a browser sign-in gave: the provider ("google", "apple", "microsoft") and its ID token.</summary>
public record BrowserSignInResult(string Provider, string IdToken);

/// <param name="Code">From the link back to the game.</param>
/// <param name="Verifier">The secret whose SHA-256 (base64url) the game started with.</param>
public record BrowserTokenRequest(string Code, string Verifier);

/// <summary>
/// Google, Apple and Microsoft for the game, in the device's own browser, so it needs none of their SDKs:
/// the game opens Start, the provider posts its answer to the API, and a page there hands a one-time code back to the game,
/// which gets the ID token for it with a secret only it knows. Another app that catches the link has nothing to use.
/// Only ever hands back to this game's own link, or to a port on the player's own computer.
/// </summary>
public class BrowserSignIn(IMemoryCache cache, ExternalSignIn external)
{
    public const string AppScheme = "snackshack-auth";
    static readonly TimeSpan ToSignIn = TimeSpan.FromMinutes(10), ToCollect = TimeSpan.FromMinutes(3);

    sealed record Started(string Provider, string Back, string Challenge, string State, string Nonce);
    sealed record Finished(BrowserSignInResult Result, string Challenge);

    /// <summary>The provider's page to send the browser to, or null when the request is no good.</summary>
    public string? Start(string provider, string? to, string? challenge, string? state, string callback)
    {
        provider = provider.ToLowerInvariant();
        string? back = to == "app" ? $"{AppScheme}://done"
            : int.TryParse(to, out var port) && port is > 1023 and < 65536 ? $"http://127.0.0.1:{port}/"
            : null;
        if (back == null || challenge is not { Length: 43 } || state is not { Length: > 7 and <= 100 }) return null;
        var on = external.Providers();
        var page = provider switch
        {
            "google" when on.GoogleClientId != null => $"https://accounts.google.com/o/oauth2/v2/auth?prompt=select_account&client_id={Uri.EscapeDataString(on.GoogleClientId)}&response_type=id_token&scope=openid%20email",
            // Apple only gives a name or an email to a page that asks for a code too.
            "apple" when on.AppleServicesId != null => $"https://appleid.apple.com/auth/authorize?client_id={Uri.EscapeDataString(on.AppleServicesId)}&response_type=code%20id_token&scope=email",
            "microsoft" when on.MicrosoftClientId != null => $"https://login.microsoftonline.com/common/oauth2/v2.0/authorize?prompt=select_account&client_id={Uri.EscapeDataString(on.MicrosoftClientId)}&response_type=id_token&scope=openid%20email",
            _ => null,
        };
        if (page == null) return null;
        string handle = Secret(), nonce = Secret();
        cache.Set("signin " + handle, new Started(provider, back, challenge, state, nonce), Entry(ToSignIn));
        return $"{page}&response_mode=form_post&redirect_uri={Uri.EscapeDataString(callback)}&state={handle}&nonce={nonce}";
    }

    /// <summary>The provider answered. Gives the link back to the game, or null when nobody asked.</summary>
    public string? Finish(string provider, string? handle, string? idToken)
    {
        if (!Take("signin " + handle, out Started? started) || started!.Provider != provider.ToLowerInvariant()) return null;
        var answer = started.Back + "?state=" + Uri.EscapeDataString(started.State);
        if (string.IsNullOrEmpty(idToken) || NonceOf(idToken) != started.Nonce) return answer + "&error=1";
        var code = Secret();
        cache.Set("signed in " + code, new Finished(new BrowserSignInResult(started.Provider, idToken), started.Challenge), Entry(ToCollect));
        return answer + "&code=" + code;
    }

    /// <summary>The token for a code, once. A wrong secret uses the code up too.</summary>
    public BrowserSignInResult? Collect(BrowserTokenRequest request)
    {
        if (!Take("signed in " + request.Code, out Finished? finished)) return null;
        var hash = Base64Url.EncodeToString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Verifier ?? "")));
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(hash), Encoding.ASCII.GetBytes(finished!.Challenge)) ? finished.Result : null;
    }

    /// <summary>A page and not a redirect: phones only open an app from a link that's on a page, or a button on it.</summary>
    public static string Page(string link)
    {
        var safe = WebUtility.HtmlEncode(link);
        return $$"""
            <!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta name="referrer" content="no-referrer">
            <title>Snack Shack Robbery</title><meta http-equiv="refresh" content="0;url={{safe}}">
            <style>body{font:20px system-ui,sans-serif;background:#fdf1d6;color:#24181a;text-align:center;padding:18vh 24px}a{display:inline-block;margin-top:16px;padding:16px 32px;border-radius:12px;background:#f2b32b;color:inherit;font-weight:700;text-decoration:none}</style>
            <h1>Almost there</h1><p>If the game doesn't open by itself, press the button.</p><a href="{{safe}}">Back to the game</a></html>
            """;
    }

    bool Take<T>(string key, out T? value)
    {
        // Two requests at once mustn't both get it.
        lock (cache)
        {
            if (!cache.TryGetValue(key, out value)) return false;
            cache.Remove(key);
            return true;
        }
    }

    // The signature is checked when it's used to sign in; this only ties the answer to the question.
    static string? NonceOf(string idToken)
    {
        try { return new JsonWebToken(idToken).TryGetPayloadValue<string>("nonce", out var nonce) ? nonce : null; }
        catch (ArgumentException) { return null; }
    }

    static MemoryCacheEntryOptions Entry(TimeSpan time) => new() { AbsoluteExpirationRelativeToNow = time };
    static string Secret() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
}
