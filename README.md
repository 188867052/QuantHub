# QuantFold Data Platform

一个面向量化研究的数据产品网站 MVP，包含 React 前端、ASP.NET Core Web API 和 SQL Server 数据库。视觉与信息架构参考了数据目录类产品，但使用独立品牌、文案和页面素材。

> 当前行情数据是用于展示结构和 API 工作流的模拟样本，不是真实行情，也不应作为投资依据。项目不包含真实数据源授权、在线支付、邮件验证或生产级账户管理。

## 项目结构

```text
backend/QdcData.Api/    ASP.NET Core 10 Web API、EF Core、SQL Server
frontend/               React、Vite、响应式网站
```

## 功能

- 首页、数据目录搜索与市场筛选、数据集详情和字段字典
- JSON/CSV 行情样本查询与 CSV 下载
- API 接入文档、研究指南、方案介绍
- 邮箱注册和登录，PBKDF2 密码哈希，JWT 访问令牌
- EF Core 启动时创建 MSSQL 表并写入演示数据
- Vite 本地开发服务器代理 API 请求

## 本地运行

需要 .NET 10 SDK、Node.js 20.19+（或 22.12+）和一个可连接的 SQL Server。开发环境默认使用本机默认实例 `localhost` 的 Windows 集成认证，数据库名为 `QdcData`。如果你的 SQL Server 地址、认证方式或端口不同，设置 `ConnectionStrings__Default` 环境变量。

先确认默认 SQL Server 实例已启动且当前 Windows 用户有创建数据库的权限。打开两个 PowerShell 终端，并在两个终端中先进入项目目录：

```powershell
Set-Location D:\repos\QdcDataPlatform
```

第一个终端启动 API：

```powershell
dotnet run --project .\backend\QdcData.Api\QdcData.Api.csproj
```

第二个终端启动 React 开发服务器：

```powershell
Set-Location .\frontend
npm install
npm run dev
```

浏览器打开 `http://localhost:5173`。Vite 会将 `/api` 请求代理到 `http://localhost:5081`。首次启动 API 时，EF Core 会在 SQL Server 中创建数据库和演示表。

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

- `appsettings.Development.json` 中的连接密码和 JWT key 仅供本地开发使用；生产环境通过环境变量或密钥管理系统设置 `ConnectionStrings__Default` 和至少 32 字节的 `Jwt__Key`。
- 本次轻量云主机演示部署通过 systemd 设置 `Database__Provider=Sqlite`，数据库文件存放在 `/var/lib/qdcdata/qdcdata.db`；本地开发默认仍使用 MSSQL。切勿将演示 SQLite 方案视作高并发生产数据库。
- API 在首次启动时使用 EF Core `EnsureCreated` 建表和写入样本。生产升级应改用 EF Core migrations，并按环境部署数据库变更。
- 登录令牌目前保存在浏览器 `localStorage`；上线前应评估改用安全的 HttpOnly Cookie、限流、邮箱验证、密码重置和账户审计。
- 样本记录为静态模拟数据。接入市场数据前，确认授权、数据口径、复权策略和更新 SLA。
- 方案页面仅作展示，不含支付处理或后台权限分配。
