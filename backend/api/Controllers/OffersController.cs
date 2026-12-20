using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuantFold.Api.Models;
using QuantFold.Api.Services;

namespace QuantFold.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/offers")]
public sealed class OffersController(OfferPricingService pricing) : ControllerBase
{
    /// <summary>Returns the demo catalog: packages and individually purchasable datasets (active only).</summary>
    [HttpGet]
    public async Task<ActionResult<OffersResponse>> Get(CancellationToken cancellationToken)
    {
        var offers = await pricing.GetActiveOffersAsync(cancellationToken);
        var categories = await pricing.GetCategoriesAsync(cancellationToken);
        return Ok(new OffersResponse(
            categories,
            offers.Where(x => x.Kind == OfferKind.Package).Select(ToDto).ToArray(),
            offers.Where(x => x.Kind == OfferKind.Item).Select(ToDto).ToArray()));
    }

    internal static OfferDto ToDto(OfferDefinition offer) => new(
        offer.Id,
        offer.Name,
        offer.Kind,
        offer.Channel,
        offer.Category,
        offer.Description,
        offer.Coverage,
        offer.Price,
        offer.OriginalPrice,
        offer.Billing,
        offer.Tag,
        offer.Featured,
        offer.Exclusive,
        offer.Bundle,
        offer.MonthlyNote,
        offer.HistoryNote,
        offer.Features,
        offer.Detail);
}

public sealed record OffersResponse(
    IReadOnlyList<string> Categories,
    IReadOnlyList<OfferDto> Packages,
    IReadOnlyList<OfferDto> Items);

public sealed record OfferDto(
    string Id,
    string Name,
    OfferKind Kind,
    OfferChannel Channel,
    string Category,
    string Description,
    string Coverage,
    decimal Price,
    decimal? OriginalPrice,
    string Billing,
    string? Tag,
    bool Featured,
    bool Exclusive,
    bool Bundle,
    string? MonthlyNote,
    string? HistoryNote,
    IReadOnlyList<string> Features,
    IReadOnlyList<string> Detail);
