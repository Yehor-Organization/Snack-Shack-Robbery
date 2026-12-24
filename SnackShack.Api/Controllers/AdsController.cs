using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SnackShack.Api.Ads;
using SnackShack.Api.Auth;

namespace SnackShack.Api.Controllers;

public record AdTokenRequest(string Kind);

/// <summary>Ads a player chooses to watch, for sugar or cash.</summary>
[ApiController]
[Route("api/ads")]
[Authorize(Policy = AuthPolicies.AnyAccount)]
[EnableRateLimiting(RateLimits.Public)]
public class AdsController(AdRewards rewards, ILogger<AdsController> log) : ControllerBase
{
    string UserId => User.FindFirst("sub")!.Value;

    /// <param name="platform">android or ios; there are no ads anywhere else.</param>
    [HttpGet]
    public Task<AdsResponse> Status([FromQuery] string? platform, CancellationToken ct) => rewards.StatusAsync(UserId, (platform ?? "").ToLowerInvariant(), ct);

    [HttpPost("token")]
    public async Task<ActionResult<AdTokenResponse>> Start(AdTokenRequest request, CancellationToken ct) =>
        await rewards.StartAsync(UserId, request.Kind, ct) is { } token
            ? token
            : Problem(statusCode: StatusCodes.Status409Conflict, title: "There's no ad to watch right now.");

    /// <summary>
    /// AdMob's server-side verification callback, set as each ad unit's callback URL. Always 200 once the signature is
    /// right, even for a token that isn't ours (AdMob's own test call), so AdMob doesn't retry.
    /// </summary>
    [HttpGet("reward")]
    [AllowAnonymous]
    [DisableRateLimiting]
    public async Task<IActionResult> Watched([FromServices] AdMobVerifier verifier, CancellationToken ct)
    {
        if (!await verifier.VerifyAsync(Request.QueryString.Value?.TrimStart('?') ?? "", ct))
            return BadRequest();
        if (!await rewards.GrantAsync(Request.Query["custom_data"].ToString(), Request.Query["transaction_id"].ToString(), ct))
            log.LogInformation("AdMob reward not paid out (transaction {Transaction})", Request.Query["transaction_id"].ToString());
        return Ok();
    }
}
