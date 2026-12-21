using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using QuantFold.Api.Controllers;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using QuantFold.Api.Services.Sync;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>购买功能总开关：默认开启，可由系统变量关闭，公开/管理接口读取一致。</summary>
public class PurchaseEnabledTests
{
    private static async Task<AppDbContext> CreateDbAsync()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"quant-purchase-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var connectionString = $"Data Source={Path.Combine(directory, "purchase.db")};Pooling=False";
        var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();
        var migrations = Path.Combine(AppContext.BaseDirectory, "Migrations");
        await MigrationRunner.ApplyAsync(connection, migrations);

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connectionString).Options;
        return new AppDbContext(options);
    }

    private static SystemVariableService CreateService(AppDbContext db)
        => new(db, Microsoft.Extensions.Options.Options.Create(new TushareOptions()));

    [Fact]
    public async Task Unconfigured_DefaultsToEnabled()
    {
        await using var db = await CreateDbAsync();
        var service = CreateService(db);
        Assert.True(await service.IsPurchaseEnabledAsync());
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    public async Task ReadsConfiguredValue(string value, bool expected)
    {
        await using var db = await CreateDbAsync();
        var service = CreateService(db);
        await service.SetAsync(SystemVariableKeys.PurchaseEnabled, value, "bool", "购买功能总开关");

        Assert.Equal(expected, await service.IsPurchaseEnabledAsync());
    }

    [Fact]
    public async Task PublicEndpoint_ReturnsDisabledState()
    {
        await using var db = await CreateDbAsync();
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
        await using var db = await CreateDbAsync();
        var service = CreateService(db);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddProfile<QuantFold.Api.Mapping.ApiMappingProfile>());
        var mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();
        var controller = new AdminSystemVariablesController(service, mapper);

        var result = await controller.Upsert(new UpsertSystemVariableRequest(
            SystemVariableKeys.PurchaseEnabled, "not-a-bool", "bool", null, false), CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
