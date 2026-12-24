using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SnackShack.Api.Auth;
using SnackShack.Api.Purchases;
using SnackShack.Shared;

namespace SnackShack.Api.Controllers;

/// <param name="Store">"GooglePlay", "AppStore" or "MicrosoftStore".</param>
/// <param name="Token">Google's purchase token, Apple's transaction id, or the Microsoft Store key.</param>
public record RedeemRequest([Required, MaxLength(32)] string Store, [MaxLength(64)] string? ProductId, [Required, MaxLength(16000)] string Token);

/// <summary>Cash packs bought for real money.</summary>
[ApiController]
[Route("api/purchases")]
[Authorize(Policy = AuthPolicies.AnyAccount)]
[EnableRateLimiting(RateLimits.Public)]
public class PurchasesController(StorePurchases purchases, MicrosoftStore microsoft, ServerSettings settings) : ControllerBase
{
    /// <summary>The packs for sale; none while selling is switched off.</summary>
    [HttpGet("packs")]
    public async Task<CashPack[]> Packs(CancellationToken ct) => await settings.PacksAsync(ct) ? Catalog.Packs : [];

    /// <summary>
    /// A purchase the game just made. 200: it's paid out (now or before), tell the store it's done. 409: it's no good.
    /// 502: the store couldn't be asked, keep it and try again later.
    /// </summary>
    [HttpPost("redeem")]
    public async Task<ActionResult<PlayerState>> Redeem(RedeemRequest request, CancellationToken ct)
    {
        try
        {
            return await purchases.RedeemAsync(User.FindFirst("sub")!.Value, request.Store, request.ProductId ?? "", request.Token.Trim(), ct) is { } state
                ? state
                : Problem(statusCode: StatusCodes.Status409Conflict, title: "The Microsoft Store has no unused purchase for you.");
        }
        catch (PurchaseRefusedException e) { return Problem(statusCode: StatusCodes.Status409Conflict, title: e.Message); }
        catch (Exception e) when (e is StoreUnavailableException or HttpRequestException)
        {
            return Problem(statusCode: StatusCodes.Status502BadGateway, title: e is StoreUnavailableException ? e.Message : "The store couldn't be reached. Please try again later.");
        }
    }

    /// <summary>What the Windows game needs to make its Microsoft Store key.</summary>
    [HttpGet("microsoft-ticket")]
    public async Task<ActionResult<object>> MicrosoftTicket(CancellationToken ct)
    {
        try { return new { ticket = await microsoft.TicketAsync(ct) }; }
        catch (StoreUnavailableException e) { return Problem(statusCode: StatusCodes.Status502BadGateway, title: e.Message); }
    }
}
