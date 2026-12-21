namespace QuantFold.Api.Models;

/// <summary>
/// 客户试用/正式 API token 的申请单。审批通过时签发一个 ClientToken。
/// Status: Pending / Approved / Rejected。
/// </summary>
public sealed class TrialRequest
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public string? Company { get; set; }
    public string? Purpose { get; set; }
    public required string Status { get; set; } = "Pending";
    public DateTimeOffset? ReviewedAtUtc { get; set; }
    public string? ReviewNote { get; set; }
    public int? TokenId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

/// <summary>
/// 签发给客户的 API token。只存哈希，明文仅在审批通过时展示一次。
/// 调用次数与最近调用时间由数据 API 请求累积，用于后台统计。
/// </summary>
public sealed class ClientToken
{
    public int Id { get; set; }
    public required string Email { get; set; }

    /// <summary>token 的 SHA-256 哈希（十六进制），用于鉴权比对。</summary>
    public required string TokenHash { get; set; }

    /// <summary>明文前缀（如 qf_xxxxxxxx），仅用于后台展示识别，不泄露完整 token。</summary>
    public required string TokenPrefix { get; set; }

    /// <summary>完整明文 token 的可逆密文（AES-GCM），用于「我的账户」页展示。历史数据可能为空。</summary>
    public string? TokenCipher { get; set; }

    public int? TrialRequestId { get; set; }
    public DateTimeOffset IssuedAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public bool IsEnabled { get; set; } = true;
    public long CallCount { get; set; }
    public DateTimeOffset? LastCalledAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }
}
