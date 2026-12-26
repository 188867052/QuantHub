# 部署约定

> QuantHub 发布流程与前置检查。从根目录 `instruction.md` 拆分，部署前必须完整阅读本文。
> 返回[指令索引](./instruction.md)。

## 1. 发布方式

- 命令：`.\deploy\deploy.ps1`（PowerShell）或 `DEPLOY_PASS='<pwd>' bash ./deploy/deploy.sh`（Git Bash / CI）。
- 目标：`root@117.62.207.234`（后端监听 8080，公网入口 `https://117.62.207.234:8480`），SSH 密码交互输入或环境变量传入（不写入仓库）。
- 部署会构建 React、发布 Linux x64 自包含 API、SCP 上传、配置 systemd `qdcdata` 与 SQL Server 连接串（`Database__Provider=SqlServer`、`ConnectionStrings__Default`）。
- 部署前先跑通[测试约定](./instruction-testing.md)第 1 节的全部测试。
