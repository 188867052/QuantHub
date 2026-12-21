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
