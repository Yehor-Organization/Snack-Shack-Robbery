using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SnackShack.Api.Auth;
using SnackShack.Api.Data;
using AppSkeleton.Server.Auth;

namespace SnackShack.Api.Controllers;

/// <summary>
/// Your own account, from the app or the web admin: linked sign-ins, verifying its email, its password, and
/// deleting it.
/// </summary>
[ApiController]
[Route("api/account")]
// Open before the email is verified: this is where it gets verified.
[Authorize(Policy = AuthPolicies.AnyAccount)]
[EnableRateLimiting(RateLimits.Auth)]
public class AccountController(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    TokenService tokens,
    EmailSender email,
    ExternalSignIn external,
    ILogger<AccountController> log) : ControllerBase
{
    string? UserId => User.FindFirst("sub")?.Value;

    [HttpGet]
    public async Task<ActionResult<AccountResponse>> Get()
    {
        if (await users.FindByIdAsync(UserId ?? "") is not { } user)
            return Unauthorized();
        return new AccountResponse(user.Id, user.Email ?? "", user.CreatedAt, await users.HasPasswordAsync(user), user.EmailConfirmed,
            [.. (await users.GetLoginsAsync(user)).Select(l => l.LoginProvider)]);
    }

    /// <summary>Links a Google, Apple or Microsoft account, so either way signs in to the same game.</summary>
    [HttpPost("logins/{provider}")]
    public async Task<IActionResult> Link(string provider, ExternalSignInRequest request)
    {
        if (await users.FindByIdAsync(UserId ?? "") is not { } user)
            return Unauthorized();
        if (!external.IsConfigured(provider))
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "That sign-in isn't available.");
        if (await external.VerifyAsync(provider, request.IdToken ?? "") is not { } identity)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "That sign-in failed. Please try again.");
        if (await users.FindByLoginAsync(identity.Provider, identity.Subject) is { } owner)
            return owner.Id == user.Id ? NoContent()
                : Problem(statusCode: StatusCodes.Status409Conflict, title: $"That {identity.Provider} account already has a game of its own.");
        if ((await users.GetLoginsAsync(user)).Any(l => l.LoginProvider == identity.Provider))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: $"Another {identity.Provider} account is linked already. Unlink it first.");
        var linked = await users.AddLoginAsync(user, new UserLoginInfo(identity.Provider, identity.Subject, identity.Provider));
        return linked.Succeeded ? NoContent() : Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Couldn't link the account.");
    }

    /// <summary>Unlinks one, unless it's the only way left to sign in.</summary>
    [HttpDelete("logins/{provider}")]
    public async Task<IActionResult> Unlink(string provider)
    {
        if (await users.FindByIdAsync(UserId ?? "") is not { } user)
            return Unauthorized();
        var logins = await users.GetLoginsAsync(user);
        if (logins.FirstOrDefault(l => string.Equals(l.LoginProvider, provider, StringComparison.OrdinalIgnoreCase)) is not { } login)
            return NoContent();
        if (logins.Count == 1 && !await users.HasPasswordAsync(user))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Set a password first, or you couldn't sign in any more.");
        await users.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);
        return NoContent();
    }

    /// <summary>
    /// Deletes the account and its game for good: its sessions go with it (they're tied to the account). The app asks
    /// first; App Store and Play rules ask that an account can be deleted from inside the app.
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> Delete(CancellationToken ct)
    {
        if (await users.FindByIdAsync(UserId ?? "") is not { } user)
            return Unauthorized();
        await tokens.RevokeAllAsync(user.Id, ct);
        var result = await users.DeleteAsync(user);
        if (!result.Succeeded)
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Couldn't delete the account. Please try again.");
        log.LogInformation("Account {User} deleted", user.Id);
        return NoContent();
    }

    /// <summary>Emails a code for <see cref="VerifyEmail"/>. Nothing to do when the email is already verified.</summary>
    [HttpPost("verify-email/send")]
    public async Task<IActionResult> SendVerificationCode(CancellationToken ct)
    {
        if (await users.FindByIdAsync(UserId ?? "") is not { } user)
            return Unauthorized();
        if (user.EmailConfirmed)
            return NoContent();
        if (user.Email == null || !email.IsAvailable)
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: EmailSender.NotSetUp);

        var code = await users.GenerateEmailConfirmationTokenAsync(user);
        try
        {
            if (!await email.SendCodeAsync(user.Email, "verify-email", new CodeEmail(
                    "Verify your Snack Shack Robbery email",
                    "Verify your email",
                    "Enter this code in Snack Shack Robbery to finish setting up your account.",
                    code,
                    "If you didn't create a Snack Shack Robbery account, you can ignore this email."), ct))
                return Problem(statusCode: StatusCodes.Status429TooManyRequests, title: email.WaitMessage(user.Email, "verify-email", Response));
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogError(e, "Couldn't send an email verification code");
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Couldn't send the email. Please try again later.");
        }
        return NoContent();
    }

    /// <summary>
    /// Marks the email verified with the emailed code. The access token still says unverified until it's renewed, so the
    /// web admin refreshes its session afterwards.
    /// </summary>
    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(VerifyEmailRequest request)
    {
        if (await users.FindByIdAsync(UserId ?? "") is not { } user)
            return Unauthorized();
        if (user.EmailConfirmed)
            return NoContent();
        // Wrong codes count towards the lockout, so the six digits can't be guessed.
        if (await users.IsLockedOutAsync(user))
            return Problem(statusCode: StatusCodes.Status403Forbidden, title: "Too many wrong codes. Try again in 15 minutes.");

        var result = await users.ConfirmEmailAsync(user, (request.Code ?? "").Trim());
        if (!result.Succeeded)
        {
            await users.AccessFailedAsync(user);
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "That code is wrong or has expired.");
        }
        await users.ResetAccessFailedCountAsync(user);
        return NoContent();
    }

    /// <summary>Changes the password. Every other session is signed out; the response is a fresh session for this one.</summary>
    [HttpPost("password")]
    public async Task<ActionResult<AuthResponse>> ChangePassword(ChangePasswordRequest request, CancellationToken ct)
    {
        if (await users.FindByIdAsync(UserId ?? "") is not { } user)
            return Unauthorized();

        // An account made with Google, Apple or Microsoft has none yet: this sets its first.
        var first = !await users.HasPasswordAsync(user);
        if (!first && !(await signIn.CheckPasswordSignInAsync(user, request.CurrentPassword ?? "", lockoutOnFailure: true)).Succeeded)
            return Problem(statusCode: StatusCodes.Status403Forbidden, title: "Incorrect password.");
        var result = first ? await users.AddPasswordAsync(user, request.NewPassword ?? "")
            : await users.ChangePasswordAsync(user, request.CurrentPassword ?? "", request.NewPassword ?? "");
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(nameof(request.NewPassword), error.Description);
            return ValidationProblem(ModelState);
        }
        await tokens.RevokeAllAsync(user.Id, ct);
        return await tokens.IssueAsync(user, ct: ct);
    }
}
