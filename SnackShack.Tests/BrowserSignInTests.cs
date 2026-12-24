using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using AppSkeleton.Server.Auth;
using Microsoft.Extensions.Caching.Memory;
using SnackShack.Api.Auth;

namespace SnackShack.Tests;

public class BrowserSignInTests
{
    const string Callback = "https://api.example.com/api/auth/google/callback", Verifier = "a secret only the game knows";
    static readonly string Challenge = Base64Url.EncodeToString(SHA256.HashData(Encoding.UTF8.GetBytes(Verifier)));

    readonly BrowserSignIn browser = new(new MemoryCache(new MemoryCacheOptions()),
        new ExternalSignIn(new GoogleTokenVerifier(new GoogleOptions { ClientId = "web-client" }), new AppleTokenVerifier(new AppleOptions()), new MicrosoftTokenVerifier(new MicrosoftOptions())));

    static string Token(string? nonce)
    {
        static string Part(string json) => Base64Url.EncodeToString(Encoding.UTF8.GetBytes(json));
        return Part("""{"alg":"RS256"}""") + "." + Part($$"""{"nonce":"{{nonce}}"}""") + "." + Part("signature");
    }

    (string Handle, string Nonce) Begin(string to = "app")
    {
        var query = HttpUtility.ParseQueryString(new Uri(browser.Start("google", to, Challenge, "game-state", Callback)!).Query);
        Assert.Equal(("web-client", Callback, "form_post"), (query["client_id"], query["redirect_uri"], query["response_mode"]));
        return (query["state"]!, query["nonce"]!);
    }

    [Fact]
    public void The_game_gets_the_token_once_with_its_secret()
    {
        var (handle, nonce) = Begin();
        var link = browser.Finish("google", handle, Token(nonce))!;
        Assert.StartsWith("snackshack-auth://done?state=game-state&code=", link);
        Assert.DoesNotContain(Token(nonce), link);
        var code = link[(link.LastIndexOf('=') + 1)..];
        Assert.Equal(new BrowserSignInResult("google", Token(nonce)), browser.Collect(new(code, Verifier)));
        Assert.Null(browser.Collect(new(code, Verifier)));
        Assert.Null(browser.Finish("google", handle, Token(nonce)));
    }

    [Fact]
    public void Whoever_catches_the_link_cant_use_it()
    {
        var (handle, nonce) = Begin("50123");
        var link = browser.Finish("google", handle, Token(nonce))!;
        Assert.StartsWith("http://127.0.0.1:50123/?state=", link);
        Assert.Null(browser.Collect(new(link[(link.LastIndexOf('=') + 1)..], "a guess")));
    }

    [Fact]
    public void An_answer_nobody_asked_for_is_refused()
    {
        Assert.Null(browser.Finish("google", "made up", Token("x")));
        Assert.EndsWith("&error=1", browser.Finish("google", Begin().Handle, Token("another question's")));
        Assert.EndsWith("&error=1", browser.Finish("google", Begin().Handle, "not a token"));
        Assert.Null(browser.Finish("apple", Begin().Handle, Token("x")));
    }

    [Theory]
    [InlineData("google", "https://evil.example.com")]
    [InlineData("google", "80")]
    [InlineData("google", null)]
    [InlineData("microsoft", "app")]
    [InlineData("other", "app")]
    public void Only_hands_back_to_the_game_and_only_providers_that_are_on(string provider, string? to) =>
        Assert.Null(browser.Start(provider, to, Challenge, "game-state", Callback));
}
