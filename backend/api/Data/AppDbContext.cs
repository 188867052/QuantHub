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
    }
}
