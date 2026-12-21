# AGENTS.md

本仓库的完整设计约定、架构规则和提交前检查清单见根目录 **[instruction.md](./instruction.md)**。
在开始任何修改之前，请先完整阅读该文件并严格遵守。

## 核心规则速览

1. **数据库表结构（列 + 索引）的唯一来源是 `backend/api/Migrations/Tables/*.sql`**，任何结构变更先改这里。
2. **新增列、索引增删/重建由 `SchemaSynchronizer` 启动时自动对齐**；列的 rename/delete 必须新建 `Migrations/once/` 一次性脚本，不能自动推断。
3. **已执行的一次性脚本禁止修改**（校验和锁定），需要变更就新建脚本。
4. 前端统一 **TypeScript/TSX + TanStack Query**，非首屏页面懒加载；服务端状态不要用手写 `useAdminList`。
5. 改动后必须通过：`dotnet test`、`npm test`、`npm run typecheck`、`npm run build`。
6. 数据 API 默认限流 2 次/秒；慢请求 Top 10 需带参数列。

完整细节、执行顺序、迁移流程与检查清单以 `instruction.md` 为准。
