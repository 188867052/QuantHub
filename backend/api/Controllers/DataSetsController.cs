using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QdcData.Api.Data;

namespace QdcData.Api.Controllers;

[ApiController]
[Route("api/datasets")]
public sealed class DataSetsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? q,
        [FromQuery] string? market,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.DataSets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => x.Name.Contains(q) || x.Description.Contains(q) || x.Slug.Contains(q));
        if (!string.IsNullOrWhiteSpace(market))
            query = query.Where(x => x.Market == market);

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.Market).ThenBy(x => x.Name)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new DataSetDto(x.Slug, x.Name, x.Market, x.Frequency, x.Description,
                x.CoverageStart, x.UpdatedOn, x.RecordCount, x.FieldsJson))
            .ToListAsync(cancellationToken);
        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Get(string slug, CancellationToken cancellationToken)
    {
        var dataSet = await db.DataSets.AsNoTracking()
            .Where(x => x.Slug == slug)
            .Select(x => new DataSetDto(x.Slug, x.Name, x.Market, x.Frequency, x.Description,
                x.CoverageStart, x.UpdatedOn, x.RecordCount, x.FieldsJson))
            .SingleOrDefaultAsync(cancellationToken);
        return dataSet is null ? NotFound(new { message = "没有找到该数据集。" }) : Ok(dataSet);
    }

    [HttpGet("{slug}/records")]
    public async Task<IActionResult> Records(
        string slug,
        [FromQuery] string? symbol,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string format = "json",
        [FromQuery] int limit = 500,
        CancellationToken cancellationToken = default)
    {
        if (from.HasValue && to.HasValue && from > to)
            return BadRequest(new { message = "from 不能晚于 to。" });
        if (!await db.DataSets.AnyAsync(x => x.Slug == slug, cancellationToken))
            return NotFound(new { message = "没有找到该数据集。" });

        var query = db.MarketRecords.AsNoTracking().Where(x => x.DataSetSlug == slug);
        if (!string.IsNullOrWhiteSpace(symbol))
            query = query.Where(x => x.Symbol == symbol);
        if (from.HasValue)
            query = query.Where(x => x.TradeDate >= from.Value);
        if (to.HasValue)
            query = query.Where(x => x.TradeDate <= to.Value);

        var rows = await query.OrderBy(x => x.TradeDate)
            .Take(Math.Clamp(limit, 1, 5000))
            .Select(x => new MarketRecordDto(x.TradeDate, x.Symbol, x.Open, x.High, x.Low, x.Close, x.Volume, x.Amount))
            .ToListAsync(cancellationToken);
        if (!format.Equals("csv", StringComparison.OrdinalIgnoreCase))
            return Ok(rows);

        var csv = new StringBuilder("tradeDate,symbol,open,high,low,close,volume,amount\r\n");
        foreach (var row in rows)
            csv.Append(row.TradeDate.ToString("yyyy-MM-dd")).Append(',')
                .Append(row.Symbol).Append(',')
                .Append(row.Open.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(row.High.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(row.Low.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(row.Close.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(row.Volume.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(row.Amount.ToString(CultureInfo.InvariantCulture)).Append("\r\n");

        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray(), "text/csv; charset=utf-8", $"{slug}.csv");
    }
}

public sealed record DataSetDto(
    string Slug,
    string Name,
    string Market,
    string Frequency,
    string Description,
    DateOnly CoverageStart,
    DateOnly UpdatedOn,
    long RecordCount,
    string FieldsJson)
{
    public string[] Fields => JsonSerializer.Deserialize<string[]>(FieldsJson) ?? [];
}

public sealed record MarketRecordDto(
    DateOnly TradeDate,
    string Symbol,
    decimal Open,
    decimal High,
    decimal Low,
    decimal Close,
    long Volume,
    decimal Amount);
