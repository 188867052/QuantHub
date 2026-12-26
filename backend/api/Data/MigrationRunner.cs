using System.Data.Common;
using SharedKit.Data;

namespace QuantHub.Api.Data;

/// <summary>
/// 薄包装：真正的迁移逻辑在公共组件库 <c>SharedKit.Data.MigrationRunner</c>。
/// 这里只把本项目原有的参数（releaseRef、旧脚本日志表 QdcDataScriptLog、自带 SchemaSynchronizer（SharedKit 1.1.0 版本不支持 [dbo].[table] 限定名与多余索引清理））
/// 转成 MigrationOptions，调用点与测试无需改动。
/// </summary>
public static class MigrationRunner
{
    private const string LegacyLogTable = "QdcDataScriptLog";

    public static Task ApplyAsync(
        DbConnection connection,
        string migrationsRoot,
        string? releaseRef = null,
        CancellationToken cancellationToken = default)
        => SharedKit.Data.MigrationRunner.ApplyAsync(
            connection,
            migrationsRoot,
            new MigrationOptions
            {
                ReleaseRef = releaseRef,
                LegacyLogTable = LegacyLogTable,
                SchemaSync = SchemaSynchronizer.SynchronizeAsync,
            },
            cancellationToken);
}
