using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using QuantHub.Api.Security;

namespace QuantHub.Api.Controllers;

[ApiController]
[Route("api/admin/api-tests")]
[RequirePermission("system.monitor")]
public sealed class AdminApiTestsController(IApiDescriptionGroupCollectionProvider apiDescriptions) : ControllerBase
{
    [HttpGet("endpoints")]
    public ActionResult<IReadOnlyList<ApiTestEndpointDto>> ListEndpoints()
    {
        var endpoints = apiDescriptions.ApiDescriptionGroups.Items
            .SelectMany(group => group.Items)
            .Where(description => !string.IsNullOrWhiteSpace(description.HttpMethod)
                && !string.IsNullOrWhiteSpace(description.RelativePath))
            .Select(description =>
            {
                var route = "/" + description.RelativePath!.Split('?')[0].TrimStart('/');
                var method = description.HttpMethod!.ToUpperInvariant();
                var hasPathParameters = route.Contains('{');
                var hasRequiredQuery = description.ParameterDescriptions.Any(parameter =>
                    parameter.Source == BindingSource.Query && parameter.IsRequired);
                var canProbe = method == "GET" && !hasPathParameters && !hasRequiredQuery;
                var skipReason = method != "GET"
                    ? "写操作不自动执行"
                    : hasPathParameters
                        ? "需要路径参数"
                        : hasRequiredQuery
                            ? "需要必填查询参数"
                            : null;
                var requestPath = route.StartsWith("/api/", StringComparison.OrdinalIgnoreCase)
                    ? route[4..]
                    : route;
                return new ApiTestEndpointDto(method, route, requestPath, canProbe, skipReason);
            })
            .Where(endpoint => !endpoint.Route.StartsWith("/api/admin/api-tests/", StringComparison.OrdinalIgnoreCase))
            .GroupBy(endpoint => new { endpoint.Method, endpoint.Route })
            .Select(group => group.First())
            .OrderBy(endpoint => endpoint.Route, StringComparer.OrdinalIgnoreCase)
            .ThenBy(endpoint => endpoint.Method, StringComparer.Ordinal)
            .ToList();

        if (!endpoints.Any(endpoint => endpoint.Route.Equals("/api/health", StringComparison.OrdinalIgnoreCase)))
            endpoints.Add(new ApiTestEndpointDto("GET", "/api/health", "/health", true, null));

        return Ok(endpoints);
    }
}

public sealed record ApiTestEndpointDto(
    string Method,
    string Route,
    string RequestPath,
    bool CanProbe,
    string? SkipReason);
