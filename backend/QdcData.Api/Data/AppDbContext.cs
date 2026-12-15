using Microsoft.EntityFrameworkCore;
using QdcData.Api.Models;

namespace QdcData.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SiteUser> Users => Set<SiteUser>();
    public DbSet<DataSet> DataSets => Set<DataSet>();
    public DbSet<MarketRecord> MarketRecords => Set<MarketRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SiteUser>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
        });

        modelBuilder.Entity<DataSet>(entity =>
        {
            entity.HasKey(x => x.Slug);
            entity.Property(x => x.Slug).HasMaxLength(80);
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Market).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Frequency).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500).IsRequired();
            entity.Property(x => x.FieldsJson).HasColumnType("nvarchar(max)");
        });

        modelBuilder.Entity<MarketRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Symbol).HasMaxLength(32).IsRequired();
            entity.Property(x => x.Open).HasPrecision(18, 4);
            entity.Property(x => x.High).HasPrecision(18, 4);
            entity.Property(x => x.Low).HasPrecision(18, 4);
            entity.Property(x => x.Close).HasPrecision(18, 4);
            entity.Property(x => x.Amount).HasPrecision(20, 2);
            entity.HasIndex(x => new { x.DataSetSlug, x.Symbol, x.TradeDate });
            entity.HasOne<DataSet>().WithMany().HasForeignKey(x => x.DataSetSlug);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DataSet>().HasData(
            new DataSet
            {
                Slug = "cn-daily",
                Name = "A股日线行情",
                Market = "A 股",
                Frequency = "日线",
                Description = "用于策略研究的日频 OHLCV 行情示例数据。",
                FieldsJson = "[\"tradeDate\",\"symbol\",\"open\",\"high\",\"low\",\"close\",\"volume\",\"amount\"]",
                CoverageStart = new DateOnly(2010, 1, 1),
                UpdatedOn = new DateOnly(2025, 12, 12),
                RecordCount = 8_420_000
            },
            new DataSet
            {
                Slug = "cn-minute",
                Name = "A股分钟行情",
                Market = "A 股",
                Frequency = "1 分钟",
                Description = "标准化分钟 OHLCV 字段，适合分钟级研究和回测。",
                FieldsJson = "[\"tradeDate\",\"symbol\",\"open\",\"high\",\"low\",\"close\",\"volume\",\"amount\"]",
                CoverageStart = new DateOnly(2018, 1, 1),
                UpdatedOn = new DateOnly(2025, 12, 12),
                RecordCount = 125_600_000
            },
            new DataSet
            {
                Slug = "cn-index",
                Name = "指数历史行情",
                Market = "指数",
                Frequency = "日线",
                Description = "宽基指数历史 OHLCV 与成交额指标样例。",
                FieldsJson = "[\"tradeDate\",\"symbol\",\"open\",\"high\",\"low\",\"close\",\"volume\",\"amount\"]",
                CoverageStart = new DateOnly(2005, 1, 1),
                UpdatedOn = new DateOnly(2025, 12, 12),
                RecordCount = 680_000
            },
            new DataSet
            {
                Slug = "cn-tick-sample",
                Name = "A股逐笔成交样例",
                Market = "A 股",
                Frequency = "Tick",
                Description = "演示逐笔成交字段结构的样本，不含真实市场行情。",
                FieldsJson = "[\"tradeDate\",\"symbol\",\"time\",\"price\",\"volume\",\"side\"]",
                CoverageStart = new DateOnly(2024, 1, 1),
                UpdatedOn = new DateOnly(2025, 12, 12),
                RecordCount = 3_900_000_000
            });

        modelBuilder.Entity<MarketRecord>().HasData(
            new MarketRecord { Id = 1, DataSetSlug = "cn-daily", Symbol = "600519.SH", TradeDate = new DateOnly(2025, 12, 8), Open = 1410.00m, High = 1438.60m, Low = 1404.20m, Close = 1426.50m, Volume = 2281400, Amount = 3259200000m },
            new MarketRecord { Id = 2, DataSetSlug = "cn-daily", Symbol = "600519.SH", TradeDate = new DateOnly(2025, 12, 9), Open = 1425.00m, High = 1441.00m, Low = 1418.00m, Close = 1432.00m, Volume = 1930200, Amount = 2763110000m },
            new MarketRecord { Id = 3, DataSetSlug = "cn-daily", Symbol = "600519.SH", TradeDate = new DateOnly(2025, 12, 10), Open = 1435.00m, High = 1448.80m, Low = 1426.10m, Close = 1440.20m, Volume = 1854000, Amount = 2667100000m },
            new MarketRecord { Id = 4, DataSetSlug = "cn-daily", Symbol = "600519.SH", TradeDate = new DateOnly(2025, 12, 11), Open = 1439.00m, High = 1452.00m, Low = 1430.00m, Close = 1445.80m, Volume = 1710600, Amount = 2471030000m },
            new MarketRecord { Id = 5, DataSetSlug = "cn-daily", Symbol = "600519.SH", TradeDate = new DateOnly(2025, 12, 12), Open = 1447.00m, High = 1458.20m, Low = 1438.60m, Close = 1452.00m, Volume = 1648000, Amount = 2394600000m },
            new MarketRecord { Id = 6, DataSetSlug = "cn-index", Symbol = "000300.SH", TradeDate = new DateOnly(2025, 12, 12), Open = 4622.50m, High = 4655.21m, Low = 4608.80m, Close = 4642.10m, Volume = 183470000, Amount = 395230000000m });
    }
}
