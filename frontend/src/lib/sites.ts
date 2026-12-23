// 可通过 SSO 登录的站点清单（前端固定，跟随部署发布）。
// 线上 SSO 配置里 workspace 的地址是 localhost，公网不可用，故不列入；
// 站点增减时改这里即可，无需运行时依赖 SSO 服务。

export interface SsoSite {
  id: string;
  name: string;
  description: string;
  url: string;
}

export const SSO_SITES: SsoSite[] = [
  { id: "quant", name: "QuantFold", description: "量化数据平台", url: "/" },
  { id: "jira", name: "Agent Pilot", description: "任务与变更看板", url: "http://122.51.32.81:8082/" },
  { id: "sso", name: "SSO", description: "统一身份认证", url: "http://122.51.32.81:8083/" }
];
