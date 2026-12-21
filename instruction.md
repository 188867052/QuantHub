# QuantFold 项目设计与开发指令

> **AI 助手必读**：本文件是项目设计约定与不可违反规则的唯一事实来源（source of truth）。
> 在对本仓库做任何修改之前，先完整阅读本文件并严格遵守。
> 位置：仓库根目录 `instruction.md`。主流 AI 编码工具（Cursor / Claude Code / Codex / GitHub Copilot 等）会自动发现并加载根目录指令文件。

---

## 0. 最高优先级规则（TL;DR）

1. **数据库表结构（列 + 索引）的唯一来源是 `backend/api/Migrations/Tables/*.sql`**。任何表结构变更先改这里。
2. **新增列、索引的创建 / 删除 / 重建由 `SchemaSynchronizer` 在启动时自动对齐**，无需手写 DDL。
3. **列的 rename / delete 不能自动推断**：只会在启动日志告警，必须新建 `backend/api/Migrations/once/` 一次性脚本处理。
4. **一次性脚本执行后严禁修改**（校验和锁定，改动会导致启动失败）；要改就新增脚本。
5. 前端使用 **TypeScript / TSX + TanStack Query**，非首屏页面懒加载；所有改动必须通过 `dotnet test`、`npm test`、`npm run typecheck`、`npm run build`。

---

## 1. 项目概览

QuantFold 数据平台：面向量化研究的数据产品网站 MVP。React 前端 + ASP.NET Core Web API + SQLite。当前行情为模拟样本，不作为投资依据。

- 线上地址：`http://122.51.32.81:8080`（HTTP，systemd 服务 `qdcdata`）
- 本仓库路径：`D:\repos\quant`

## 2. 技术栈

| 层 | 技术 |
|---|---|
| 后端 | .NET 10 / ASP.NET Core Web API / EF Core / SQLite |
| 前端 | React + Vite + TypeScript（`.ts/.tsx`）+ React Router 7 + TanStack Query |
| 数据库 | SQLite（本地与线上统一），线上主库 `/var/lib/qdcdata/qdcdata.db` |
| 测试 | 后端 xUnit；前端 Vitest + Testing Library |
| 部署 | `deploy/deploy.ps1`（PowerShell）/ `deploy/deploy.sh`（Git Bash）via SSH/SCP |

## 3. 数据库 Schema 设计（核心，最高优先级）

### 3.1 唯一来源原则

- 每张表一个脚本：`backend/api/Migrations/Tables/<TableName>.sql`。
- **表的所有列定义和所有索引定义都必须写在该表脚本内**，不要在别处重复定义。
- `Tables/*.sql` 既是新建库的建表脚本，也是线上库结构对齐的期望定义。
- 代码中的实体 / 模型必须与实际表结构保持一致；新增或改动字段后要同步核对。

### 3.2 迁移目录与执行顺序

`MigrationRunner.ApplyAsync` 每次启动按以下顺序执行：

1. `__MigrationLogs` 日志表（若不存在则建）
2. 旧版 `QdcDataScriptLog` 记录导入（Legacy）
3. `Tables/*.sql`（类型 `Init`），顺序由 `Tables/_Order.txt` 控制
4. **`SchemaSynchronizer.SynchronizeAsync`（类型 `Schema`）**——以表脚本为准自动对齐线上库
5. `Seeds/*.sql`（类型 `Seed`），每次启动执行，必须幂等（先删后插），顺序由 `Seeds/_Order.txt` 控制
6. `once/*.sql`（类型 `Once`），仅执行一次，顺序由 `once/_Order.txt` 控制

每个目录用 `_Order.txt` 列出脚本名（`#` 开头为注释）；未列出的 `*.sql` 会按文件名顺序追加并告警。

### 3.3 SchemaSynchronizer 自动对齐规则

| 场景 | 行为 |
|---|---|
| 脚本有、线上缺的列 | 自动 `ALTER TABLE ... ADD COLUMN`，使用脚本中的原始定义 |
| 脚本有、线上缺的索引 | 自动 `CREATE [UNIQUE] INDEX` |
| 线上有、脚本已删的**用户索引** | 自动 `DROP INDEX` |
| 索引定义变化（列 / UNIQUE / WHERE） | 自动 DROP + CREATE（重建） |
| `sqlite_autoindex_*`（UNIQUE / PK 约束自动创建） | **不动**，不对比、不删除 |
| 线上有、脚本没有的列（残留列 / rename / delete） | **只告警，不自动 DROP**——必须人工写 once 脚本 |
| 每条 DDL | 独立自动提交并写入 `__MigrationLogs`（`ScriptType=Schema`） |

全部操作幂等：中途失败只留下已完成部分，下次启动自动补齐。索引按规范化 SQL 对比（忽略索引名、空白差异、`IF NOT EXISTS`），保留 UNIQUE 标志、列与 WHERE 子句。

### 3.4 版本化与日志

- 所有脚本执行记录写入 `__MigrationLogs`：批次 ID、脚本类型、名称、SHA-256 校验和、状态、耗时、错误信息。
- 脚本类型枚举：`Init` / `Seed` / `Once` / `Legacy` / `Schema`。
- **一次性脚本校验和锁定**：已执行的 `once/*.sql` 若内容变化，API 启动直接报错，防止静默重跑。
- 管理后台 `/admin/releases` 可查看执行记录。

### 3.5 修改 Schema 的标准流程（AI 必须遵守）

1. **加列**：在对应 `Tables/<T>.sql` 的 `CREATE TABLE` 里加列定义 → 启动自动 `ADD COLUMN`。
2. **加索引**：在对应 `Tables/<T>.sql` 里加 `CREATE [UNIQUE] INDEX ...;` → 启动自动创建。
3. **改索引**：直接改表脚本里的索引定义 → 启动自动 DROP + CREATE。
4. **删索引**：从表脚本删掉该索引行 → 启动自动 DROP（用户索引）。
5. **rename / delete 列**：新建 `Migrations/once/xxx.sql` 写迁移（SQLite 需重建表或 ALTER），追加到 `once/_Order.txt`，并同步更新表脚本定义。
6. **新增表**：新建 `Tables/<T>.sql`，追加到 `Tables/_Order.txt`，确保幂等（`IF NOT EXISTS`）。
7. **禁止修改已执行的一次性脚本**：需要变更就新建一个。
8. 改完运行一致性检查：确认线上库与脚本零漂移（列、索引一一对应）。

## 4. API 设计

- **一个数据 API 一张表**：每个对外数据接口对应独立的数据表，SQL 脚本纳入仓库（13 个基础数据接口对应各自的表）。
- 默认限流：**2 次 / 秒**，除非明确说明。
- 所有 `/api` 请求由中间件写入 `ApiLogs`（敏感字段掩码）；日志页支持检索、排序、分页、详情、清理。
- 公开只读查询端点：`GET /api/data/<key>/records`，参数走白名单，`limit` 1–200（默认 20）。
- 认证：JWT（8 小时）；权限由数据库内角色实时校验（RBAC，`Seeds/Rbac_seed.sql`）。
- 每个数据接口需有文档（输入参数、输出字段、落表、官方文档链接），`/docs` 支持在线调用测试。

## 5. 前端设计

- **TypeScript / TSX**：全部源码使用 `.ts/.tsx`，入口 `src/main.tsx`，`npm run typecheck` 零错误。
- **TanStack Query**：服务端状态统一用 TanStack Query 管理，不要用手写 `useAdminList`。
- **代码精简 / 组件化**：重复逻辑抽组件或 hooks；合理使用 `memo` 优化重渲染。
- **懒加载**：`HomePage` / `LoginPage` 等非首屏页面用 `React.lazy` 分包；持续关注包体积。
- **日期处理**：统一使用项目既有方案，不要混用多套日期库。
- 管理后台筛选快捷按钮（如 `/admin/sync` 的 Tushare / 理杏仁）应保持与数据监控页一致。

## 6. 测试（改动后必须通过）

| 命令 | 作用 |
|---|---|
| `dotnet test .\backend\tests\api.tests\api.tests.csproj` | 后端 xUnit（限流、schema、AutoMapper、枚举契约等） |
| `cd frontend && npm test` | 前端 Vitest + Testing Library |
| `cd frontend && npm run typecheck` | TypeScript 类型检查（零错误） |
| `cd frontend && npm run build` | 生产构建（验证打包 / 懒加载） |

新增 schema 迁移逻辑必须补 `SchemaSynchronizerTests` 覆盖（补列、建索引、删索引、autoindex、幂等、真实脚本零漂移）。

## 7. 性能与导出

- **慢请求 Top 10**（`/admin/performance`）表格需包含"参数"列。
- Excel / CSV 导出统一优化：流式写出、单次上限（如数据库浏览 50,000 行，超出截断并提示）；整数 / 浮点写为 Excel 数值，日期写为日期格式，BLOB 用占位符。
- 数据库浏览导出沿用页面搜索 / 排序 / 敏感字段脱敏规则。
- API 日志聚合查询合并为单次 `GroupBy`，避免多次往返。

## 8. 部署

- 命令：`.\deploy\deploy.ps1`（PowerShell）或 `DEPLOY_PASS='<pwd>' bash ./deploy/deploy.sh`（Git Bash / CI）。
- 目标：`root@122.51.32.81:8080`，SSH 密码交互输入或环境变量传入（不写入仓库）。
- 部署会构建 React、发布 Linux x64 自包含 API、SCP 上传、配置 systemd `qdcdata` 与持久化 SQLite。
- 部署前先跑通第 6 节全部测试。

## 9. AI 提交前检查清单

- [ ] 表结构变更已同步到 `Tables/*.sql`（唯一来源）
- [ ] rename / delete 列已写 `once/` 脚本，且未修改已执行脚本
- [ ] 新增脚本已加入对应 `_Order.txt`
- [ ] 前端使用 TS/TSX，无手写 `useAdminList`
- [ ] `dotnet test` / `npm test` / `npm run typecheck` / `npm run build` 全通过
- [ ] 数据库与脚本零漂移（列、索引一致）
