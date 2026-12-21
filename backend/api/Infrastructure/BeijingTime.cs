using System.Globalization;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// 以北京时间（UTC+8）为口径的日期边界。
/// Tushare 额度、客户 API 配额、今日登录统计都按北京时间自然日重置，之前每个控制器各写了一遍换算。
/// </summary>
public static class BeijingTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(8);

    /// <summary>北京时间今天 00:00 的 unix 毫秒时间戳。</summary>
    public static long TodayStartMs => StartOfDayMs(Today);

    /// <summary>今日区间 [今天 00:00, 明天 00:00) 的 unix 毫秒。</summary>
    public static (long StartMs, long EndMs) TodayRange => (StartOfDayMs(Today), StartOfDayMs(Today.AddDays(1)));

    /// <summary>yyyyMMdd 格式的北京日期，用于 Tushare 的 start_date / end_date 参数。</summary>
    public static string TodayStamp => DateTime.UtcNow.Add(Offset).ToString("yyyyMMdd", CultureInfo.InvariantCulture);

    /// <summary>yyyyMMdd-HHmm 格式的北京时间戳，用于导出文件名。</summary>
    public static string FileNameStamp => DateTime.UtcNow.Add(Offset).ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture);

    /// <summary>把 UTC 时间换算成北京时间，仅用于展示。</summary>
    public static DateTime FromUtc(DateTime utc) => utc.Add(Offset);

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.Add(Offset));

    private static long StartOfDayMs(DateOnly date)
        => new DateTimeOffset(date.Year, date.Month, date.Day, 0, 0, 0, Offset).ToUnixTimeMilliseconds();
}
