using Microsoft.AspNetCore.Mvc;
using QdcData.Api.Models;
using QdcData.Api.Security;
using QdcData.Api.Services.Sync;

namespace QdcData.Api.Controllers;

[ApiController]
[Route("api/admin/system-variables")]
[RequirePermission("system.variables.manage")]
public sealed class AdminSystemVariablesController : ControllerBase
{
    private readonly SystemVariableService _variables;

    public AdminSystemVariablesController(SystemVariableService variables) => _variables = variables;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SystemVariableDto>>> List(
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var rows = await _variables.ListAsync(search, ct);
        return Ok(rows.Select(ToDto).ToList());
    }

    /// <summary>当前生效的 Tushare 连接参数（token 脱敏），供页面展示配置状态。</summary>
    [HttpGet("tushare")]
    public async Task<ActionResult<TushareConfigStatusDto>> GetTushareStatus(CancellationToken ct)
    {
        var connection = await _variables.GetTushareConnectionAsync(ct);
        return Ok(new TushareConfigStatusDto(
            connection.BaseUrl,
            SystemVariableService.Mask(connection.Token),
            !string.IsNullOrWhiteSpace(connection.Token),
            connection.TimeoutSeconds,
            connection.PageLimit));
    }

    [HttpPost]
    public async Task<ActionResult<SystemVariableDto>> Upsert(
        [FromBody] UpsertSystemVariableRequest request,
        CancellationToken ct = default)
    {
        var name = (request.VariableName ?? string.Empty).Trim();
        if (name.Length == 0)
            return BadRequest(new { message = "变量名不能为空。" });
        if (name.Length > 120)
            return BadRequest(new { message = "变量名最长 120 个字符。" });
        if (name == SystemVariableKeys.DemoAccountOneClickLoginEnabled
            && !bool.TryParse(request.VariableValue, out _))
            return BadRequest(new { message = "演示账户一键登录开关的值必须为 true 或 false。" });

        var existing = await _variables.GetAsync(name, ct);

        // 敏感项：留空表示"不修改"，避免把脱敏值写回数据库。
        string? value = request.VariableValue;
        if (request.IsSecret && string.IsNullOrEmpty(value) && existing != null)
            value = null;
        if (existing == null && value == null)
            value = string.Empty;

        var valueType = name == SystemVariableKeys.DemoAccountOneClickLoginEnabled
            ? "bool"
            : request.ValueType;
        var saved = await _variables.SetAsync(name, value, valueType, request.Description, request.IsSecret, ct);
        return Ok(ToDto(saved));
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] string name, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { message = "变量名不能为空。" });

        return await _variables.DeleteAsync(name.Trim(), ct)
            ? NoContent()
            : NotFound(new { message = "变量不存在。" });
    }

    private static SystemVariableDto ToDto(SystemVariable variable) => new(
        variable.VariableName,
        variable.IsSecret ? SystemVariableService.Mask(variable.VariableValue) : variable.VariableValue,
        variable.ValueType,
        variable.Description,
        variable.IsSecret,
        variable.UpdatedAtUtc,
        !string.IsNullOrWhiteSpace(variable.VariableValue));
}

public sealed record SystemVariableDto(
    string VariableName,
    string VariableValue,
    string? ValueType,
    string? Description,
    bool IsSecret,
    DateTime UpdatedAtUtc,
    bool IsConfigured);

public sealed record UpsertSystemVariableRequest(
    string? VariableName,
    string? VariableValue,
    string? ValueType,
    string? Description,
    bool IsSecret);

public sealed record TushareConfigStatusDto(
    string BaseUrl,
    string MaskedToken,
    bool TokenConfigured,
    int TimeoutSeconds,
    int PageLimit);
