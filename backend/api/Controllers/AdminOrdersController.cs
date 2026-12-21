using AutoMapper;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

/// <summary>Read-only order list and Excel export for authorized operators (order management).</summary>
[ApiController]
[Route("api/admin/orders")]
public sealed class AdminOrdersController(AppDbContext db, IMapper mapper) : ControllerBase
{
    private const string OrderSheetName = "订单列表";
    private const string ItemSheetName = "商品明细";
    private const string BeijingTimeFormat = "yyyy-mm-dd hh:mm:ss";

    [HttpGet]
    [RequirePermission("orders.manage")]
    public async Task<ActionResult<ManagedOrderPageResponse>> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var query = BuildQuery(status, search);

        var total = await query.CountAsync(cancellationToken);
        page = Paging.ClampPage(page, total, pageSize);
        // SQLite 把 decimal 存成 TEXT，服务端 SUM 无法翻译（与 OrdersController 一致：取列后在内存求和）。
        var amounts = await query
            .Select(x => new { x.Order.TotalAmount, x.Order.CreditAmount })
            .ToListAsync(cancellationToken);
        var stats = new ManagedOrderStats(
            total,
            total == 0 ? 0 : await query.Select(x => x.Order.UserId).Distinct().CountAsync(cancellationToken),
            amounts.Sum(x => x.TotalAmount),
            amounts.Sum(x => x.CreditAmount));

        var rows = await query
            .OrderByDescending(x => x.Order.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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
                x => mapper.Map<IReadOnlyList<OrderLine>>(x));

        var orders = rows.Select(x => new ManagedOrderResponse(
            x.Id,
            x.OrderNo,
            x.Email,
            x.Status,
            x.ListAmount,
            x.CreditAmount,
            x.TotalAmount,
            x.CreatedAtUtc,
            grouped.TryGetValue(x.Id, out var lines) ? lines : [])).ToArray();

        return Ok(new ManagedOrderPageResponse(orders, total, page, pageSize, stats));
    }

    /// <summary>
    /// 按当前状态与搜索条件导出全部订单为 Excel（.xlsx），不受列表分页限制。
    /// 工作簿包含「订单列表」（一行一单，对齐页面表格）与「商品明细」（一行一个订单商品）两个工作表。
    /// </summary>
    [HttpGet("export")]
    [RequirePermission("orders.manage")]
    public async Task<IActionResult> Export(
        [FromQuery] string? status,
        [FromQuery] string? search,
        CancellationToken cancellationToken = default)
    {
        var query = BuildQuery(status, search);

        var orders = await query
            .OrderByDescending(x => x.Order.Id)
            .Select(x => new OrderExportRow
            {
                Id = x.Order.Id,
                OrderNo = x.Order.OrderNo,
                Email = x.Email,
                Status = x.Order.Status,
                ListAmount = x.Order.ListAmount,
                CreditAmount = x.Order.CreditAmount,
                TotalAmount = x.Order.TotalAmount,
                CreatedAtUtc = x.Order.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        // 明细直接与筛选后的订单查询做连接，避免订单很多时 IN (...) 超过 SQLite 参数上限。
        var items = await (
            from item in db.OrderItems.AsNoTracking()
            join row in query on item.OrderId equals row.Order.Id
            orderby item.Id
            select new OrderItemExportRow
            {
                OrderId = item.OrderId,
                OfferId = item.OfferId,
                Name = item.Name,
                Kind = item.Kind,
                Price = item.Price
            })
            .ToListAsync(cancellationToken);
        var itemsByOrder = items
            .GroupBy(x => x.OrderId)
            .ToDictionary(x => x.Key, x => x.ToList());

        using var workbook = new XLWorkbook();
        BuildOrderSheet(workbook, orders, itemsByOrder);
        BuildItemSheet(workbook, orders, items);

        // 直接流式返回，省掉 ToArray() 产生的整份工作簿副本；流由框架在响应结束后释放。
        var stream = new MemoryStream();
        try
        {
            workbook.SaveAs(stream);
            stream.Position = 0;
        }
        catch
        {
            stream.Dispose();
            throw;
        }

        var fileName = $"订单-{DateTime.UtcNow.Add(BeijingTime.Offset):yyyyMMdd-HHmm}.xlsx";
        return File(stream, ExcelTableStyle.ContentType, fileName);
    }

    private IQueryable<OrderWithCustomer> BuildQuery(string? status, string? search)
    {
        var statusFilter = (status ?? string.Empty).Trim();
        var searchFilter = search.SearchTerm();
        var statusProvided = statusFilter.Length > 0;
        var statusParsed = Enum.TryParse<OrderStatus>(statusFilter, ignoreCase: true, out var statusValue);

        var query =
            from order in db.Orders.AsNoTracking()
            join user in db.Users.AsNoTracking() on order.UserId equals user.Id
            select new OrderWithCustomer { Order = order, Email = user.Email };

        // 传入了状态但无法解析时返回空集，与改造前「按未知字符串过滤」的行为一致。
        if (statusProvided && !statusParsed)
            query = query.Where(x => false);
        else if (statusParsed)
            query = query.Where(x => x.Order.Status == statusValue);

        if (searchFilter.Length > 0)
            query = query.Where(x =>
                x.Order.OrderNo.Contains(searchFilter) ||
                x.Email.Contains(searchFilter));

        return query;
    }

    private static void BuildOrderSheet(
        XLWorkbook workbook,
        IReadOnlyList<OrderExportRow> orders,
        IReadOnlyDictionary<int, List<OrderItemExportRow>> itemsByOrder)
    {
        var sheet = workbook.Worksheets.Add(OrderSheetName);
        string[] headers =
        [
            "订单号", "客户邮箱", "状态", "商品项数", "商品明细",
            "原价(元)", "抵扣(元)", "实付(元)", "下单时间(北京时间)"
        ];
        int[] widths = [24, 30, 10, 10, 52, 13, 13, 13, 22];

        for (var column = 0; column < headers.Length; column++)
            sheet.Cell(1, column + 1).Value = headers[column];

        var row = 2;
        foreach (var order in orders)
        {
            var lines = itemsByOrder.TryGetValue(order.Id, out var found) ? found : [];
            sheet.Cell(row, 1).Value = order.OrderNo;
            sheet.Cell(row, 2).Value = order.Email;
            sheet.Cell(row, 3).Value = StatusLabel(order.Status);
            sheet.Cell(row, 4).Value = lines.Count;
            sheet.Cell(row, 5).Value = string.Join("、", lines.Select(x => x.Name));
            WriteMoney(sheet.Cell(row, 6), order.ListAmount);
            WriteMoney(sheet.Cell(row, 7), order.CreditAmount);
            WriteMoney(sheet.Cell(row, 8), order.TotalAmount);
            WriteBeijingTime(sheet.Cell(row, 9), order.CreatedAtUtc);
            row++;
        }

        ExcelTableStyle.Apply(sheet, headers.Length, widths, row - 1);
        sheet.Column(4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    }

    private static void BuildItemSheet(
        XLWorkbook workbook,
        IReadOnlyList<OrderExportRow> orders,
        IReadOnlyList<OrderItemExportRow> items)
    {
        var sheet = workbook.Worksheets.Add(ItemSheetName);
        string[] headers = ["订单号", "客户邮箱", "下单时间(北京时间)", "商品编号", "商品名称", "类型", "单价(元)"];
        int[] widths = [24, 30, 22, 22, 40, 12, 13];

        for (var column = 0; column < headers.Length; column++)
            sheet.Cell(1, column + 1).Value = headers[column];

        var orderInfo = orders.ToDictionary(x => x.Id);
        var row = 2;
        foreach (var item in items)
        {
            if (!orderInfo.TryGetValue(item.OrderId, out var order)) continue;
            sheet.Cell(row, 1).Value = order.OrderNo;
            sheet.Cell(row, 2).Value = order.Email;
            WriteBeijingTime(sheet.Cell(row, 3), order.CreatedAtUtc);
            sheet.Cell(row, 4).Value = item.OfferId;
            sheet.Cell(row, 5).Value = item.Name;
            sheet.Cell(row, 6).Value = KindLabel(item.Kind);
            WriteMoney(sheet.Cell(row, 7), item.Price);
            row++;
        }

        ExcelTableStyle.Apply(sheet, headers.Length, widths, row - 1);
        sheet.Column(6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    }

    private static void WriteMoney(IXLCell cell, decimal amount)
    {
        cell.Value = amount;
        cell.Style.NumberFormat.Format = "#,##0.00";
    }

    private static void WriteBeijingTime(IXLCell cell, DateTimeOffset utc)
    {
        // 写成无时区的北京时间，Excel 才能按日期排序与筛选；格式同时保留到秒。
        cell.Value = utc.UtcDateTime.Add(BeijingTime.Offset);
        cell.Style.NumberFormat.Format = BeijingTimeFormat;
    }

    private static string StatusLabel(OrderStatus status) => status switch
    {
        OrderStatus.Confirmed => "已确认",
        OrderStatus.Submitted => "待确认",
        OrderStatus.Cancelled => "已取消",
        OrderStatus.Refunded => "已退款",
        _ => status.ToString()
    };

    private static string KindLabel(OfferKind kind) => kind switch
    {
        OfferKind.Item => "单项数据",
        OfferKind.Package => "数据套餐",
        _ => kind.ToString()
    };

    private sealed class OrderWithCustomer
    {
        public required Order Order { get; init; }
        public required string Email { get; init; }
    }

    // 导出行的实体类型：把查询结果投影成具名类型，便于在两个工作表构建方法之间传递。
    private sealed class OrderExportRow
    {
        public int Id { get; init; }
        public required string OrderNo { get; init; }
        public required string Email { get; init; }
        public OrderStatus Status { get; init; }
        public decimal ListAmount { get; init; }
        public decimal CreditAmount { get; init; }
        public decimal TotalAmount { get; init; }
        public DateTimeOffset CreatedAtUtc { get; init; }
    }

    private sealed class OrderItemExportRow
    {
        public int OrderId { get; init; }
        public required string OfferId { get; init; }
        public required string Name { get; init; }
        public OfferKind Kind { get; init; }
        public decimal Price { get; init; }
    }
}

/// <summary>Order shown to an authorized operator, including the placing user and line items.</summary>
public sealed record ManagedOrderResponse(
    int Id,
    string OrderNo,
    string UserEmail,
    OrderStatus Status,
    decimal ListAmount,
    decimal CreditAmount,
    decimal TotalAmount,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<OrderLine> Items);

public sealed record ManagedOrderPageResponse(
    IReadOnlyList<ManagedOrderResponse> Items,
    int Total,
    int Page,
    int PageSize,
    ManagedOrderStats Stats);

public sealed record ManagedOrderStats(int Count, int Customers, decimal Revenue, decimal Credit);
