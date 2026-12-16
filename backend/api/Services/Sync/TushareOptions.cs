namespace QdcData.Api.Services.Sync;

/// <summary>
/// Tushare API connection settings. Bound from the "Tushare" configuration section;
/// override on the server with environment variables Tushare__BaseUrl / Tushare__Token
/// (kept in /etc/qdcdata/qdcdata.env, outside the repo).
/// </summary>
public sealed class TushareOptions
{
    public const string SectionName = "Tushare";

    public string BaseUrl { get; set; } = "http://api.tushare.pro";
    public string Token { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 60;
    public int PageLimit { get; set; } = 5000;
}
