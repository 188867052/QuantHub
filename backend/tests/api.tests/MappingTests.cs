using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using QuantFold.Api.Controllers;
using QuantFold.Api.Mapping;
using QuantFold.Api.Models;
using QuantFold.Api.Services.Sync;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>AutoMapper 配置与实体→DTO 的契约：状态/明细不能丢，敏感变量必须脱敏。</summary>
public class MappingTests
{
    private static IMapper CreateMapper()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddProfile<ApiMappingProfile>());
        var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<IMapper>();
    }

    [Fact]
    public void Profile_HasNoUnmappedRequiredMembers()
        => CreateMapper().ConfigurationProvider.AssertConfigurationIsValid();

    [Fact]
    public void Order_MapsNestedItemsAndStatus()
    {
        var order = new Order
        {
            Id = 7,
            OrderNo = "QD-7",
            Status = OrderStatus.Submitted,
            ListAmount = 100m,
            CreditAmount = 20m,
            TotalAmount = 80m,
            CreatedAtUtc = new DateTimeOffset(2026, 12, 20, 1, 2, 3, TimeSpan.Zero),
            Items =
            [
                new OrderItem { OfferId = "pkg-a", Name = "数据包 A", Kind = OfferKind.Package, Price = 80m }
            ]
        };

        var dto = CreateMapper().Map<OrderResponse>(order);

        Assert.Equal(7, dto.Id);
        Assert.Equal("QD-7", dto.OrderNo);
        Assert.Equal(OrderStatus.Submitted, dto.Status);
        Assert.Equal(80m, dto.TotalAmount);
        var line = Assert.Single(dto.Items);
        Assert.Equal("pkg-a", line.OfferId);
        Assert.Equal(OfferKind.Package, line.Kind);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("abcd", "****")]
    public void SystemVariableMask_KeepsContractForShortValues(string? value, string expected)
        => Assert.Equal(expected, SystemVariableService.Mask(value));

    [Fact]
    public void SystemVariableMask_KeepsOnlyFirstAndLastFourCharacters()
        => Assert.Equal("1234" + new string('*', 10) + "5678",
            SystemVariableService.Mask("123456789012345678"));
}
