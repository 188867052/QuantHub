using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/admin/products")]
[RequirePermission("products.manage")]
public sealed class AdminProductsController(AppDbContext db) : ControllerBase
{
    /// <summary>全部商品（含下架），供后台商品管理页展示。</summary>
    [HttpGet]
    public async Task<ActionResult<ProductPageResponse>> List(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var term = (search ?? string.Empty).Trim().ToLower();
        var query = db.Offers.AsNoTracking().AsQueryable();
        if (term.Length > 0)
        {
            query = query.Where(offer =>
                offer.Id.ToLower().Contains(term)
                || offer.Name.ToLower().Contains(term)
                || offer.Category.ToLower().Contains(term)
                || offer.Kind.ToLower().Contains(term)
                || offer.Description.ToLower().Contains(term)
                || offer.Coverage.ToLower().Contains(term)
                || offer.Billing.ToLower().Contains(term)
                || (offer.Tag != null && offer.Tag.ToLower().Contains(term)));
        }

        var total = await query.CountAsync(ct);
        var packageCount = await query.CountAsync(offer => offer.Kind == "Package", ct);
        var itemCount = total - packageCount;
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, totalPages);
        var offers = await query
            .OrderBy(offer => offer.Kind == "Package" ? 0 : 1)
            .ThenBy(offer => offer.SortOrder)
            .ThenBy(offer => offer.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return Ok(new ProductPageResponse(offers.Select(ToDto).ToArray(), total, page, pageSize, packageCount, itemCount));
    }

    /// <summary>新增商品。Id 全局唯一，重复返回 409。</summary>
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] SaveProductRequest request, CancellationToken ct)
    {
        var validation = Validate(request, out var id);
        if (validation is not null) return BadRequest(new { message = validation });
        if (await db.Offers.AnyAsync(x => x.Id == id, ct))
            return Conflict(new { message = "商品编号已存在。" });

        var offer = new Offer { Id = id, Name = string.Empty, Kind = "Item", UpdatedAtUtc = DateTime.UtcNow };
        Apply(offer, request);
        db.Offers.Add(offer);
        await db.SaveChangesAsync(ct);
        return Ok(ToDto(offer));
    }

    /// <summary>更新商品全部字段（含价格、上下架）。不存在返回 404。</summary>
    [HttpPut("{offerId}")]
    public async Task<ActionResult<ProductDto>> Update(
        [FromRoute] string offerId,
        [FromBody] SaveProductRequest request,
        CancellationToken ct)
    {
        var id = (offerId ?? string.Empty).Trim();
        var offer = await db.Offers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (offer is null) return NotFound(new { message = "商品不存在。" });

        var validation = Validate(request, out _);
        if (validation is not null) return BadRequest(new { message = validation });

        Apply(offer, request);
        offer.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return Ok(ToDto(offer));
    }

    /// <summary>仅切换上架状态，便于列表页快速上下架。</summary>
    [HttpPatch("{offerId}/active")]
    public async Task<ActionResult<ProductDto>> SetActive(
        [FromRoute] string offerId,
        [FromBody] SetActiveRequest request,
        CancellationToken ct)
    {
        var id = (offerId ?? string.Empty).Trim();
        var offer = await db.Offers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (offer is null) return NotFound(new { message = "商品不存在。" });
        offer.IsActive = request.IsActive;
        offer.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return Ok(ToDto(offer));
    }

    /// <summary>删除商品。历史订单已保存商品快照，不受影响。</summary>
    [HttpDelete("{offerId}")]
    public async Task<IActionResult> Delete([FromRoute] string offerId, CancellationToken ct)
    {
        var id = (offerId ?? string.Empty).Trim();
        var offer = await db.Offers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (offer is null) return NoContent();
        db.Offers.Remove(offer);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static string? Validate(SaveProductRequest request, out string id)
    {
        id = (request.Id ?? string.Empty).Trim();
        if (id.Length == 0 || id.Length > 64)
            return "商品编号不能为空且不超过 64 字符。";
        if (string.IsNullOrWhiteSpace(request.Name))
            return "商品名称不能为空。";
        if (request.Kind is not ("Package" or "Item"))
            return "商品类型必须是 Package 或 Item。";
        if (request.Price < 0)
            return "价格不能为负数。";
        if (request.OriginalPrice < 0)
            return "原价不能为负数。";
        return null;
    }

    private static void Apply(Offer offer, SaveProductRequest request)
    {
        offer.Name = request.Name.Trim();
        offer.Kind = request.Kind;
        offer.Channel = string.IsNullOrWhiteSpace(request.Channel) ? "download" : request.Channel.Trim();
        offer.Category = (request.Category ?? string.Empty).Trim();
        offer.Description = request.Description ?? string.Empty;
        offer.Coverage = request.Coverage ?? string.Empty;
        offer.Price = request.Price;
        offer.OriginalPrice = request.OriginalPrice;
        offer.Billing = string.IsNullOrWhiteSpace(request.Billing) ? "一次付费" : request.Billing.Trim();
        offer.Tag = request.Tag;
        offer.Featured = request.Featured;
        offer.Exclusive = request.Exclusive;
        offer.Bundle = request.Bundle;
        offer.MonthlyNote = request.MonthlyNote;
        offer.HistoryNote = request.HistoryNote;
        offer.IsActive = request.IsActive;
        offer.SortOrder = request.SortOrder;
        offer.SetFeatures(request.Features);
        offer.SetDetail(request.Detail);
        offer.SetCreditCategories(request.CreditCategories);
    }

    private static ProductDto ToDto(Offer offer) => new(
        offer.Id, offer.Name, offer.Kind, offer.Channel, offer.Category, offer.Description,
        offer.Coverage, offer.Price, offer.OriginalPrice, offer.Billing, offer.Tag,
        offer.Featured, offer.Exclusive, offer.Bundle, offer.MonthlyNote, offer.HistoryNote,
        offer.Features, offer.Detail, offer.CreditCategories, offer.IsActive, offer.SortOrder,
        offer.UpdatedAtUtc);
}

public sealed record ProductDto(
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
    IReadOnlyList<string> Detail,
    IReadOnlyList<string> CreditCategories,
    bool IsActive,
    int SortOrder,
    DateTime UpdatedAtUtc);

public sealed record ProductPageResponse(
    IReadOnlyList<ProductDto> Items,
    int Total,
    int Page,
    int PageSize,
    int PackageCount,
    int ItemCount);

public sealed record SaveProductRequest
{
    public string? Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Kind { get; init; } = "Item";
    public string? Channel { get; init; }
    public string? Category { get; init; }
    public string? Description { get; init; }
    public string? Coverage { get; init; }
    [Range(0, double.MaxValue)] public decimal Price { get; init; }
    [Range(0, double.MaxValue)] public decimal? OriginalPrice { get; init; }
    public string? Billing { get; init; }
    public string? Tag { get; init; }
    public bool Featured { get; init; }
    public bool Exclusive { get; init; }
    public bool Bundle { get; init; }
    public string? MonthlyNote { get; init; }
    public string? HistoryNote { get; init; }
    public IReadOnlyList<string>? Features { get; init; }
    public IReadOnlyList<string>? Detail { get; init; }
    public IReadOnlyList<string>? CreditCategories { get; init; }
    public bool IsActive { get; init; } = true;
    public int SortOrder { get; init; }
}

public sealed record SetActiveRequest
{
    public bool IsActive { get; init; }
}
