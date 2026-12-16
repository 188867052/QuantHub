using Microsoft.EntityFrameworkCore;
using QdcData.Api.Models;

namespace QdcData.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SiteUser> Users => Set<SiteUser>();
    public DbSet<DataSet> DataSets => Set<DataSet>();
    public DbSet<MarketRecord> MarketRecords => Set<MarketRecord>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AccessRole> Roles => Set<AccessRole>();
    public DbSet<AccessPermission> Permissions => Set<AccessPermission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<SystemVariable> SystemVariables => Set<SystemVariable>();
    public DbSet<ApiLog> ApiLogs => Set<ApiLog>();
    public DbSet<SyncJob> SyncJobs => Set<SyncJob>();
    public DbSet<SyncRun> SyncRuns => Set<SyncRun>();
    public DbSet<SyncRunLog> SyncRunLogs => Set<SyncRunLog>();
    public DbSet<StockBasic> StockBasics => Set<StockBasic>();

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

        modelBuilder.Entity<SupportTicket>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).HasMaxLength(32).IsRequired();
            entity.Property(x => x.Subject).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Message).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.Market).HasMaxLength(80);
            entity.Property(x => x.Symbols).HasMaxLength(1000);
            entity.Property(x => x.Frequency).HasMaxLength(80);
            entity.Property(x => x.RequestedFields).HasMaxLength(1000);
            entity.Property(x => x.Status).HasMaxLength(24).IsRequired();
            entity.HasIndex(x => new { x.UserId, x.Id });
            entity.HasOne<SiteUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNo).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(24).IsRequired();
            entity.Property(x => x.ListAmount).HasPrecision(18, 2);
            entity.Property(x => x.CreditAmount).HasPrecision(18, 2);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.HasIndex(x => new { x.UserId, x.Id });
            entity.HasIndex(x => x.OrderNo).IsUnique();
            entity.HasMany(x => x.Items).WithOne().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<SiteUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OfferId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Kind).HasMaxLength(24).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.HasIndex(x => new { x.OrderId, x.OfferId });
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Kind).HasMaxLength(24).IsRequired();
            entity.Property(x => x.Title).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Message).HasMaxLength(500).IsRequired();
            entity.Property(x => x.LinkUrl).HasMaxLength(200);
            entity.HasIndex(x => new { x.UserId, x.Id });
            entity.HasIndex(x => new { x.UserId, x.IsRead });
            entity.HasOne<SiteUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AccessRole>(entity =>
        {
            entity.HasKey(x => x.RoleKey);
            entity.Property(x => x.RoleKey).HasMaxLength(64);
            entity.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<AccessPermission>(entity =>
        {
            entity.HasKey(x => x.PermissionKey);
            entity.Property(x => x.PermissionKey).HasMaxLength(100);
            entity.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(x => new { x.RoleKey, x.PermissionKey });
            entity.HasOne<AccessRole>().WithMany().HasForeignKey(x => x.RoleKey).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<AccessPermission>().WithMany().HasForeignKey(x => x.PermissionKey).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(x => new { x.UserId, x.RoleKey });
            entity.HasIndex(x => x.RoleKey);
            entity.HasOne<SiteUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<AccessRole>().WithMany().HasForeignKey(x => x.RoleKey).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(x => x.SettingKey);
            entity.Property(x => x.SettingKey).HasMaxLength(100);
            entity.Property(x => x.SettingValue).HasMaxLength(500).IsRequired();
            entity.Property(x => x.ModifiedAtUtc).IsRequired();
        });

        modelBuilder.Entity<SystemVariable>(entity =>
        {
            entity.HasKey(x => x.VariableName);
            entity.Property(x => x.VariableName).HasMaxLength(120);
            entity.Property(x => x.VariableValue).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.ValueType).HasMaxLength(20);
            entity.Property(x => x.Description).HasMaxLength(300);
            entity.Property(x => x.UpdatedAtUtc).IsRequired();
        });

        modelBuilder.Entity<ApiLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Method).HasMaxLength(12).IsRequired();
            entity.Property(x => x.Path).HasMaxLength(500).IsRequired();
            entity.Property(x => x.QueryString).HasMaxLength(1000);
            entity.Property(x => x.RouteTemplate).HasMaxLength(500);
            entity.Property(x => x.UserEmail).HasMaxLength(320);
            entity.Property(x => x.ClientIp).HasMaxLength(64);
            entity.Property(x => x.UserAgent).HasMaxLength(500);
            entity.Property(x => x.RequestBody).HasMaxLength(4000);
            entity.Property(x => x.ErrorMessage).HasMaxLength(2000);
            entity.HasIndex(x => x.RequestedAtUnixMs);
            entity.HasIndex(x => x.StatusCode);
            entity.HasIndex(x => x.Path);
        });

        modelBuilder.Entity<StockBasic>(entity =>
        {
            entity.HasKey(x => x.TsCode);
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.Symbol).HasMaxLength(32);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.Area).HasMaxLength(64);
            entity.Property(x => x.Industry).HasMaxLength(64);
            entity.Property(x => x.Fullname).HasMaxLength(128);
            entity.Property(x => x.Enname).HasMaxLength(128);
            entity.Property(x => x.Cnspell).HasMaxLength(64);
            entity.Property(x => x.Market).HasMaxLength(16);
            entity.Property(x => x.Exchange).HasMaxLength(16);
            entity.Property(x => x.CurrType).HasMaxLength(8);
            entity.Property(x => x.ListStatus).HasMaxLength(4);
            entity.Property(x => x.ListDate).HasMaxLength(8);
            entity.Property(x => x.DelistDate).HasMaxLength(8);
            entity.Property(x => x.IsHs).HasMaxLength(4);
            entity.Property(x => x.ActName).HasMaxLength(128);
            entity.Property(x => x.ActEntType).HasMaxLength(64);
            entity.HasIndex(x => x.Name);
            entity.HasIndex(x => x.ListStatus);
        });

        modelBuilder.Entity<SyncJob>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.JobKey).HasMaxLength(120).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.ApiName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.DailyRunAt).HasMaxLength(8).IsRequired();
            entity.Property(x => x.LastStatus).HasMaxLength(16);
            entity.Property(x => x.LastErrorMessage).HasMaxLength(2000);
            entity.HasIndex(x => x.JobKey).IsUnique();
            entity.HasMany(x => x.Runs).WithOne(x => x.Job!).HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SyncRun>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ErrorMessage).HasMaxLength(2000);
            entity.HasIndex(x => new { x.JobId, x.Id });
            entity.HasIndex(x => x.StartedAtUtc);
        });

        modelBuilder.Entity<SyncRunLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Level).HasMaxLength(8).IsRequired();
            entity.Property(x => x.Message).HasMaxLength(4000).IsRequired();
            entity.HasIndex(x => new { x.RunId, x.Id });
        });
    }
}
