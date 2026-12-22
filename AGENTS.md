# AGENTS.md

本仓库的设计约定按模块拆分，入口是根目录 **[指令索引 instruction.md](./instruction.md)**；具体规则见 [数据库](./instruction-database.md)、[后端](./instruction-backend.md)、[前端](./instruction-frontend.md)、[测试](./instruction-testing.md)、[部署](./instruction-deployment.md)。
在开始任何修改之前，请先阅读索引并完整阅读对应模块的文档，严格遵守。

## 核心规则速览

1. **数据库表结构（列 + 索引）的唯一来源是 `backend/api/Migrations/Tables/*.sql`**，任何结构变更先改这里。
2. **新增列、索引增删/重建由 `SchemaSynchronizer` 启动时自动对齐**；列的 rename/delete 必须新建 `Migrations/once/` 一次性脚本，不能自动推断。
3. **已执行的一次性脚本禁止修改**（校验和锁定），需要变更就新建脚本。
4. 前端统一 **TypeScript/TSX + TanStack Query**，非首屏页面懒加载；服务端状态不要用手写 `useAdminList`。
5. 改动后必须通过：`dotnet test`、`npm test`、`npm run typecheck`、`npm run build`。
6. 数据 API 默认限流 2 次/秒；慢请求 Top 10 需带参数列。
7. **每次有新的改动，都要在 Jira 看板 QUANT（`http://122.51.32.81:8082/p/QUANT/board`）创建 issue 记录变更内容、范围与验证结果**；**description 只在创建时写一次，后续验证/PR/部署/补充说明一律追加 comment，不要反复改 description**。commit title 必须以 `QUANT-N` 开头（如 `QUANT-5 迁移 Jira 看板`）；Jira Lite 新版按 issue key 定位（`/p/issues/QUANT-N`），`frontend/src/lib/jira.ts` 直接按 key 生成链接，新建 issue 无需登记映射。历史 `SSO-N` 也识别，统一指向 QUANT 项目。写入方式与模板见 [指令索引](./instruction.md) 的「变更记录（Jira）」章节。

完整细节、执行顺序、迁移流程以 [数据库文档](./instruction-database.md) 为准；提交前检查清单见 [指令索引](./instruction.md)。
