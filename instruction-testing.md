# 测试约定

> QuantFold 改动后的必跑校验与测试覆盖要求。从根目录 `instruction.md` 拆分，提交前必须完整阅读本文。
> 返回[指令索引](./instruction.md)。

## 1. 改动后必须通过

| 命令 | 作用 |
|---|---|
| `dotnet test .\backend\tests\api.tests\api.tests.csproj` | 后端 xUnit（限流、schema、AutoMapper、枚举契约等） |
| `cd frontend && npm test` | 前端 Vitest + Testing Library |
| `cd frontend && npm run typecheck` | TypeScript 类型检查（零错误） |
| `cd frontend && npm run build` | 生产构建（验证打包 / 懒加载） |

## 2. 新增逻辑的覆盖要求

- 新增 schema 迁移逻辑必须补 `SchemaSynchronizerTests` 覆盖（补列、建索引、删索引、autoindex、幂等、真实脚本零漂移）。
- 新增或修改路由守卫、鉴权跳转时，需覆盖未登录跳转（含原地址参数）与已登录正常渲染两种路径。

## 3. 自动 UI 测试与 Test Evidence（强制）

**适用范围**：任何涉及前端、页面、交互、路由、样式或登录 / SSO 跳转的改动（包括仅改配置但影响界面的情况）。禁止只靠手动点击或肉眼检查代替自动化 UI 测试。

**自动 UI 测试要求**：
- 必须使用浏览器自动化编写并运行可重复的端到端用例（`frontend/e2e/` + `npm run test:e2e`），覆盖本次改动的关键路径与相关回归路径。
- 必须在**部署后针对线上地址**执行；本地通过不能替代线上复测。
- 同时运行第 1 节四种必跑命令，并把命令与通过结果记入 Jira comment。

**Test Evidence（必须随 Jira comment 提交，截图必须直接上传到 Agent Pilot 并在 comment 中显示）**：
1. **截图（必选）**：自动 UI 测试在关键步骤生成 PNG 截图，保存到 `artifacts/ui-evidence/<ISSUE-KEY>/`（如 `artifacts/ui-evidence/QUANT-28/admin-tokens-title.png`）；**必须将本次线上版本的真实渲染截图上传为 Agent Pilot（Jira Lite）附件，并在收尾 comment 中用 `<img src="/api/attachments/<附件ID>/download" alt="...">` 直接嵌图展示**。仅在 comment 里写本地文件路径不算完成 evidence，禁止以此置 `Done`。截图不提交 git（已在 `.gitignore`），本地留存用于上传。
2. **测试流程**：可复现的步骤化记录，至少包含测试地址、测试账号、逐步操作、每步预期与实际结果、执行命令、通过 / 失败结论。

**与顺序铁律的衔接**：自动 UI 测试未通过、或 Jira comment 未附内嵌截图 evidence 时，**禁止**将 issue 置为 `Done`，也禁止写「线上校验通过」；修复后必须重跑并补充证据。
