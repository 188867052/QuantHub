# QuantFold 项目指令索引

> **AI 助手必读**：本文件是项目约定的入口索引。具体规则按模块拆分到下列文档，修改仓库前请先阅读对应模块的文档并严格遵守。
> 位置：仓库根目录。主流 AI 编码工具（Cursor / Claude Code / Codex / GitHub Copilot 等）会自动发现并加载根目录指令文件。

## 模块文档

| 文档 | 覆盖范围 |
|---|---|
| [数据库](./instruction-database.md) | 表结构唯一来源、迁移执行顺序、SchemaSynchronizer 对齐规则、版本化日志、改表流程 |
| [后端](./instruction-backend.md) | API 设计、认证与 RBAC、限流、API 日志、慢请求与导出 |
| [前端](./instruction-frontend.md) | TypeScript / TSX、TanStack Query、懒加载、路由鉴权、页面约定 |
| [测试](./instruction-testing.md) | 改动后必跑命令、迁移逻辑的测试覆盖要求 |
| [部署](./instruction-deployment.md) | 部署脚本、目标主机、发布前置检查 |

---

## 0. 最高优先级规则（TL;DR）

1. **数据库表结构（列 + 索引）的唯一来源是 `backend/api/Migrations/Tables/*.sql`**。任何表结构变更先改这里。
2. **新增列、索引的创建 / 删除 / 重建由 `SchemaSynchronizer` 在启动时自动对齐**，无需手写 DDL。
3. **列的 rename / delete 不能自动推断**：只会在启动日志告警，必须新建 `backend/api/Migrations/once/` 一次性脚本处理。
4. **一次性脚本执行后严禁修改**（校验和锁定，改动会导致启动失败）；要改就新增脚本。
5. 前端使用 **TypeScript / TSX + TanStack Query**，非首屏页面懒加载；所有改动必须通过 `dotnet test`、`npm test`、`npm run typecheck`、`npm run build`。

完整细节、执行顺序、迁移流程与检查清单以各模块文档为准。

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

---

## 9. AI 提交前检查清单

- [ ] 表结构变更已同步到 `Tables/*.sql`（唯一来源）
- [ ] rename / delete 列已写 `once/` 脚本，且未修改已执行脚本
- [ ] 新增脚本已加入对应 `_Order.txt`
- [ ] 前端使用 TS/TSX，无手写 `useAdminList`
- [ ] `dotnet test` / `npm test` / `npm run typecheck` / `npm run build` 全通过
- [ ] 数据库与脚本零漂移（列、索引一致）
