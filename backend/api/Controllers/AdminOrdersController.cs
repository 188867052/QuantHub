using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QdcData.Api.Data;
using QdcData.Api.Security;

namespace QdcData.Api.Controllers;

/// <summary>Read-only order list for authorized operators (order management).</summary>
[ApiController]
[Route("api/admin/orders")]
public sealed class AdminOrdersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [RequirePermission("orders.manage")]
    public async Task<ActionResult<IReadOnlyList<ManagedOrderResponse>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var statusFilter = (status ?? string.Empty).Trim();
        var searchFilter = (search ?? string.Empty).Trim();

        var query =
            from order in db.Orders.AsNoTracking()
            join user in db.Users.AsNoTracking() on order.UserId equals user.Id
            select new { Order = order, user.Email };

        if (statusFilter.Length > 0)
            query = query.Where(x => x.Order.Status == statusFilter);

        if (searchFilter.Length > 0)
            query = query.Where(x =>
                x.Order.OrderNo.Contains(searchFilter) ||
                x.Email.Contains(searchFilter));

        var rows = await query
            .OrderByDescending(x => x.Order.Id)
            .Take(500)
            .Select(x => new
            {
                x.Order.Id,
                x.Order.OrderNo,
                x.Email,
                x.Order.Status,
                x.Order.ListAmount,
                x.Order.CreditAmount,
                x.Order.TotalAmount,
                x.Order.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        var orderIds = rows.Select(x => x.Id).ToArray();
        var items = await db.OrderItems.AsNoTracking()
            .Where(x => orderIds.Contains(x.OrderId))
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
        var grouped = items
            .GroupBy(x => x.OrderId)
            .ToDictionary(
                x => x.Key,
                x => x.Select(i => new OrderLine(i.OfferId, i.Name, i.Kind, i.Price)).ToArray());

        return Ok(rows.Select(x => new ManagedOrderResponse(
            x.Id,
            x.OrderNo,
            x.Email,
            x.Status,
            x.ListAmount,
            x.CreditAmount,
            x.TotalAmount,
            x.CreatedAtUtc,
            grouped.TryGetValue(x.Id, out var lines) ? lines : [])).ToArray());
    }
}

/// <summary>Order shown to an authorized operator, including the placing user and line items.</summary>
public sealed record ManagedOrderResponse(
    int Id,
    string OrderNo,
    string UserEmail,
    string Status,
    decimal ListAmount,
    decimal CreditAmount,
    decimal TotalAmount,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<OrderLine> Items);
