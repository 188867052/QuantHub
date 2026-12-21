namespace QuantFold.Api.Models;

/// <summary>
/// 系统变量：可在管理后台维护的运行时配置项（键值 + 类型 + 说明）。
/// 敏感项（如接口 token）标记 <see cref="IsSecret"/>，接口返回时脱敏。
/// </summary>
public sealed class SystemVariable
{
    public required string VariableName { get; set; }
    public required string VariableValue { get; set; }
    public string? ValueType { get; set; }
    public string? Description { get; set; }
    public bool IsSecret { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

/// <summary>系统变量键名常量，避免散落的魔法字符串。</summary>
public static class SystemVariableKeys
{
    public const string TushareBaseUrl = "Tushare.BaseUrl";
    public const string TushareToken = "Tushare.Token";
    public const string TushareTokenExpiresAtUtc = "Tushare.TokenExpiresAtUtc";
    public const string TushareTimeoutSeconds = "Tushare.TimeoutSeconds";
    public const string TusharePageLimit = "Tushare.PageLimit";
    public const string TushareDailyCallLimit = "Tushare.DailyCallLimit";
    public const string TushareMinuteCallLimit = "Tushare.MinuteCallLimit";
    public const string TushareRequestsPerSecond = "Tushare.RequestsPerSecond";

    // 理杏仁开放平台凭据（cn/company 等接口）
    public const string LixingerBaseUrl = "Lixinger.BaseUrl";
    public const string LixingerToken = "Lixinger.Token";
    public const string LixingerAccount = "Lixinger.Account";
    public const string LixingerPassword = "Lixinger.Password";
    public const string LixingerTimeoutSeconds = "Lixinger.TimeoutSeconds";
    public const string LixingerRequestsPerSecond = "Lixinger.RequestsPerSecond";

    public const string DemoAccountOneClickLoginEnabled = "DemoAccount.OneClickLoginEnabled";

    /// <summary>购买功能总开关：关闭后隐藏购买页、我的订单与后台订单/商品管理。</summary>
    public const string PurchaseEnabled = "Purchase.Enabled";
}
