using System.Text.Json;
using System.Text.Json.Serialization;
using QuantFold.Api.Models;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>枚举成员必须与数据库既有的 TEXT 值、前端 JSON 值逐字一致。</summary>
public class DomainContractTests
{
    [Theory]
    [InlineData("Confirmed")]
    [InlineData("Submitted")]
    [InlineData("Cancelled")]
    [InlineData("Refunded")]
    public void OrderStatus_ParsesPersistedValues(string value)
        => Assert.True(Enum.TryParse<OrderStatus>(value, out _));

    [Theory]
    [InlineData("CustomData", TicketType.CustomData)]
    [InlineData("Support", TicketType.Support)]
    [InlineData("valid", LinkCheckStatus.valid)]
    [InlineData("api", OfferChannel.api)]
    [InlineData("INFO", SyncLogLevel.INFO)]
    public void EnumNames_MatchPersistedText(string value, Enum expected)
        => Assert.Equal(value, expected.ToString());

    [Fact]
    public void InvalidStatus_IsRejected()
        => Assert.False(Enum.TryParse<OrderStatus>("PAID", out _));

    [Fact]
    public void JsonStringEnumConverter_SerializesOriginalText()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new JsonStringEnumConverter());

        Assert.Equal("\"Submitted\"", JsonSerializer.Serialize(OrderStatus.Submitted, options));
        Assert.Equal("\"valid\"", JsonSerializer.Serialize(LinkCheckStatus.valid, options));
        Assert.Equal(LinkCheckStatus.invalid,
            JsonSerializer.Deserialize<LinkCheckStatus>("\"invalid\"", options));
    }
}
