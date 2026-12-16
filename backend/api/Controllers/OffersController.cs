using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QdcData.Api.Models;

namespace QdcData.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/offers")]
public sealed class OffersController : ControllerBase
{
    /// <summary>Returns the demo catalog: packages and individually purchasable datasets.</summary>
    [HttpGet]
    public ActionResult<OffersResponse> Get() => Ok(new OffersResponse(
        OfferCatalog.Categories,
        OfferCatalog.Packages.Select(ToDto).ToArray(),
        OfferCatalog.Items.Select(ToDto).ToArray()));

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
    string Kind,
    string Channel,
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
