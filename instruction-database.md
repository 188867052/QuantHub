# 数据库设计约定

> QuantHub 数据库 schema 与迁移规则的唯一事实来源。从根目录 `instruction.md` 拆分，修改数据库相关代码或脚本前必须完整阅读本文。
> 返回[指令索引](./instruction.md)。

## 1. 唯一来源原则

- 每张表一个脚本：`backend/api/Migrations/Tables/<TableName>.sql`。
- **表的所有列定义和所有索引定义都必须写在该表脚本内**，不要在别处重复定义。
- `Tables/*.sql` 既是新建库的建表脚本，也是线上库结构对齐的期望定义。
- 代码中的实体 / 模型必须与实际表结构保持一致；新增或改动字段后要同步核对。

## 2. 迁移目录与执行顺序

`MigrationRunner.ApplyAsync` 每次启动按以下顺序执行：

1. `__MigrationLogs` 日志表（若不存在则建）
2. 旧版 `QdcDataScriptLog` 记录导入（Legacy）
3. `Tables/*.sql`（类型 `Init`），顺序由 `Tables/_Order.txt` 控制
4. **`SchemaSynchronizer.SynchronizeAsync`（类型 `Schema`）**——以表脚本为准自动对齐线上库
5. `Seeds/*.sql`（类型 `Seed`），每次启动执行，必须幂等（先删后插），顺序由 `Seeds/_Order.txt` 控制
6. `once/*.sql`（类型 `Once`），仅执行一次，顺序由 `once/_Order.txt` 控制

每个目录用 `_Order.txt` 列出脚本名（`#` 开头为注释）；未列出的 `*.sql` 会按文件名顺序追加并告警。

## 3. SchemaSynchronizer 自动对齐规则

| 场景 | 行为 |
|---|---|
| 脚本有、线上缺的列 | 自动 `ALTER TABLE ... ADD COLUMN`，使用脚本中的原始定义 |
| 脚本有、线上缺的索引 | 自动 `CREATE [UNIQUE] INDEX` |
| 线上有、脚本已删的**用户索引** | 自动 `DROP INDEX` |
| 索引定义变化（列 / UNIQUE / WHERE） | 自动 DROP + CREATE（重建） |
| `sys.indexes` 中 `is_unique_constraint=1` / `is_primary_key=1` 的系统索引 | **不动**，不对比、不删除 |
| 线上有、脚本没有的列（残留列 / rename / delete） | **只告警，不自动 DROP**——必须人工写 once 脚本 |
| 每条 DDL | 独立自动提交并写入 `__MigrationLogs`（`ScriptType=Schema`） |

全部操作幂等：中途失败只留下已完成部分，下次启动自动补齐。索引按规范化 SQL 对比（忽略索引名、空白差异、`IF NOT EXISTS`），保留 UNIQUE 标志、列与 WHERE 子句。

## 4. 版本化与日志

- 所有脚本执行记录写入 `__MigrationLogs`：批次 ID、脚本类型、名称、SHA-256 校验和、状态、耗时、错误信息。
- 脚本类型枚举：`Init` / `Seed` / `Once` / `Legacy` / `Schema`。
- **一次性脚本校验和锁定**：已执行的 `once/*.sql` 若内容变化，API 启动直接报错，防止静默重跑。
- 管理后台 `/admin/releases` 可查看执行记录。

## 5. 修改 Schema 的标准流程（AI 必须遵守）

1. **加列**：在对应 `Tables/<T>.sql` 的 `CREATE TABLE` 里加列定义 → 启动自动 `ADD COLUMN`。
2. **加索引**：在对应表脚本里加 `CREATE [UNIQUE] INDEX ...;` → 启动自动创建。
3. **改索引**：直接改表脚本里的索引定义 → 启动自动 DROP + CREATE。
4. **删索引**：从表脚本删掉该索引行 → 启动自动 DROP（用户索引）。
5. **rename / delete 列**：新建 `Migrations/once/xxx.sql` 写迁移（T-SQL 使用 ALTER TABLE 或新表迁移），追加到 `once/_Order.txt`，并同步更新表脚本定义。
6. **新增表**：新建 `Tables/<T>.sql`，追加到 `Tables/_Order.txt`，确保幂等（`IF NOT EXISTS`）。
7. **禁止修改已执行的一次性脚本**：需要变更就新建一个。
8. 改完运行一致性检查：确认线上库与脚本零漂移（列、索引一一对应）。
