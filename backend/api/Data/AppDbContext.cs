using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Models;

namespace QuantHub.Api.Data;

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
    public DbSet<StockPremarket> StockPremarkets => Set<StockPremarket>();
    public DbSet<TradeCal> TradeCals => Set<TradeCal>();
    public DbSet<StockSt> StockSts => Set<StockSt>();
    public DbSet<StRiskStock> StRiskStocks => Set<StRiskStock>();
    public DbSet<HsgtStock> HsgtStocks => Set<HsgtStock>();
    public DbSet<NameChange> NameChanges => Set<NameChange>();
    public DbSet<StockCompany> StockCompanies => Set<StockCompany>();
    public DbSet<StockManager> StockManagers => Set<StockManager>();
    public DbSet<StockReward> StockRewards => Set<StockReward>();
    public DbSet<BseMapping> BseMappings => Set<BseMapping>();
    public DbSet<NewShare> NewShares => Set<NewShare>();
    public DbSet<BakBasic> BakBasics => Set<BakBasic>();
    public DbSet<LixingerCompany> LixingerCompanies => Set<LixingerCompany>();
    public DbSet<LixingerUsIndex> LixingerUsIndexes => Set<LixingerUsIndex>();
    public DbSet<LixingerUsIndexTrackingFund> LixingerUsIndexTrackingFunds => Set<LixingerUsIndexTrackingFund>();
    public DbSet<LixingerCompanyApiRow> LixingerCompanyApiRows => Set<LixingerCompanyApiRow>();
    public DbSet<BaiduPanLink> BaiduPanLinks => Set<BaiduPanLink>();
    public DbSet<DailyQuote> DailyQuotes => Set<DailyQuote>();
    public DbSet<OfferConfig> OfferConfigs => Set<OfferConfig>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<OfferCategory> OfferCategories => Set<OfferCategory>();
    public DbSet<TushareApiCall> TushareApiCalls => Set<TushareApiCall>();
    public DbSet<DataApiCallLog> DataApiCallLogs => Set<DataApiCallLog>();
    public DbSet<DataApiQuota> DataApiQuotas => Set<DataApiQuota>();
    public DbSet<TrialRequest> TrialRequests => Set<TrialRequest>();
    public DbSet<ClientToken> ClientTokens => Set<ClientToken>();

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
            entity.Property(x => x.Type).HasMaxLength(32).IsRequired().HasConversion<string>();
            entity.Property(x => x.Subject).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Message).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.Market).HasMaxLength(80);
            entity.Property(x => x.Symbols).HasMaxLength(1000);
            entity.Property(x => x.Frequency).HasMaxLength(80);
            entity.Property(x => x.RequestedFields).HasMaxLength(1000);
            entity.Property(x => x.Status).HasMaxLength(24).IsRequired().HasConversion<string>();
            entity.HasIndex(x => new { x.UserId, x.Id });
            entity.HasOne<SiteUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Offer>(entity =>
        {
            entity.Property(x => x.Kind).HasConversion<string>();
            entity.Property(x => x.Channel).HasConversion<string>();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNo).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(24).IsRequired().HasConversion<string>();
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
            entity.Property(x => x.Kind).HasMaxLength(24).IsRequired().HasConversion<string>();
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.HasIndex(x => new { x.OrderId, x.OfferId });
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Kind).HasMaxLength(24).IsRequired().HasConversion<string>();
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

        modelBuilder.Entity<TradeCal>(entity =>
        {
            entity.HasKey(x => new { x.Exchange, x.CalDate });
            entity.Property(x => x.Exchange).HasMaxLength(16);
            entity.Property(x => x.CalDate).HasMaxLength(8);
            entity.Property(x => x.IsOpen).HasMaxLength(4);
            entity.Property(x => x.PretradeDate).HasMaxLength(8);
            entity.HasIndex(x => x.CalDate);
        });

        modelBuilder.Entity<NameChange>(entity =>
        {
            entity.HasKey(x => new { x.TsCode, x.StartDate, x.Name });
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.StartDate).HasMaxLength(8);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.EndDate).HasMaxLength(8);
            entity.Property(x => x.AnnDate).HasMaxLength(8);
            entity.Property(x => x.ChangeReason).HasMaxLength(200);
            entity.HasIndex(x => x.TsCode);
        });

        modelBuilder.Entity<StockCompany>(entity =>
        {
            entity.HasKey(x => x.TsCode);
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.ComName).HasMaxLength(200);
            entity.Property(x => x.ComId).HasMaxLength(64);
            entity.Property(x => x.Exchange).HasMaxLength(16);
            entity.Property(x => x.Chairman).HasMaxLength(64);
            entity.Property(x => x.Manager).HasMaxLength(64);
            entity.Property(x => x.Secretary).HasMaxLength(64);
            entity.Property(x => x.SetupDate).HasMaxLength(8);
            entity.Property(x => x.Province).HasMaxLength(32);
            entity.Property(x => x.City).HasMaxLength(32);
            entity.Property(x => x.Website).HasMaxLength(200);
            entity.Property(x => x.Email).HasMaxLength(200);
            entity.Property(x => x.Office).HasMaxLength(200);
            entity.HasIndex(x => x.Exchange);
        });

        modelBuilder.Entity<LixingerCompany>(entity =>
        {
            entity.HasKey(x => x.StockCode);
            entity.Property(x => x.StockCode).HasMaxLength(16);
            entity.Property(x => x.Name).HasMaxLength(100);
            entity.Property(x => x.Exchange).HasMaxLength(16);
            entity.HasIndex(x => x.Exchange);
            entity.HasIndex(x => x.Name);
        });

        modelBuilder.Entity<LixingerUsIndex>(entity =>
        {
            entity.HasKey(x => x.StockCode);
            entity.Property(x => x.StockCode).HasMaxLength(16);
            entity.Property(x => x.Name).HasMaxLength(100);
            entity.HasIndex(x => x.Name);
        });

        modelBuilder.Entity<LixingerUsIndexTrackingFund>(entity =>
        {
            entity.HasKey(x => new { x.IndexCode, x.StockCode });
            entity.Property(x => x.IndexCode).HasMaxLength(16);
            entity.Property(x => x.StockCode).HasMaxLength(16);
            entity.Property(x => x.Name).HasMaxLength(200);
            entity.Property(x => x.ShortName).HasMaxLength(100);
            entity.HasIndex(x => x.StockCode);
        });

        modelBuilder.Entity<LixingerCompanyApiRow>(entity =>
        {
            entity.HasKey(x => new { x.ApiKey, x.RowKey });
            entity.Property(x => x.ApiKey).HasMaxLength(64);
            entity.Property(x => x.RowKey).HasMaxLength(128);
            entity.Property(x => x.StockCode).HasMaxLength(24);
            entity.Property(x => x.DataDate).HasMaxLength(32);
            entity.HasIndex(x => new { x.ApiKey, x.StockCode });
            entity.HasIndex(x => new { x.ApiKey, x.DataDate });
        });

        modelBuilder.Entity<StockPremarket>(entity =>
        {
            entity.HasKey(x => new { x.TradeDate, x.TsCode });
            entity.Property(x => x.TradeDate).HasMaxLength(8);
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.HasIndex(x => x.TsCode);
        });

        modelBuilder.Entity<StockSt>(entity =>
        {
            entity.HasKey(x => new { x.TsCode, x.TradeDate });
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.TradeDate).HasMaxLength(8);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.Type).HasMaxLength(16);
            entity.Property(x => x.TypeName).HasMaxLength(32);
            entity.HasIndex(x => x.TradeDate);
        });

        modelBuilder.Entity<StRiskStock>(entity =>
        {
            entity.HasKey(x => new { x.TsCode, x.PubDate, x.ImpDate, x.StType });
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.PubDate).HasMaxLength(8);
            entity.Property(x => x.ImpDate).HasMaxLength(8);
            entity.Property(x => x.StType).HasMaxLength(32);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.StReason).HasMaxLength(500);
            entity.HasIndex(x => x.PubDate);
        });

        modelBuilder.Entity<HsgtStock>(entity =>
        {
            entity.HasKey(x => new { x.TsCode, x.TradeDate, x.Type });
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.TradeDate).HasMaxLength(8);
            entity.Property(x => x.Type).HasMaxLength(8);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.TypeName).HasMaxLength(32);
            entity.HasIndex(x => x.TradeDate);
        });

        modelBuilder.Entity<NewShare>(entity =>
        {
            entity.HasKey(x => x.TsCode);
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.SubCode).HasMaxLength(32);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.IpoDate).HasMaxLength(8);
            entity.Property(x => x.IssueDate).HasMaxLength(8);
            entity.HasIndex(x => x.IpoDate);
        });

        modelBuilder.Entity<BakBasic>(entity =>
        {
            entity.HasKey(x => new { x.TradeDate, x.TsCode });
            entity.Property(x => x.TradeDate).HasMaxLength(8);
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.Industry).HasMaxLength(64);
            entity.Property(x => x.Area).HasMaxLength(64);
            entity.Property(x => x.ListDate).HasMaxLength(8);
            entity.HasIndex(x => x.TsCode);
        });

        modelBuilder.Entity<StockManager>(entity =>
        {
            entity.HasKey(x => new { x.TsCode, x.AnnDate, x.Name, x.Title, x.BeginDate });
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.AnnDate).HasMaxLength(8);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.BeginDate).HasMaxLength(8);
            entity.Property(x => x.Gender).HasMaxLength(8);
            entity.Property(x => x.Lev).HasMaxLength(64);
            entity.Property(x => x.Edu).HasMaxLength(64);
            entity.Property(x => x.National).HasMaxLength(32);
            entity.Property(x => x.Birthday).HasMaxLength(16);
            entity.Property(x => x.EndDate).HasMaxLength(8);
            entity.HasIndex(x => x.Name);
        });

        modelBuilder.Entity<StockReward>(entity =>
        {
            entity.HasKey(x => new { x.TsCode, x.EndDate, x.Name, x.Title });
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.EndDate).HasMaxLength(8);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.AnnDate).HasMaxLength(8);
            entity.HasIndex(x => x.EndDate);
        });

        modelBuilder.Entity<BseMapping>(entity =>
        {
            entity.HasKey(x => new { x.OCode, x.NCode });
            entity.Property(x => x.OCode).HasMaxLength(16);
            entity.Property(x => x.NCode).HasMaxLength(16);
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.ListDate).HasMaxLength(8);
        });

        modelBuilder.Entity<SyncJob>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.JobKey).HasMaxLength(120).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.ApiName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.DailyRunAt).HasMaxLength(8).IsRequired();
            entity.Property(x => x.LastStatus).HasMaxLength(16); // 运行状态缓存字符串，非枚举字段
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
            entity.Property(x => x.Level).HasMaxLength(8).IsRequired().HasConversion<string>();
            entity.Property(x => x.Message).HasMaxLength(4000).IsRequired();
            entity.HasIndex(x => new { x.RunId, x.Id });
        });

        modelBuilder.Entity<DailyQuote>(entity =>
        {
            entity.HasKey(x => new { x.TsCode, x.TradeDate });
            entity.Property(x => x.TsCode).HasMaxLength(32);
            entity.Property(x => x.TradeDate).HasMaxLength(8);
            entity.HasIndex(x => x.TradeDate);
        });

        modelBuilder.Entity<TushareApiCall>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ApiName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Source).HasMaxLength(120);
            entity.Property(x => x.ErrorMessage).HasMaxLength(2000);
            entity.HasIndex(x => x.CalledAtUnixMs);
            entity.HasIndex(x => x.ApiName);
        });

        modelBuilder.Entity<DataApiCallLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ApiKey).HasMaxLength(120).IsRequired();
            entity.Property(x => x.UserEmail).HasMaxLength(320);
            entity.Property(x => x.ClientIp).HasMaxLength(64);
            entity.HasIndex(x => x.CalledAtUnixMs);
            entity.HasIndex(x => x.UserEmail);
            entity.HasIndex(x => x.ApiKey);
        });

        modelBuilder.Entity<DataApiQuota>(entity =>
        {
            entity.HasKey(x => x.UserEmail);
            entity.Property(x => x.UserEmail).HasMaxLength(320);
        });

        modelBuilder.Entity<TrialRequest>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.Company).HasMaxLength(200);
            entity.Property(x => x.Purpose).HasMaxLength(1000);
            entity.Property(x => x.Status).HasMaxLength(16).IsRequired();
            entity.Property(x => x.ReviewNote).HasMaxLength(500);
            entity.HasIndex(x => new { x.Status, x.Id });
            entity.HasIndex(x => x.Email);
        });

        modelBuilder.Entity<ClientToken>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
            entity.Property(x => x.TokenPrefix).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasIndex(x => x.Email);
            entity.HasIndex(x => x.TrialRequestId);
        });

        modelBuilder.Entity<BaiduPanLink>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.OfferId).HasMaxLength(64);
            entity.Property(x => x.Category).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ShareUrl).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.ExtractCode).HasMaxLength(16);
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.FileSize).HasMaxLength(64);
            entity.Property(x => x.Remark).HasMaxLength(1000);
            entity.Property(x => x.CheckStatus).HasMaxLength(16).HasConversion<string>();
            entity.Property(x => x.CheckMessage).HasMaxLength(500);
            entity.Property(x => x.CreatedByEmail).HasMaxLength(320);
            entity.HasIndex(x => new { x.IsEnabled, x.SortOrder, x.Id });
            entity.HasIndex(x => x.Category);
            entity.HasIndex(x => x.UpdatedAtUtc);
        });
    }
}
