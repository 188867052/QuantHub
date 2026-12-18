using Microsoft.AspNetCore.Mvc;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using QuantFold.Api.Security;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/admin/system-variables")]
[RequirePermission("system.variables.manage")]
public sealed class AdminSystemVariablesController : ControllerBase
{
    private readonly SystemVariableService _variables;

    public AdminSystemVariablesController(SystemVariableService variables) => _variables = variables;

    [HttpGet]
    public async Task<ActionResult<SystemVariablePageDto>> List(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var result = await _variables.ListPageAsync(search, page, pageSize, ct);
        return Ok(new SystemVariablePageDto(
            result.Items.Select(ToDto).ToList(),
            result.Total,
            result.Page,
            result.PageSize));
    }

    [HttpGet("demo-login")]
    public async Task<ActionResult<bool>> GetDemoLoginStatus(CancellationToken ct)
        => Ok(await _variables.IsDemoAccountOneClickLoginEnabledAsync(ct));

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
        if (IsTokenVariable(name))
            return BadRequest(new { message = "Token 配置请前往独立的 Token 管理模块维护。" });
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
        if (IsTokenVariable(name.Trim()))
            return BadRequest(new { message = "Token 配置请前往独立的 Token 管理模块维护。" });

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

    private static bool IsTokenVariable(string name)
        => name is SystemVariableKeys.TushareToken or SystemVariableKeys.TushareTokenExpiresAtUtc;
}

public sealed record SystemVariablePageDto(
    IReadOnlyList<SystemVariableDto> Items,
    int Total,
    int Page,
    int PageSize);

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

