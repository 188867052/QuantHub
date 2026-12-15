# QuantFold Data Platform

一个面向量化研究的数据产品网站 MVP，包含 React 前端、ASP.NET Core Web API 和 SQLite 数据库。视觉与信息架构参考了数据目录类产品，但使用独立品牌、文案和页面素材。

> 当前行情数据是用于展示结构和 API 工作流的模拟样本，不是真实行情，也不应作为投资依据。项目不包含真实数据源授权、在线支付、邮件验证或生产级账户管理。

## 项目结构

```text
backend/api/            ASP.NET Core 10 Web API、EF Core 数据访问
database/migrations/    SQLite / SQL Server 的版本化 SQL 脚本
frontend/               React、Vite、响应式网站
```

## 功能

- 首页、数据目录搜索与市场筛选、数据集详情和字段字典
- JSON/CSV 行情样本查询与 CSV 下载
- API 接入文档、研究指南、方案介绍
- 邮箱注册和登录，PBKDF2 密码哈希，JWT 访问令牌
- 启动时执行版本化 SQL 建表脚本与可重复运行的演示数据初始化脚本
- Vite 本地开发服务器代理 API 请求

## 本地运行

需要 .NET 10 SDK 和 Node.js 20.19+（或 22.12+）。本地开发与云端演示统一使用 SQLite，默认数据库文件 `qdcdata.db` 位于启动目录，并已通过 `.gitignore` 排除，不会提交到仓库。

打开两个 PowerShell 终端，并在两个终端中先进入项目目录：

```powershell
Set-Location D:\repos\quant
```

第一个终端启动 API：

```powershell
dotnet run --project .\backend\api\api.csproj
```

第二个终端启动 React 开发服务器：

```powershell
Set-Location .\frontend
npm install
npm run dev
```

浏览器打开 `http://localhost:5173`。Vite 会将 `/api` 请求代理到 `http://localhost:5081`。首次启动 API 时，会按 `database/migrations/sqlite/once` 创建表，再运行 `database/migrations/sqlite/init` 初始化样本。

## 数据库脚本

- `database/migrations/<provider>/once/`：只执行一次的有序 SQL 脚本。运行结果记录在 `QdcDataScriptLog` 表中；表结构变更请新增脚本文件，不要改写已执行的脚本。
- `database/migrations/<provider>/init/`：每次 API 启动/发布都会执行，用于初始化或同步演示数据。每个数据表单独维护脚本，并保证内容可重复运行（upsert/幂等）。
- 当前 `provider` 为 `sqlite`；另提供 `sqlserver` 脚本。每个 provider 目录都按“每张表一个 SQL 文件”组织，执行顺序按文件名排序。
- 发布应用会自动执行尚未记录的一次性脚本和所有初始化脚本；脚本失败时 API 启动失败并显示数据库错误，不会静默跳过。

## API 示例

列出数据集：

```http
GET /api/datasets?q=日线&market=A%20股
```

查询行情记录：

```http
GET /api/datasets/cn-daily/records?symbol=600519.SH&from=2025-12-08&to=2025-12-12
```

导出 CSV：

```http
GET /api/datasets/cn-daily/records?format=csv&limit=100
```

认证端点：`POST /api/auth/register` 和 `POST /api/auth/login`。注册密码要求至少 10 个字符。认证成功后返回有效期 8 小时的 JWT。

## 部署到腾讯云 Linux 主机

Windows 上需安装 Node.js 20.19+/22.12+、.NET 10 SDK 和 OpenSSH Client，并确认服务器 ED25519 主机密钥已验证并加入 `known_hosts`。然后在仓库根目录运行：

```powershell
.\deploy\deploy.ps1
```

如果 PowerShell 执行策略阻止脚本，可仅对这次运行使用进程级策略，不会更改系统设置：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\deploy\deploy.ps1
```

脚本会构建 React、发布 Linux x64 自包含 API、通过 SCP 上传，并在腾讯云主机配置 `qdcdata` systemd 服务和持久化 SQLite 数据库。SSH 密码由 OpenSSH 交互询问，不保存在脚本中；推荐配置 SSH 公钥登录。

默认访问地址为 `http://122.51.32.81:8080`。请在腾讯云安全组中允许公网入站 TCP 8080。服务器上的 SQLite 数据文件为 `/var/lib/qdcdata/qdcdata.db`；JWT 密钥在首次部署时于服务器生成并保存在 `/etc/qdcdata/qdcdata.env`。该服务器当前内存不足以运行 SQL Server on Linux，因此这里仅使用 SQLite 进行轻量演示部署。

Swagger UI 地址为 `http://122.51.32.81:8080/swagger`，OpenAPI JSON 地址为 `http://122.51.32.81:8080/swagger/v1/swagger.json`。

当前示例站点只启用 HTTP，没有 TLS。配置域名和 HTTPS 之前，不要在登录/注册页面输入真实或重复使用的密码。

## 配置与上线注意事项

- 生产环境通过 systemd 设置 `Database__Provider=Sqlite`，数据库文件存放在 `/var/lib/qdcdata/qdcdata.db`；本地开发同样使用 SQLite。切勿将演示 SQLite 方案视作高并发生产数据库。
- `appsettings.Development.json` 中的 JWT key 仅供本地开发使用；生产环境通过环境变量或密钥管理系统设置至少 32 字节的 `Jwt__Key`。
- 登录令牌目前保存在浏览器 `localStorage`；上线前应评估改用安全的 HttpOnly Cookie、限流、邮箱验证、密码重置和账户审计。
- 样本记录为静态模拟数据。接入市场数据前，确认授权、数据口径、复权策略和更新 SLA。
- 方案页面中的套餐价格仅用于演示，不含支付处理或后台权限分配。
