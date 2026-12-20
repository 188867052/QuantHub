using System.Globalization;
using System.Text;
using System.Text.Json;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/datasets")]
public sealed class DataSetsController(AppDbContext db, AutoMapper.IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? q,
        [FromQuery] string? market,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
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

        // A股日线行情读取真实同步库 DailyQuotes；其余数据集仍是演示样本。
        if (string.Equals(slug, "cn-daily", StringComparison.OrdinalIgnoreCase))
            return await DailyRecordsAsync(symbol, from, to, format, limit, cancellationToken);

        var query = db.MarketRecords.AsNoTracking().Where(x => x.DataSetSlug == slug);
        if (!string.IsNullOrWhiteSpace(symbol))
            query = query.Where(x => x.Symbol == symbol);
        if (from.HasValue)
            query = query.Where(x => x.TradeDate >= from.Value);
        if (to.HasValue)
            query = query.Where(x => x.TradeDate <= to.Value);

        var rows = await query.OrderBy(x => x.TradeDate)
            .Take(Math.Clamp(limit, 1, 5000))
            .ProjectTo<MarketRecordDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        if (!format.Equals("csv", StringComparison.OrdinalIgnoreCase))
            return Ok(rows);

        return CsvResult(slug, rows);
    }

    /// <summary>
    /// 从真实同步库 DailyQuotes 读取 A股日线行情。默认返回库中实际存在的最新交易日
    /// （而不是系统当天）：当天的行情往往尚未同步，非交易日也没有数据，取库中最新
    /// 交易日可保证样例始终展示最近一个已完成同步的交易日。显式指定 from/to 时按区间查询。
    /// DailyQuotes.TradeDate 为 yyyyMMdd 字符串，字典序与时间序一致。
    /// </summary>
    private async Task<IActionResult> DailyRecordsAsync(
        string? symbol,
        DateOnly? from,
        DateOnly? to,
        string format,
        int limit,
        CancellationToken cancellationToken)
    {
        var effectiveLimit = Math.Clamp(limit, 1, 5000);

        DateOnly? targetDay = null;
        if (!from.HasValue && !to.HasValue)
        {
            var latest = await db.DailyQuotes.AsNoTracking()
                .Select(x => x.TradeDate)
                .OrderByDescending(x => x)
                .FirstOrDefaultAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(latest)
                || !DateOnly.TryParseExact(latest, "yyyyMMdd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var parsed))
                targetDay = null;
            else
                targetDay = parsed;
        }

        var query = db.DailyQuotes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(symbol))
            query = query.Where(x => x.TsCode == symbol);
        if (targetDay.HasValue)
        {
            var day = targetDay.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            query = query.Where(x => x.TradeDate == day);
        }
        else
        {
            if (from.HasValue)
            {
                var lower = from.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                query = query.Where(x => string.Compare(x.TradeDate, lower) >= 0);
            }
            if (to.HasValue)
            {
                var upper = to.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                query = query.Where(x => string.Compare(x.TradeDate, upper) <= 0);
            }
        }

        var raw = await query.OrderBy(x => x.TsCode)
            .Take(effectiveLimit)
            .Select(x => new { x.TradeDate, x.TsCode, x.Open, x.High, x.Low, x.Close, x.Vol, x.Amount })
            .ToListAsync(cancellationToken);

        // TradeDate 解析放到内存中进行，EF 无法把 ParseExact 翻译成 SQL。
        var rows = raw.Select(x => new MarketRecordDto(
                DateOnly.ParseExact(x.TradeDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                x.TsCode,
                (decimal)(x.Open ?? 0),
                (decimal)(x.High ?? 0),
                (decimal)(x.Low ?? 0),
                (decimal)(x.Close ?? 0),
                (long)(x.Vol ?? 0),
                (decimal)(x.Amount ?? 0)))
            .ToList();

        if (!format.Equals("csv", StringComparison.OrdinalIgnoreCase))
            return Ok(rows);

        return CsvResult("cn-daily", rows);
    }

    private IActionResult CsvResult(string slug, IReadOnlyList<MarketRecordDto> rows)
    {
        // 直接写入响应流：不再先拼 StringBuilder，再 ToString/GetBytes/Concat 出多份副本。
        var stream = new MemoryStream();
        try
        {
            using (var writer = new StreamWriter(stream, new UTF8Encoding(true), 4096, leaveOpen: true))
            {
                writer.Write("tradeDate,symbol,open,high,low,close,volume,amount\r\n");
                foreach (var row in rows)
                {
                    writer.Write(row.TradeDate.ToString("yyyy-MM-dd")); writer.Write(',');
                    writer.Write(row.Symbol); writer.Write(',');
                    writer.Write(row.Open.ToString(CultureInfo.InvariantCulture)); writer.Write(',');
                    writer.Write(row.High.ToString(CultureInfo.InvariantCulture)); writer.Write(',');
                    writer.Write(row.Low.ToString(CultureInfo.InvariantCulture)); writer.Write(',');
                    writer.Write(row.Close.ToString(CultureInfo.InvariantCulture)); writer.Write(',');
                    writer.Write(row.Volume.ToString(CultureInfo.InvariantCulture)); writer.Write(',');
                    writer.Write(row.Amount.ToString(CultureInfo.InvariantCulture)); writer.Write("\r\n");
                }
            }
            stream.Position = 0;
        }
        catch
        {
            stream.Dispose();
            throw;
        }

        return File(stream, "text/csv; charset=utf-8", $"{slug}.csv");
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
