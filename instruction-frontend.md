# 前端设计约定

> QuantFold React 前端的组件、状态管理、路由与页面约定。从根目录 `instruction.md` 拆分，修改 `frontend/` 下代码前必须完整阅读本文。
> 返回[指令索引](./instruction.md)。

## 1. 基础约定

- **TypeScript / TSX**：全部源码使用 `.ts/.tsx`，入口 `src/main.tsx`，`npm run typecheck` 零错误。
- **TanStack Query**：服务端状态统一用 TanStack Query 管理，不要用手写 `useAdminList`。
- **代码精简 / 组件化**：重复逻辑抽组件或 hooks；合理使用 `memo` 优化重渲染。
- **懒加载**：`HomePage` / `LoginPage` 等非首屏页面用 `React.lazy` 分包；持续关注包体积。
- **日期处理**：统一使用项目既有方案，不要混用多套日期库。

## 2. 路由与鉴权

- 管理后台（`/admin/*`）与会员中心（`/orders`、`/my-data`、`/account`）为受保护路由，统一由 `src/components/require-auth.tsx` 守卫。
- 未登录访问受保护路由时跳转到 `/login?next=<原始路径和查询参数>`；登录成功后由 `LoginPage` 回跳。
- `next` 只接受站内绝对路径，且不能以 `//` 开头，避免开放重定向。
- 已登录但无模块权限时保留页面上的 `AdminPermissionNotice` 提示，不跳转到登录页。

## 3. 页面约定

- 管理后台筛选快捷按钮（如 `/admin/sync` 的 Tushare / 理杏仁）应保持与数据监控页一致。
- 慢请求 Top 10（`/admin/performance`）表格需包含"参数"列。
