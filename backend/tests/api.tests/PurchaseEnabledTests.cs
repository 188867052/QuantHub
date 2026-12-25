using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using QuantHub.Api.Controllers;
using QuantHub.Api.Data;
using QuantHub.Api.Models;
using QuantHub.Api.Services.Sync;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>购买功能总开关：默认开启，可由系统变量关闭，公开/管理接口读取一致。</summary>
public class PurchaseEnabledTests
{
    private static async Task<AppDbContext> CreateDbAsync(TestDatabase database)
    {
        await using var connection = database.OpenConnection();
        var migrations = Path.Combine(AppContext.BaseDirectory, "Migrations");
        await MigrationRunner.ApplyAsync(connection, migrations);
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(database.ConnectionString).Options;
        return new AppDbContext(options);
    }

    private static SystemVariableService CreateService(AppDbContext db)
        => new(db, Microsoft.Extensions.Options.Options.Create(new TushareOptions()));

    [Fact]
    public async Task Unconfigured_DefaultsToEnabled()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        var service = CreateService(db);
        Assert.True(await service.IsPurchaseEnabledAsync());
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    public async Task ReadsConfiguredValue(string value, bool expected)
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        var service = CreateService(db);
        await service.SetAsync(SystemVariableKeys.PurchaseEnabled, value, "bool", "购买功能总开关");

        Assert.Equal(expected, await service.IsPurchaseEnabledAsync());
    }

    [Fact]
    public async Task PublicEndpoint_ReturnsDisabledState()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        var service = CreateService(db);
        await service.SetAsync(SystemVariableKeys.PurchaseEnabled, "false", "bool");
        var controller = new SiteSettingsController(service);

        var result = await controller.GetPurchaseEnabled(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<SiteSettingsResponse>(ok.Value);
        Assert.False(response.Enabled);
    }

    [Fact]
    public async Task AdminUpsert_RejectsNonBooleanValue()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        var service = CreateService(db);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddProfile<QuantHub.Api.Mapping.ApiMappingProfile>());
        var mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();
        var controller = new AdminSystemVariablesController(service, mapper);

        var result = await controller.Upsert(new UpsertSystemVariableRequest(
            SystemVariableKeys.PurchaseEnabled, "not-a-bool", "bool", null, false), CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
