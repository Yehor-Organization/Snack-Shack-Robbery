using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SnackShack.Api.Controllers;

/// <summary>
/// The web admin's Settings screen (the kit's, AppSkeleton/Web/admin): what admins change while the server runs, which is
/// sugar, money, prices and ads (<see cref="ServerSettings"/>).
/// </summary>
[ApiController]
[Route("api/admin/config")]
public class AdminSettingsController(ServerSettings settings) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = "admin:settings.view")]
    public Task<List<ConfigSetting>> Get(CancellationToken ct) => settings.ListAsync(ct);

    public record SetRequest(Dictionary<string, string> Values);

    [HttpPut]
    [Authorize(Policy = "admin:settings.edit")]
    public async Task<IActionResult> Set(SetRequest request, CancellationToken ct) =>
        await settings.SetAsync(request.Values ?? [], ct) is { } error
            ? Problem(statusCode: StatusCodes.Status400BadRequest, title: error)
            : NoContent();

    public record ResetRequest(List<string>? Keys);

    [HttpPost("reset")]
    [Authorize(Policy = "admin:settings.edit")]
    public async Task<IActionResult> Reset(ResetRequest request, CancellationToken ct)
    {
        await settings.ResetAsync(request.Keys, ct);
        return NoContent();
    }
}
