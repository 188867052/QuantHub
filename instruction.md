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
6. **每次有新的改动，都必须同步到 Jira 看板 QUANT**（`http://122.51.32.81:8082/p/QUANT/board`）创建一条 issue 记录变更内容、影响范围与验证结果，便于 track。**description 只在创建时写一次；后续验证结果、PR/merge、部署结果、补充说明一律追加 comment，不要反复修改 description。**详见下方「变更记录（Jira）」章节。
7. **git commit title 必须以 Jira 编号开头**（如 `QUANT-5 迁移看板`）。Release 记录页会把标题里的 `QUANT-N` 渲染成可点击链接直达看板 issue；新建 issue 后需在 `frontend/src/lib/jira.ts` 的 `ISSUE_ID_BY_NUMBER` 追加「编号 → 数据库 Id」映射，否则链接降级为纯文本。历史 commit 里的 `SSO-N` 也会识别，链接同样指向 QUANT 项目。
8. **代码提交必须走 Pull Request：提交代码 → 建 PR → merge，禁止直接 push 到 `main`**。流程见下方「代码提交流程（PR）」章节。

完整细节、执行顺序、迁移流程与检查清单以各模块文档为准。

---

## 代码提交流程（PR）

**任何代码改动都不能直接提交到 `main`。必须走完整 PR 流程：建分支 → 提交 → push 分支 → 创建 PR → merge 到 main。**

- 仓库：`https://github.com/188867052/quant`（私有；匿名 GitHub API 返回 404，需带 token）
- 认证：本机 git credential manager 已配置，`git push` 可直接用；调 GitHub API 取 token：

```bash
TOKEN=$(printf "protocol=https\nhost=github.com\n\n" | git credential fill | grep '^password=' | cut -d= -f2-)
```

- 标准流程（`main` 为基线）：

```bash
# 1) 同步 main（若有本地未推提交先 git push origin main）
git checkout main && git pull origin main

# 2) 建分支并提交（commit title 以 Jira 编号开头，如 QUANT-5 xxx）
git checkout -b feature/<简短描述>
git add -A && git commit -m "QUANT-N 改动说明"

# 3) push 分支
git push -u origin feature/<简短描述>

# 4) 创建 PR（head=分支，base=main）
curl -X POST -H "Authorization: Bearer $TOKEN" -H "Accept: application/vnd.github+json" \
  -H "Content-Type: application/json" \
  -d '{"title":"QUANT-N 改动说明","head":"feature/<简短描述>","base":"main","body":"变更内容/验证结果"}' \
  https://api.github.com/repos/188867052/quant/pulls

# 5) squash merge（<PR号> 为上一步返回的 number）
curl -X PUT -H "Authorization: Bearer $TOKEN" -H "Accept: application/vnd.github+json" \
  -H "Content-Type: application/json" \
  -d '{"commit_title":"QUANT-N 改动说明 (#<PR号>)","merge_method":"squash"}' \
  https://api.github.com/repos/188867052/quant/pulls/<PR号>/merge

# 6) 本地同步并清理分支
git checkout main && git pull origin main
git branch -d feature/<简短描述> && git push origin --delete feature/<简短描述>
```

- 验证：PR 页面显示 `Merged`；本地 `git log` 能看到 merge commit；工作区干净。
- 配套：merge 后给相关 Jira issue 补 comment，带 PR 链接与 merge commit 链接。

---

## 变更记录（Jira）

**规则**：每次对仓库有实质改动（代码、配置、文档、部署），都要在 Jira 项目 **QUANT** 创建一条 issue。即使是小改动也要记录，方便追溯。

- 看板：`http://122.51.32.81:8082/p/QUANT/board`（Jira Lite，自建 SPA，项目 Key `QUANT`，ProjectId = 3）
- issue 内容至少包含：变更时间、涉及文件/范围、改动内容、验证结果（测试结果 / 部署结果）、commit hash（若有）。
- **description 只在创建时写一次**：作为本次变更的原始快照。创建后新增的验证结果、PR 链接、merge commit、部署结果、截图说明、后续决策等，**必须追加 comment**，禁止反复覆盖 description。
- 写入方式：Jira Lite 的创建接口需 SSO 登录 token，自动化不可靠；**约定直接写服务端 SQLite 库**（`root@122.51.32.81:/var/lib/jira/jira.db`），这是本项目已采用的写法。

写入模板（在服务器上执行，需先查出 `Number` 与 `Rank` 的下一个值）：

```bash
ssh root@122.51.32.81 'sqlite3 /var/lib/jira/jira.db "
INSERT INTO Issues
  (ProjectId, Number, Title, Description, Type, Priority, ColumnId, ReporterId, Rank, CreatedAtUtc, UpdatedAtUtc)
SELECT
  3,
  COALESCE((SELECT MAX(Number) FROM Issues WHERE ProjectId=3), 0) + 1,
  '<标题>',
  '<描述：时间/范围/内容/验证/commit>',
  'Task', 'Medium',
  10,            -- QUANT 的 Done 列（ColumnId=10）；进行中可用 9，待办用 8
  6,             -- ReporterId=6 即 542153354@qq.com
  COALESCE((SELECT MAX(Rank) FROM Issues WHERE ProjectId=3), 0) + 1024,
  datetime('now'), datetime('now');
"'
```

写入后校验：`sqlite3 /var/lib/jira/jira.db "SELECT Number,Title FROM Issues WHERE ProjectId=3 AND Number=(SELECT MAX(Number) FROM Issues WHERE ProjectId=3);"` 拿到新 issue 的 `Number` 与 `Id`。

> 注意：描述里的单引号需转义为 `''`；换行用 `\n` 或直接写在同一行。不要把密码、token 等敏感信息写进 issue。

**追加 comment（后续补充一律走这里）**：`IssueId` 用详情页 URL `/p/QUANT/issues/{id}` 里的数字，不是 QUANT-N 展示编号。

```bash
ssh root@122.51.32.81 "sqlite3 /var/lib/jira/jira.db \"INSERT INTO Comments (IssueId, AuthorId, Body, CreatedAtUtc, UpdatedAtUtc) VALUES (156, 6, '验证补充：npm test 90 passed；已建 PR；部署 health ok', datetime('now'), datetime('now'));\""
```

> 注意：Body 里的单引号同样需转义为 `''`；一条 comment 只记录一次补充，不要把多次更新堆到 description。

**commit title 与可点击链接**：提交的 title 必须以 `QUANT-N` 开头（N 即上面的 Number），例如 `QUANT-5 迁移 Jira 看板`。Release 记录页的「提交说明」列把 `QUANT-N` 渲染成 Jira 链接（历史 `SSO-N` 也识别，统一指向 QUANT 项目）。Jira Lite 详情页按数据库 `Id` 定位（`/p/QUANT/issues/{id}`），不是展示编号，所以每建一条 issue 都要在 `frontend/src/lib/jira.ts`：
1. 在 `ISSUE_ID_BY_NUMBER` 追加 `N: Id`（如 `5: 39`）；
2. 若新增了映射，`lib/jira.test.ts` 的用例按需补充。
未登记的编号会降级为纯文本，不会产生死链。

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
- [ ] 本次改动已同步到 Jira 看板 QUANT（`http://122.51.32.81:8082/p/QUANT/board`）创建 issue；后续补充已追加 comment，未反复改 description
