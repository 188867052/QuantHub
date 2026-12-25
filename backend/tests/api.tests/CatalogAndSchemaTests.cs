using QuantHub.Api.Services.Sync;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>接口目录与独立表 schema 的一致性：每个接口一张表、字段别名复用固定列。</summary>
public class CatalogAndSchemaTests
{
    [Fact]
    public void TushareCatalog_Has221UniqueApiKeys()
    {
        var specs = TushareApiCatalog.All;
        Assert.Equal(221, specs.Count);
        Assert.Equal(specs.Count, specs.Select(s => s.Key).Distinct(StringComparer.Ordinal).Count());
        Assert.All(specs, spec =>
        {
            Assert.False(string.IsNullOrWhiteSpace(spec.Key));
            Assert.Equal(spec.Key, TushareApiTableSchema.TableName(spec));
        });
    }

    [Fact]
    public void LixingerCatalog_Has53UniqueApiKeys()
    {
        var specs = LixingerCompanyApiCatalog.All;
        Assert.Equal(53, specs.Count);
        Assert.Equal(specs.Count, specs.Select(s => s.Key).Distinct(StringComparer.Ordinal).Count());
        Assert.All(specs, spec =>
        {
            Assert.False(string.IsNullOrWhiteSpace(spec.Key));
            Assert.Equal(spec.Key, LixingerCompanyTableSchema.TableName(spec));
        });
    }

    [Fact]
    public void EveryCatalogKey_IsResolvableByDynamicRoute()
    {
        // 221 个独立 Controller 已合并为 /api/data/{key}/records 动态路由。
        // 每个 catalog key 都必须能被 Get(key) 解析，否则动态入口会误报 404。
        var missing = TushareDatasetCatalog.All
            .Where(doc => TushareDatasetCatalog.Get(doc.DatasetKey) is null)
            .Select(doc => doc.DatasetKey)
            .ToArray();
        Assert.Empty(missing);
    }

    [Fact]
    public void BothSchemas_ShareTheSameFixedColumns()
        => Assert.Equal(TushareApiTableSchema.FixedColumns, LixingerCompanyTableSchema.FixedColumns);

    [Theory]
    [InlineData("ts_code", "StockCode")]
    [InlineData("TS_CODE", "StockCode")]
    [InlineData("trade_date", "DataDate")]
    [InlineData("date", "DataDate")]
    [InlineData("rowKey", "RowKey")]
    public void TushareSchema_MapsAliasesToFixedColumns(string field, string expected)
        => Assert.Equal(expected, TushareApiTableSchema.PhysicalColumn(field));

    [Theory]
    [InlineData("stockCode", "StockCode")]
    [InlineData("dataDate", "DataDate")]
    [InlineData("payloadJson", "PayloadJson")]
    public void LixingerSchema_MapsAliasesToFixedColumns(string field, string expected)
        => Assert.Equal(expected, LixingerCompanyTableSchema.PhysicalColumn(field));

    [Theory]
    [InlineData("int", "bigint")]
    [InlineData("float", "float")]
    [InlineData("str", "nvarchar(4000)")]
    [InlineData("date", "nvarchar(4000)")]
    public void SqlType_MapsApiTypeToSqlServerType(string apiType, string expected)
    {
        Assert.Equal(expected, TushareApiTableSchema.SqlType(apiType));
        Assert.Equal(expected, LixingerCompanyTableSchema.SqlType(apiType));
    }

    [Fact]
    public void TushareSchema_RealColumns_SkipsAliasesAndDeduplicates()
    {
        var spec = new TushareApiSpec(
            "unit_test", "unit_test", 0, "unit", "test", "", "",
            [],
            [
                new ApiField("ts_code", "str", "Y", ""),
                new ApiField("trade_date", "str", "Y", ""),
                new ApiField("pe", "float", "N", ""),
                new ApiField("PE", "float", "N", ""),
                new ApiField("payloadJson", "str", "N", "")
            ],
            "ts_code", null);

        var columns = TushareApiTableSchema.RealColumns(spec);
        Assert.Single(columns);
        Assert.Equal("pe", columns[0].Name);
    }

    [Fact]
    public void LixingerSchema_RealColumns_SkipsFixedColumnsAndDeduplicates()
    {
        var spec = new LixingerCompanyApiSpec(
            "unit_test", "cn/company/unit", "unit", "", 0, "", "",
            [],
            [
                new ApiField("stockCode", "str", "Y", ""),
                new ApiField("roe", "float", "N", ""),
                new ApiField("ROE", "float", "N", ""),
                new ApiField("syncedAtUtc", "str", "N", "")
            ]);

        var columns = LixingerCompanyTableSchema.RealColumns(spec);
        Assert.Single(columns);
        Assert.Equal("roe", columns[0].Name);
    }

    [Fact]
    public void Quote_EscapesClosingBracket()
    {
        Assert.Equal("[weird]]name]", TushareApiTableSchema.Quote("weird]name"));
        Assert.Equal("[weird]]name]", LixingerCompanyTableSchema.Quote("weird]name"));
    }
}
