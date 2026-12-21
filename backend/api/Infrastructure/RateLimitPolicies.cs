namespace QuantFold.Api.Infrastructure;

/// <summary>ASP.NET Core RateLimiter 策略名与配额上限（按 TCP 对端 IP 分区）。</summary>
public static class RateLimitPolicies
{
    /// <summary>登录：单 IP 每分钟请求数上限。</summary>
    public const string Login = "auth-login";
    public const int LoginPermitPerMinute = 10;

    /// <summary>注册：单 IP 每 10 分钟请求数上限。</summary>
    public const string Register = "auth-register";
    public const int RegisterPermitPerTenMinutes = 5;

    /// <summary>数据接口：单 IP 每分钟请求数上限（匿名可读，防止整库抓取）。</summary>
    public const string DataApi = "data-api";
    public const int DataApiPermitPerMinute = 60;

    /// <summary>申请试用：单 IP 每 10 分钟请求数上限（防止刷申请）。</summary>
    public const string TrialRequest = "trial-request";
    public const int TrialRequestPermitPerTenMinutes = 3;
}
