# QuantHub 项目指令索引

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

0. **顺序铁律（适用于所有项目：JIRA / QUANT / SSO / WORKSPACE 等）：开工即置 `In Progress` → 提交代码 → 建 PR 并 merge → 部署成功 → `/api/health` 返回 ok → 线上校验通过，最后才更新 Jira（补 comment + 置 `Done`）。绝不允许先更新 Jira 为 `Done` 再部署/改代码，否则 Jira 记录与线上真实状态不符会被打回；若部署/校验尚未完成，宁可停在 `In Progress`。`Close` 只能人工验收后关闭，Agent 不得自置 `Close`；每次状态变更必须同时追加 comment 说明原因（见「issue 状态流转」）。**

1. **数据库表结构（列 + 索引）的唯一来源是 `backend/api/Migrations/Tables/*.sql`**。任何表结构变更先改这里。
2. **新增列、索引的创建 / 删除 / 重建由 `SchemaSynchronizer` 在启动时自动对齐**，无需手写 DDL。
3. **列的 rename / delete 不能自动推断**：只会在启动日志告警，必须新建 `backend/api/Migrations/once/` 一次性脚本处理。
4. **一次性脚本执行后严禁修改**（校验和锁定，改动会导致启动失败）；要改就新增脚本。
5. 前端使用 **TypeScript / TSX + TanStack Query**，非首屏页面懒加载；所有改动必须通过 `dotnet test`、`npm test`、`npm run typecheck`、`npm run build`。
6. **每次有新的改动，都必须同步到 Jira 看板 QUANT**（`http://122.51.32.81:8082/p/QUANT/board`）创建一条 issue 记录变更内容、影响范围与验证结果，便于 track；**用户已报的 issue 直接复用，不要为同一修复另建 issue**。**禁止改动用户已在 Jira 添加的描述（description）**：任何 agent、脚本、seed 或批量数据修复都不得覆盖、精简、清空或改写已有 description（「先备份到 comment 再精简」同样禁止）；description 只在创建时写一次，后续验证结果、PR/merge、部署结果、补充说明一律追加 comment。发现被误改时须立即恢复原描述并停用导致覆盖的脚本/seed。详见下方「变更记录（Jira）」章节。
7. **git commit title 必须带 Jira 编号**，统一格式：`<type>: QUANT-<编号> <简短描述>`（例如 `fix: QUANT-21 收尾 comment 作者改回 Agent + 幂等 seed`）。`<type>` 取 `feat` / `fix` / `chore` / `docs` / `refactor` 等；编号必须来自本仓库 issue 所对应的 `QUANT` 看板 issue；描述跟在编号后、简明扼要。没有对应 issue 的改动先在 `QUANT` 看板建 issue 再提交。Release 记录页会把标题里的 `QUANT-N` 渲染成可点击链接直达看板 issue（正则扫描整个标题，type 在前不影响识别）。Jira Lite 新版按 issue key 定位（`/p/issues/QUANT-N`），`frontend/src/lib/jira.ts` 直接按 key 生成链接，新建 issue 无需登记映射。历史 commit 里的 `SSO-N` 也会识别，链接同样指向 QUANT 项目；SSO-1/SSO-2 已迁回 SSO 看板，保留为纯文本避免死链。squash merge 的 `commit_title` 同样遵守此格式。
8. **代码提交必须走 Pull Request：提交代码 → 建 PR → merge，禁止直接 push 到 `main`**。流程见下方「代码提交流程（PR）」章节。
9. **涉及前端 / UI 的改动必须执行自动 UI 测试，并在 Jira（Agent Pilot）comment 附 test evidence：截图必须上传为附件并用 `<img src="/api/attachments/<附件ID>/download" alt="...">` 内嵌显示，不能只写本地路径**，另附可复现测试流程；未通过或无内嵌截图证据不得置 `Done`。详见 [测试](./instruction-testing.md) 第 3 节。

完整细节、执行顺序、迁移流程与检查清单以各模块文档为准。

---

## 代码提交流程（PR）

**任何代码改动都不能直接提交到 `main`。必须走完整 PR 流程：建分支 → 提交 → push 分支 → 创建 PR → merge 到 main。**

- 仓库：`https://github.com/188867052/quant-hub`（私有；匿名 GitHub API 返回 404，需带 token）
- 认证：本机 git credential manager 已配置，`git push` 可直接用；调 GitHub API 取 token：

```bash
TOKEN=$(printf "protocol=https\nhost=github.com\n\n" | git credential fill | grep '^password=' | cut -d= -f2-)
```

- 标准流程（`main` 为基线）：

```bash
# 1) 同步 main（若有本地未推提交先 git push origin main）
git checkout main && git pull origin main

# 2) 建分支并提交（commit title 格式：<type>: QUANT-N <描述>，如 fix: QUANT-5 xxx）
git checkout -b feature/<简短描述>
git add -A && git commit -m "feat: QUANT-N 改动说明"

# 3) push 分支
git push -u origin feature/<简短描述>

# 4) 创建 PR（head=分支，base=main）
curl -X POST -H "Authorization: Bearer $TOKEN" -H "Accept: application/vnd.github+json" \
  -H "Content-Type: application/json" \
  -d '{"title":"feat: QUANT-N 改动说明","head":"feature/<简短描述>","base":"main","body":"变更内容/验证结果"}' \
  https://api.github.com/repos/188867052/quant-hub/pulls

# 5) squash merge（<PR号> 为上一步返回的 number）
curl -X PUT -H "Authorization: Bearer $TOKEN" -H "Accept: application/vnd.github+json" \
  -H "Content-Type: application/json" \
  -d '{"commit_title":"feat: QUANT-N 改动说明 (#<PR号>)","merge_method":"squash"}' \
  https://api.github.com/repos/188867052/quant-hub/pulls/<PR号>/merge

# 6) 本地同步并清理分支
git checkout main && git pull origin main
git branch -d feature/<简短描述> && git push origin --delete feature/<简短描述>
```

- 验证：PR 页面显示 `Merged`；本地 `git log` 能看到 merge commit；工作区干净。
- 配套：merge 后给相关 Jira issue 补 comment，带 PR 链接与 merge commit 链接。

---

## 变更记录（Jira）

**规则**：每次对仓库有实质改动（代码、配置、文档、部署），都要在 Jira 项目 **QUANT** 创建一条 issue。即使是小改动也要记录，方便追溯。**用户已报的 bug / 需求 issue 直接复用，不要为同一修复另建 issue。**

- 看板：`http://122.51.32.81:8082/p/QUANT/board`（Jira Lite，自建 SPA，项目 Key `QUANT`，ProjectId = 3）
- 列 Id：Draft=121、To Do=8、In Progress=9、Done=122、Close=123（旧 Done=10 已废弃，勿再使用）。
- 类型建议：新功能 `Story`、界面/配置调整 `Task`、缺陷修复 `Bug`；优先级一般 `Medium`，重要修复 `High`。
- issue 内容至少包含：变更时间、涉及文件/范围、改动内容、验证结果（测试结果 / 部署结果）、commit hash（若有）。
- **description 只在创建时写一次**：作为本次变更的原始快照。创建后新增的验证结果、PR 链接、merge commit、部署结果、截图说明、后续决策等，**必须追加 comment**，禁止反复覆盖 description。
- **最高优先级：禁止改动用户已在 Jira 添加的描述（description）**：纯文本、HTML、含附件引用的内容均不可覆盖、精简、清空或改写；「先备份到 comment 再精简」同样禁止。发现被误改时须立即从 comment 备份或历史记录恢复原描述，并停用导致覆盖的脚本/seed。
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

**追加 comment（后续补充一律走这里）**：`IssueId` 用数据库 `Issues.Id`，不是 QUANT-N 展示编号。新版详情页 URL 是 `/p/issues/QUANT-N`（不含 Id），可用 `sqlite3 /var/lib/jira/jira.db "SELECT Id FROM Issues WHERE ProjectId=3 AND Number=N;"` 查到。

```bash
ssh root@122.51.32.81 "sqlite3 /var/lib/jira/jira.db \"INSERT INTO Comments (IssueId, AuthorId, Body, CreatedAtUtc, UpdatedAtUtc) VALUES (156, 9, '<p><strong>需求</strong>：...</p><p><strong>改动</strong>：...</p>', datetime('now'), datetime('now'));\""
```

> 注意：Body 里的单引号同样需转义为 `''`；一条 comment 只记录一次补充，不要把多次更新堆到 description。AuthorId=9 为 Agent。

**comment 格式规范（Agent 追加的 comment 必须遵守）**：

- 使用 HTML 富文本（Jira Lite 支持 `<p>` `<strong>` `<ul>` `<li>` `<code>` `<a>` `<br>` `<img>`），**禁止一整段无换行的纯文本堆砌**；每个类目独立成段，条目分行或列成列表。
- 类目名统一加粗，固定顺序：**需求** → **改动** → **验证** → **关联**（可选 **附注**）。**以需求为主，着重讲改了什么、用户可见效果**；根因与过程信息点到为止，不要写成技术流水账。
- 裸 URL 后留空格/换行，或用 `<a href="...">...</a>` 显式链接，避免 URL 紧挨中文被吞进 href。
- 收尾 comment 模板：

```html
<p><strong>需求</strong>：一句话说清用户要解决的问题与预期效果。</p>
<p><strong>改动</strong>：</p>
<ul><li>改了什么 1（用户可见行为优先，必要时附关键实现）。</li><li>改了什么 2。</li></ul>
<p><strong>验证</strong>：</p>
<ul><li>dotnet test / npm test / typecheck / build 结果。</li><li>部署批次、/api/health、线上校验结果；涉及 UI 的改动附 test evidence（截图上传为 Jira 附件并内嵌到本条 comment，另附可复现测试流程）。</li></ul>
<p><strong>关联</strong>：<a href="https://github.com/188867052/quant-hub/pull/N">PR #N</a>（Merged）；merge commit <code>&lt;sha&gt;</code>。</p>
<p><strong>附注</strong>：（可选）补充说明，例如描述恢复、遗留事项。</p>
```

### issue 状态流转（Agent 必须按进度更新，参考 `jira/instruction.md` 0.1 / 0.2）

工作流顺序：`Draft`(121) → `To Do`(8) → `In Progress`(9) → `Done`(122) → `Close`(123)。**这是硬性要求，不要忘记更新状态**：

- **一开始处理 issue（动手改代码）就立刻把 `ColumnId` 改成 `In Progress`(9)**；`To Do` 只表示已排期未开工。
- **部署完成、`/api/health` 返回 ok 且线上校验（含 test evidence）通过后，把 `ColumnId` 改成 `Done`(122)**，同时按上述格式追加收尾 comment。
- **不要自己改成 `Close`(123)**：`Close` 只能由人工验收通过后关闭（参考 `jira/instruction.md` 0.1）。
- **每次变更 issue 状态都必须同时追加一条 comment 说明状态变更原因与当前处理策略**，评论作者必须为 Agent（`AuthorId=9` / `agent@sso.com`）；不要只改状态不留记录。
- 状态更新可用 `PUT /api/issues/<IssueId>`（带完整字段快照，避免覆盖丢失）或直接写服务端 SQLite（本项目约定）；`IssueHistories` 会记录流转。

**commit title 与可点击链接**：提交的 title 必须带 `QUANT-N`（N 即上面的 Number），格式为 `<type>: QUANT-N <描述>`，例如 `fix: QUANT-5 迁移 Jira 看板`。Release 记录页的「提交说明」列用正则扫描整个标题、把 `QUANT-N` 渲染成 Jira 链接（历史 `SSO-N` 也识别，统一指向 QUANT 项目），因此 type 前缀不影响链接识别。Jira Lite 新版详情页按 issue key 定位（`/p/issues/QUANT-N`），`frontend/src/lib/jira.ts` 直接按 key 生成链接，**新建 issue 无需登记映射、无需改 jira.ts**；只有迁出 QUANT 的历史编号（SSO-1/SSO-2）在 `MIGRATED_OUT_NUMBERS` 中保留为纯文本避免死链。链接规则变更时同步更新 `lib/jira.test.ts`。

---

## 1. 项目概览

QuantHub 数据平台：面向量化研究的数据产品网站 MVP。React 前端 + ASP.NET Core Web API + SQL Server。当前行情为模拟样本，不作为投资依据。

- 线上地址：`http://122.51.32.81:8080`（HTTP，systemd 服务 `qdcdata`）
- 本仓库路径：`D:\repos\quant`

## 2. 技术栈

| 层 | 技术 |
|---|---|
| 后端 | .NET 10 / ASP.NET Core Web API / EF Core / SQL Server |
| 前端 | React + Vite + TypeScript（`.ts/.tsx`）+ React Router 7 + TanStack Query |
| 数据库 | SQL Server（本地与线上统一），连接串由 `ConnectionStrings__Default` 配置 |
| 测试 | 后端 xUnit；前端 Vitest + Testing Library |
| 部署 | `deploy/deploy.ps1`（PowerShell）/ `deploy/deploy.sh`（Git Bash）via SSH/SCP |

---

## 9. AI 提交前检查清单

- [ ] 表结构变更已同步到 `Tables/*.sql`（唯一来源）
- [ ] rename / delete 列已写 `once/` 脚本，且未修改已执行脚本
- [ ] 新增脚本已加入对应 `_Order.txt`
- [ ] 前端使用 TS/TSX，无手写 `useAdminList`
- [ ] `dotnet test` / `npm test` / `npm run typecheck` / `npm run build` 全通过
- [ ] **涉及 UI 的改动已执行自动 UI 测试，截图已上传为 Agent Pilot 附件并在 Jira comment 内嵌显示（不能只写路径），另附测试流程**（见 `instruction-testing.md` 第 3 节）
- [ ] 数据库与脚本零漂移（列、索引一致）
- [ ] 本次改动已同步到 Jira 看板 QUANT（`http://122.51.32.81:8082/p/QUANT/board`）创建/复用 issue；开工已置 `In Progress`，部署校验通过后已置 `Done`(122) 并追加格式化 comment（附 test evidence），未反复改 description，未自置 `Close`(123)

## 评论身份标记（AP-131）

- 任何 agent（AI 助手，如 TRAE、Work Buddy、Cursor 等）在 issue 下追加 comment 时，**正文开头必须标注自身身份**，格式为方括号标记，例如 `[TRAE]`、`[Work Buddy]`；可与状态说明写在一起：`[TRAE] 状态：To Do → In Progress…`。
- 同一个 agent 在同一 issue 的后续 comment 保持同一身份标记；人工账号写入的 comment 不需要标记。
- 目的：多个 AI 助手并行处理时，人能一眼看出每条 comment 由谁产出，便于回溯。
