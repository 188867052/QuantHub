using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using QuantFold.Api.Services;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(AppDbContext db, OfferPricingService pricing) : ControllerBase
{
    /// <summary>Prices a selection. Safe to call anonymously; credits require a signed-in account.</summary>
    [HttpPost("quote")]
    [AllowAnonymous]
    public async Task<ActionResult<QuoteResponse>> Quote(QuoteRequest request, CancellationToken cancellationToken)
    {
        var activeById = (await pricing.GetActiveOffersAsync(cancellationToken))
            .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);
        var allById = await pricing.GetAllByIdAsync(cancellationToken);
        if (!TryNormalize(request.OfferIds, activeById, allById, out var ids, out var error))
            return BadRequest(new { message = error });

        var quote = await BuildQuoteAsync(ids, cancellationToken);
        return Ok(new QuoteResponse(
            quote.SignedIn,
            quote.Offers.Select(x => new QuoteLine(x.Id, x.Name, x.Price, x.Billing)).ToArray(),
            quote.ListPrice,
            quote.CreditAmount,
            quote.TotalAmount,
            quote.AlreadyOwned));
    }

    /// <summary>Creates a demo order. No payment is collected.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<OrderResponse>> Create(OrderRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "请先登录后再提交订单。" });
        var activeById = (await pricing.GetActiveOffersAsync(cancellationToken))
            .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);
        var allById = await pricing.GetAllByIdAsync(cancellationToken);
        if (!TryNormalize(request.OfferIds, activeById, allById, out var ids, out var error))
            return BadRequest(new { message = error });

        var quote = await BuildQuoteAsync(ids, cancellationToken);
        if (quote.AlreadyOwned.Count > 0)
            return Conflict(new { message = $"已拥有：{string.Join("、", quote.AlreadyOwned)}，请取消勾选后重试。" });

        var order = new Order
        {
            UserId = userId,
            OrderNo = $"QF{DateTimeOffset.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}",
            Status = "Confirmed",
            ListAmount = quote.ListPrice,
            CreditAmount = quote.CreditAmount,
            TotalAmount = quote.TotalAmount,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            Items = quote.Offers.Select(x => new OrderItem
            {
                OfferId = x.Id,
                Name = x.Name,
                Kind = x.Kind,
                Price = x.Price
            }).ToList()
        };

        var orderManagerIds = await (
            from userRole in db.UserRoles.AsNoTracking()
            join rolePermission in db.RolePermissions.AsNoTracking()
                on userRole.RoleKey equals rolePermission.RoleKey
            where rolePermission.PermissionKey == "orders.manage"
            select userRole.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var createdAtUtc = DateTimeOffset.UtcNow;
        db.Orders.Add(order);
        db.Notifications.Add(new Notification
        {
            UserId = userId,
            Kind = "Order",
            Title = "订单已确认",
            Message = $"订单 {order.OrderNo} 已确认，共 {order.Items.Count} 项，应付 ¥{order.TotalAmount:N2}。",
            LinkUrl = "/orders",
            CreatedAtUtc = createdAtUtc
        });
        db.Notifications.AddRange(orderManagerIds.Select(adminId => new Notification
        {
            UserId = adminId,
            Kind = "OrderAdmin",
            Title = "收到新订单",
            Message = $"订单 {order.OrderNo} 已创建，包含 {order.Items.Count} 项，订单金额 ¥{order.TotalAmount:N2}，请前往后台查看。",
            LinkUrl = "/admin/orders",
            CreatedAtUtc = createdAtUtc
        }));
        await db.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(order));
    }

    /// <summary>Orders placed by the signed-in account (paged).</summary>
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<OrderHistoryPage>> GetMine(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "请先登录。" });

        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

        var baseQuery = db.Orders.AsNoTracking().Where(x => x.UserId == userId);

        // SQLite 不支持对 decimal 做服务端 SUM，订单量小，取回内存求和即可。
        var amounts = await baseQuery
            .Select(x => x.TotalAmount)
            .ToListAsync(cancellationToken);
        var totalAmount = amounts.Sum();

        var query = baseQuery;
        var searchFilter = (search ?? string.Empty).Trim();
        if (searchFilter.Length > 0)
        {
            query = query.Where(x =>
                x.OrderNo.Contains(searchFilter) ||
                x.Items.Any(item =>
                    item.Name.Contains(searchFilter) ||
                    item.OfferId.Contains(searchFilter)));
        }

        var total = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, totalPages);

        var orders = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        var orderIds = orders.Select(x => x.Id).ToArray();
        var items = orderIds.Length == 0
            ? Array.Empty<OrderItem>()
            : await db.OrderItems.AsNoTracking()
                .Where(x => orderIds.Contains(x.OrderId))
                .ToArrayAsync(cancellationToken);
        var grouped = items.GroupBy(x => x.OrderId)
            .ToDictionary(x => x.Key, x => x.ToArray());

        var pageItems = orders.Select(x => new OrderResponse(
            x.Id, x.OrderNo, x.Status, x.ListAmount, x.CreditAmount, x.TotalAmount, x.CreatedAtUtc,
            (grouped.TryGetValue(x.Id, out var lines) ? lines : [])
                .Select(i => new OrderLine(i.OfferId, i.Name, i.Kind, i.Price)).ToArray())).ToArray();

        return Ok(new OrderHistoryPage(pageItems, total, page, pageSize, totalAmount));
    }

    /// <summary>Confirmed data products owned by the signed-in account.</summary>
    [HttpGet("my-data")]
    [Authorize]
    public async Task<ActionResult<MyDataResponse>> GetMyData(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "请先登录。" });

        var purchasedItems = await (
            from order in db.Orders.AsNoTracking()
            join item in db.OrderItems.AsNoTracking() on order.Id equals item.OrderId
            where order.UserId == userId && order.Status == "Confirmed"
            // SQLite cannot sort DateTimeOffset values; order IDs increase with creation time.
            orderby order.Id descending, item.Id
            select new
            {
                item.OfferId,
                item.Name,
                item.Kind,
                item.Price,
                order.OrderNo,
                PurchasedAtUtc = order.CreatedAtUtc
            }).ToListAsync(cancellationToken);

        var offers = await pricing.GetAllByIdAsync(cancellationToken);
        var items = purchasedItems
            .GroupBy(item => item.OfferId, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .Select(item =>
            {
                offers.TryGetValue(item.OfferId, out var offer);
                return new MyDataItem(
                    item.OfferId,
                    item.Name,
                    item.Kind,
                    offer?.Category ?? "数据",
                    offer?.Channel ?? "download",
                    offer?.Description ?? string.Empty,
                    offer?.Coverage ?? string.Empty,
                    item.Price,
                    item.OrderNo,
                    item.PurchasedAtUtc);
            })
            .ToArray();

        return Ok(new MyDataResponse(items, items.Length));
    }

    private async Task<QuoteResult> BuildQuoteAsync(IReadOnlyList<string> ids, CancellationToken cancellationToken)
    {
        var byId = (await pricing.GetActiveOffersAsync(cancellationToken))
            .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);
        var offers = ids.Select(id => byId[id]).ToArray();
        var listPrice = offers.Sum(x => x.Price);
        var signedIn = TryGetUserId(out var userId);
        if (!signedIn)
            return new QuoteResult(offers, listPrice, 0m, listPrice, [], false);

        var owned = await db.Orders.AsNoTracking()
            .Where(x => x.UserId == userId && x.Status == "Confirmed")
            .SelectMany(x => x.Items)
            .Select(x => new { x.OfferId, x.Kind })
            .Distinct()
            .ToListAsync(cancellationToken);

        var ownedIds = owned.Select(x => x.OfferId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var alreadyOwned = offers.Where(x => ownedIds.Contains(x.Id)).Select(x => x.Name).ToArray();

        decimal credit = 0m;
        if (alreadyOwned.Length == 0 && offers.Any(x => x.Kind == "Package"))
        {
            var covered = offers.Where(x => x.Kind == "Package")
                .SelectMany(x => x.CreditCategories)
                .ToHashSet(StringComparer.Ordinal);
            credit = owned.Where(x => x.Kind == "Item")
                .Select(x => byId.TryGetValue(x.OfferId, out var offer) ? offer : null)
                .Where(x => x is not null && covered.Contains(x.Category))
                .Sum(x => x!.Price);
            credit = Math.Min(credit, listPrice);
        }

        return new QuoteResult(offers, listPrice, credit, Math.Max(0m, listPrice - credit), alreadyOwned, true);
    }

    private static bool TryNormalize(
        IReadOnlyList<string>? offerIds,
        IReadOnlyDictionary<string, OfferDefinition> activeById,
        IReadOnlyDictionary<string, OfferDefinition> allById,
        out IReadOnlyList<string> ids,
        out string error)
    {
        ids = [];
        error = string.Empty;
        if (offerIds is null || offerIds.Count == 0)
        {
            error = "请至少选择一项商品。";
            return false;
        }
        if (offerIds.Count > 50)
        {
            error = "一次最多选择 50 项商品。";
            return false;
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var normalized = new List<string>();
        foreach (var raw in offerIds)
        {
            var id = raw?.Trim() ?? string.Empty;
            if (id.Length == 0) continue;
            if (!activeById.TryGetValue(id, out var offer))
            {
                error = allById.ContainsKey(id)
                    ? $"商品已下架：{id}"
                    : $"商品编号无效：{id}";
                return false;
            }
            if (seen.Add(offer.Id)) normalized.Add(offer.Id);
        }
        if (normalized.Count == 0)
        {
            error = "请至少选择一项有效商品。";
            return false;
        }
        ids = normalized;
        return true;
    }

    private bool TryGetUserId(out int userId)
    {
        userId = 0;
        return User.Identity?.IsAuthenticated == true
            && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
    }

    private static OrderResponse ToResponse(Order order) => new(
        order.Id, order.OrderNo, order.Status, order.ListAmount, order.CreditAmount, order.TotalAmount,
        order.CreatedAtUtc,
        order.Items.Select(x => new OrderLine(x.OfferId, x.Name, x.Kind, x.Price)).ToArray());

    private sealed record QuoteResult(
        IReadOnlyList<OfferDefinition> Offers,
        decimal ListPrice,
        decimal CreditAmount,
        decimal TotalAmount,
        IReadOnlyList<string> AlreadyOwned,
        bool SignedIn);
}

public sealed record QuoteRequest
{
    [Required]
    public required IReadOnlyList<string> OfferIds { get; init; }
}

public sealed record OrderRequest
{
    [Required]
    public required IReadOnlyList<string> OfferIds { get; init; }
}

public sealed record QuoteLine(string OfferId, string Name, decimal Price, string Billing);

public sealed record QuoteResponse(
    bool SignedIn,
    IReadOnlyList<QuoteLine> Items,
    decimal ListPrice,
    decimal CreditAmount,
    decimal TotalAmount,
    IReadOnlyList<string> AlreadyOwned);

public sealed record OrderLine(string OfferId, string Name, string Kind, decimal Price);

public sealed record OrderResponse(
    int Id,
    string OrderNo,
    string Status,
    decimal ListAmount,
    decimal CreditAmount,
    decimal TotalAmount,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<OrderLine> Items);

public sealed record OrderHistoryPage(
    IReadOnlyList<OrderResponse> Items,
    int Total,
    int Page,
    int PageSize,
    decimal TotalAmount);

public sealed record MyDataResponse(IReadOnlyList<MyDataItem> Items, int Total);

public sealed record MyDataItem(
    string OfferId,
    string Name,
    string Kind,
    string Category,
    string Channel,
    string Description,
    string Coverage,
    decimal Price,
    string OrderNo,
    DateTimeOffset PurchasedAtUtc);
