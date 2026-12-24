using AppSkeleton.Server.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SnackShack.Api.Auth;
using SnackShack.Api.Data;

namespace SnackShack.Api.Controllers;

/// <summary>
/// Accounts, for the app (its book syncs to the account, see AccountController.Book) and the web admin
/// (SnackShack.AdminWeb): made in either, signed in with email and password, or with Google, Apple or Microsoft (each
/// once it's configured). A new account has no role, so it can't use the admin until a SuperAdmin gives it one (Access),
/// or its email is in Admin__BootstrapEmails.
/// </summary>
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[EnableRateLimiting(RateLimits.Auth)]
public class AuthController(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    TokenService tokens,
    EmailSender email,
    ExternalSignIn external,
    BrowserSignIn browser,
    ILogger<AuthController> log) : ControllerBase
{
    // Used to spend the same hashing time on unknown emails as on real ones, so response timing doesn't reveal which
    // emails have accounts.
    static readonly string DummyHash = new PasswordHasher<AppUser>().HashPassword(new AppUser(), Guid.NewGuid().ToString());

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        var address = (request.Email ?? "").Trim();
        var user = new AppUser { UserName = address, Email = address };
        var result = await users.CreateAsync(user, request.Password ?? "");
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.Code.Contains("Password") ? nameof(request.Password) : nameof(request.Email), error.Description);
            return ValidationProblem(ModelState);
        }
        log.LogInformation("Account {User} made", user.Id);
        // No verification email yet: the web admin asks for one when it shows the verification step.
        return await tokens.IssueAsync(user, ct: ct) with { IsNew = true };
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync((request.Email ?? "").Trim());
        if (user == null)
        {
            new PasswordHasher<AppUser>().VerifyHashedPassword(new AppUser(), DummyHash, request.Password ?? "");
            return InvalidCredentials();
        }

        // Counts failures and locks the account for a while after too many, to stop password guessing.
        var result = await signIn.CheckPasswordSignInAsync(user, request.Password ?? "", lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            log.LogWarning("Sign-in refused for {User}: {Reason}", user.Id, result.IsLockedOut ? "locked out" : "wrong password");
            return InvalidCredentials();
        }
        return await tokens.IssueAsync(user, ct: ct);
    }

    /// <summary>Which providers are on, and the public ids to sign in with them (the web admin asks before showing buttons).</summary>
    [HttpGet("providers")]
    public AuthProvidersResponse Providers() => external.Providers();

    /// <summary>Signs in with Google, creating the account on first use or linking it to the account with the same email.</summary>
    [HttpPost("google")]
    public Task<ActionResult<AuthResponse>> Google(ExternalSignInRequest request, CancellationToken ct) =>
        ExternalSignInAsync(GoogleTokenVerifier.Provider, "Google", request, ct);

    /// <summary>Signs in with Apple (its web flow, in a popup on the web admin), like <see cref="Google"/>.</summary>
    [HttpPost("apple")]
    public Task<ActionResult<AuthResponse>> Apple(ExternalSignInRequest request, CancellationToken ct) =>
        ExternalSignInAsync(AppleTokenVerifier.Provider, "Apple", request, ct);

    /// <summary>Signs in with a Microsoft account (personal, work or school), like <see cref="Google"/>.</summary>
    [HttpPost("microsoft")]
    public Task<ActionResult<AuthResponse>> Microsoft(ExternalSignInRequest request, CancellationToken ct) =>
        ExternalSignInAsync(MicrosoftTokenVerifier.Provider, "Microsoft", request, ct);

    /// <summary>
    /// The game opens this in the browser to sign in with a provider (<see cref="BrowserSignIn"/>). to: "app", or the port
    /// the game listens on (Windows). challenge: base64url SHA-256 of the game's secret.
    /// </summary>
    [HttpGet("{provider}/start")]
    public IActionResult BrowserStart(string provider, string? to, string? challenge, string? state) =>
        browser.Start(provider, to, challenge, state, CallbackOf(provider)) is { } page ? Redirect(page) : BadRequest();

    /// <summary>Where the providers answer. Each has to know this address: https://{the API}/api/auth/{provider}/callback.</summary>
    [HttpPost("{provider}/callback")]
    [Consumes("application/x-www-form-urlencoded")]
    public IActionResult BrowserCallback(string provider, [FromForm(Name = "id_token")] string? idToken, [FromForm] string? state)
    {
        if (browser.Finish(provider, state, idToken) is not { } link) return BadRequest("This sign-in has run out. Please start again in the game.");
        Response.Headers.CacheControl = "no-store";
        return Content(BrowserSignIn.Page(link), "text/html; charset=utf-8");
    }

    /// <summary>Swaps the code from the link for the provider's ID token, to sign in with or to link to the account.</summary>
    [HttpPost("browser/token")]
    public ActionResult<BrowserSignInResult> BrowserToken(BrowserTokenRequest request) =>
        browser.Collect(request) is { } result ? result : Problem(statusCode: StatusCodes.Status400BadRequest, title: "That sign-in has run out. Please try again.");

    // Behind the proxy the API itself is asked over plain http.
    string CallbackOf(string provider) =>
        $"{(Request.Host.Host is "localhost" or "127.0.0.1" ? Request.Scheme : "https")}://{Request.Host}/api/auth/{provider.ToLowerInvariant()}/callback";

    /// <summary>
    /// The account for a provider's sign-in: the one it's linked to; else, with a verified email, the account with that
    /// email (linked from now on), or a new one. Like any new account, it gets into the admin once it has a role (or its
    /// email is in Admin__BootstrapEmails).
    /// </summary>
    async Task<ActionResult<AuthResponse>> ExternalSignInAsync(string provider, string name, ExternalSignInRequest request, CancellationToken ct)
    {
        if (!external.IsConfigured(provider))
            return Problem(statusCode: StatusCodes.Status404NotFound, title: $"{name} sign-in isn't available.");
        if (await external.VerifyAsync(provider, request.IdToken ?? "") is not { } identity)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: $"{name} sign-in failed. Please try again.");

        var user = await users.FindByLoginAsync(identity.Provider, identity.Subject);
        var created = false;
        if (user == null)
        {
            if (!identity.EmailVerified || string.IsNullOrWhiteSpace(identity.Email))
                return Problem(statusCode: StatusCodes.Status401Unauthorized, title: $"Your {name} account didn't share a verified email address.");

            user = await users.FindByEmailAsync(identity.Email);
            if (user == null)
            {
                user = new AppUser { UserName = identity.Email, Email = identity.Email, EmailConfirmed = true };
                if (!(await users.CreateAsync(user)).Succeeded)
                    return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Couldn't create the account.");
                log.LogInformation("Account {User} made with {Provider}", user.Id, name);
                created = true;
            }
            else if (!user.EmailConfirmed)
            {
                // Nobody had proved owning this address, so its password may be someone else's: signing up with another
                // person's email and waiting for them to sign in this way would otherwise hand over their account.
                // From here on only this sign-in gets in (a password can be set again with Forgot password).
                await users.RemovePasswordAsync(user);
                await tokens.RevokeAllAsync(user.Id, ct);
                user.EmailConfirmed = true;
                await users.UpdateAsync(user);
            }

            if (!(await users.AddLoginAsync(user, new UserLoginInfo(identity.Provider, identity.Subject, name))).Succeeded)
                return Problem(statusCode: StatusCodes.Status500InternalServerError, title: $"Couldn't link your {name} account.");
        }
        // Password sign-in refuses a locked account through Identity's lockout; a provider's sign-in checks itself.
        if (await users.IsLockedOutAsync(user))
            return Problem(statusCode: StatusCodes.Status403Forbidden, title: "This account is locked. Try again later.");
        return await tokens.IssueAsync(user, ct: ct) with { IsNew = created };
    }

    /// <summary>Emails a code for <see cref="ResetPassword"/>. The same answer whether or not the email has an account.</summary>
    [HttpPost("password/forgot")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken ct)
    {
        if (!email.IsAvailable)
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: EmailSender.NotSetUp);

        var user = await users.FindByEmailAsync((request.Email ?? "").Trim());
        if (user?.Email == null)
            return NoContent();

        var code = await users.GeneratePasswordResetTokenAsync(user);
        try
        {
            if (!await email.SendCodeAsync(user.Email, "reset-password", new CodeEmail(
                    "Your Snack Shack Robbery password reset code",
                    "Reset your password",
                    "Enter this code in the Snack Shack Robbery admin, then choose a new password.",
                    code,
                    "If you didn't ask to reset your password, you can ignore this email. Your password stays as it is."), ct))
                return Problem(statusCode: StatusCodes.Status429TooManyRequests, title: email.WaitMessage(user.Email, "reset-password", Response));
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogError(e, "Couldn't send a password reset email");
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Couldn't send the email. Please try again later.");
        }
        return NoContent();
    }

    /// <summary>Sets a new password with the emailed code, signs out every other session and signs this one in.</summary>
    [HttpPost("password/reset")]
    public async Task<ActionResult<AuthResponse>> ResetPassword(ResetPasswordRequest request, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync((request.Email ?? "").Trim());
        // Wrong codes count towards the lockout, so the six digits can't be guessed.
        if (user == null || await users.IsLockedOutAsync(user))
            return InvalidCode();

        var result = await users.ResetPasswordAsync(user, (request.Code ?? "").Trim(), request.NewPassword ?? "");
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken)))
            {
                await users.AccessFailedAsync(user);
                return InvalidCode();
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError(nameof(request.NewPassword), error.Description);
            return ValidationProblem(ModelState);
        }

        // The code proved the inbox is theirs.
        user.EmailConfirmed = true;
        await users.UpdateAsync(user);
        await users.ResetAccessFailedCountAsync(user);
        await tokens.RevokeAllAsync(user.Id, ct);
        return await tokens.IssueAsync(user, ct: ct);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshRequest request, CancellationToken ct)
    {
        var response = await tokens.RefreshAsync(request.RefreshToken ?? "", ct);
        return response == null ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Session expired. Please sign in again.") : response;
    }

    /// <summary>Anonymous because the access token may already be expired; holding the refresh token is the proof.</summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request, CancellationToken ct)
    {
        await tokens.RevokeAsync(request.RefreshToken ?? "", ct);
        return NoContent();
    }

    // Same answer for unknown email, wrong password and locked account, so none of them can be told apart.
    ActionResult InvalidCredentials() => Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid email or password.");

    ActionResult InvalidCode() => Problem(statusCode: StatusCodes.Status400BadRequest, title: "That code is wrong or has expired.");
}
