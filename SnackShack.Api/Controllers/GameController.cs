using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SnackShack.Api.Auth;
using SnackShack.Api.Game;

namespace SnackShack.Api.Controllers;

/// <summary>The signed-in player's game. The game plays offline and sends what was done here once it's online.</summary>
[ApiController]
[Route("api/game")]
[Authorize(Policy = AuthPolicies.AnyAccount)]
[EnableRateLimiting(RateLimits.Public)]
public class GameController(Players players) : ControllerBase
{
    [HttpPost("sync")]
    [RequestSizeLimit(512 * 1024)]
    public async Task<ActionResult<SyncResponse>> Sync(SyncRequest request, CancellationToken ct)
    {
        if (request.Ops.Count > Players.MaxOps)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Send at most {Players.MaxOps} at a time.");
        if (request.Ops.Any(o => o == null || o.Id is not { Length: > 0 and <= 64 }))
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Everything done needs an id.");
        return await players.SyncAsync(User.FindFirst("sub")!.Value, request, ct);
    }
}
