/**
 * QUANT-25 自动 UI 端到端测试（Chrome + CDP，无需额外 npm 依赖）。
 *
 * 运行：npm run test:e2e
 * 环境变量：E2E_BASE / E2E_SSO / E2E_EMAIL / E2E_PASSWORD / E2E_EVIDENCE_DIR / E2E_CHROME
 * 覆盖：首页点击登录直达 SSO → 旧 /login 书签直达 SSO → SSO 回调建立登录态 → 全局登出回首页。
 * 关键步骤截图保存在 artifacts/ui-evidence/QUANT-25/（不提交 git）。
 */
import { spawn } from "node:child_process";
import { mkdirSync, writeFileSync, existsSync } from "node:fs";
import { tmpdir } from "node:os";
import { join, resolve } from "node:path";
import { fileURLToPath } from "node:url";

const HERE = fileURLToPath(new URL(".", import.meta.url));
const REPO_ROOT = resolve(HERE, "../..");
const BASE = (process.env.E2E_BASE ?? "https://117.62.207.234:8480").replace(/\/$/, "");
const SSO = (process.env.E2E_SSO ?? "https://117.62.207.234:8483").replace(/\/$/, "");
const EMAIL = process.env.E2E_EMAIL ?? "agent@sso.com";
const PASSWORD = process.env.E2E_PASSWORD ?? "123";
const EVIDENCE_DIR = process.env.E2E_EVIDENCE_DIR ?? join(REPO_ROOT, "artifacts/ui-evidence/QUANT-25");

const CHROME_CANDIDATES = [
  process.env.E2E_CHROME,
  "C:/Program Files/Google/Chrome/Application/chrome.exe",
  "C:/Program Files (x86)/Google/Chrome/Application/chrome.exe",
  "/usr/bin/google-chrome",
  "/usr/bin/chromium"
].filter(Boolean);
const chromePath = CHROME_CANDIDATES.find((candidate) => existsSync(candidate));
if (!chromePath) throw new Error("未找到 Chrome，请设置 E2E_CHROME");

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
const assert = (condition, message) => { if (!condition) throw new Error(message); };
const record = (name, detail) => console.log(`[PASS] ${name}: ${detail}`);

async function jsonGet(url) {
  const res = await fetch(url);
  assert(res.ok, `${url} 返回 ${res.status}`);
  return res.json();
}

async function waitForCdp(port) {
  for (let i = 0; i < 40; i++) {
    try {
      await jsonGet(`http://127.0.0.1:${port}/json/version`);
      return;
    } catch {
      await sleep(250);
    }
  }
  throw new Error("Chrome CDP 端口未就绪");
}

class Cdp {
  constructor(ws) {
    this.ws = ws;
    this.id = 0;
    this.pending = new Map();
    ws.addEventListener("message", (event) => {
      const msg = JSON.parse(event.data);
      if (msg.id && this.pending.has(msg.id)) {
        this.pending.get(msg.id)(msg);
        this.pending.delete(msg.id);
      }
    });
  }
  static async connect(port) {
    const targets = await jsonGet(`http://127.0.0.1:${port}/json`);
    const page = targets.find((t) => t.type === "page");
    assert(page, "未找到 Chrome page target");
    const ws = new WebSocket(page.webSocketDebuggerUrl);
    await new Promise((resolveReady, rejectReady) => {
      ws.addEventListener("open", resolveReady, { once: true });
      ws.addEventListener("error", rejectReady, { once: true });
    });
    const cdp = new Cdp(ws);
    await cdp.send("Page.enable");
    await cdp.send("Runtime.enable");
    return cdp;
  }
  send(method, params = {}) {
    const id = ++this.id;
    return new Promise((resolveSend) => {
      this.pending.set(id, resolveSend);
      this.ws.send(JSON.stringify({ id, method, params }));
    });
  }
  async eval(expression) {
    const res = await this.send("Runtime.evaluate", { expression, awaitPromise: true, returnByValue: true });
    if (res.result?.exceptionDetails) throw new Error(`页面脚本异常：${JSON.stringify(res.result.exceptionDetails)}`);
    return res.result?.result?.value;
  }
  async waitFor(expression, label, timeoutMs = 20000) {
    const deadline = Date.now() + timeoutMs;
    while (Date.now() < deadline) {
      try { if (await this.eval(expression)) return; } catch { /* 页面切换中 */ }
      await sleep(250);
    }
    throw new Error(`等待超时：${label}`);
  }
  async navigate(url) {
    await this.send("Page.navigate", { url });
    await sleep(700);
  }
  async screenshot(name) {
    mkdirSync(EVIDENCE_DIR, { recursive: true });
    const shot = await this.send("Page.captureScreenshot", { format: "png", captureBeyondViewport: false });
    const path = join(EVIDENCE_DIR, name);
    writeFileSync(path, Buffer.from(shot.result.data, "base64"));
    return path;
  }
  close() { this.ws.close(); }
}

async function main() {
  const port = 9600 + Math.floor(Math.random() * 400);
  const profileDir = join(tmpdir(), `quant-e2e-${Date.now()}-${port}`);
  const chrome = spawn(chromePath, [
    "--headless=new", "--disable-gpu", "--no-sandbox", "--hide-scrollbars",
    "--window-size=1440,900", `--remote-debugging-port=${port}`,
    `--user-data-dir=${profileDir}`, "about:blank"
  ], { stdio: "ignore" });

  let cdp;
  try {
    await waitForCdp(port);
    cdp = await Cdp.connect(port);

    // 1) 首页点击「登录」应直达 SSO 站点，不经过本站登录表单
    await cdp.navigate(`${BASE}/`);
    await cdp.waitFor("document.querySelector('button.nav-login[aria-label=\"登录\"]') !== null", "首页登录按钮");
    const shotHome = await cdp.screenshot("home-login-button.png");
    await cdp.eval("document.querySelector('button.nav-login[aria-label=\"登录\"]').click()");
    await cdp.waitFor(`location.origin === ${JSON.stringify(SSO)} && location.pathname === '/login'`, "直达 SSO 登录页");
    await cdp.waitFor("document.querySelector('.sso-form, .sso-confirm') !== null", "SSO 登录页渲染完成");
    const ssoParams = await cdp.eval(`(() => {
      const q = new URLSearchParams(location.search);
      return { clientId: q.get('clientId'), redirectUri: q.get('redirectUri'), state: q.get('state'), next: q.get('next') };
    })()`);
    assert(ssoParams.clientId === "quant", `clientId 不为 quant：${JSON.stringify(ssoParams)}`);
    assert(ssoParams.redirectUri === `${BASE}/api/auth/sso/callback`, `redirectUri 错误：${JSON.stringify(ssoParams)}`);
    assert(ssoParams.state, "缺少 state");
    const shotSso = await cdp.screenshot("sso-login.png");
    record("首页点击登录直达 SSO", `${SSO}/login?clientId=${ssoParams.clientId}，state=${ssoParams.state}，截图 ${shotHome} / ${shotSso}`);

    // 2) 旧书签 /login?next=... 也应直接跳转 SSO，并保留 next
    await cdp.navigate(`${BASE}/login?next=%2Fadmin%2Fsync`);
    await cdp.waitFor(`location.origin === ${JSON.stringify(SSO)} && location.pathname === '/login'`, "旧 /login 转跳 SSO");
    const oldNext = await cdp.eval("new URLSearchParams(location.search).get('next')");
    assert(oldNext === "/admin/sync", `旧书签 next 丢失：${oldNext}`);
    record("旧 /login 书签兼容", `已带 next=${oldNext} 直达 SSO，未展示本站登录表单`);

    // 3) SSO 登录 → 回调 QuantHub → 进入受保护页面
    const login = await fetch(`${SSO}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        email: EMAIL, password: PASSWORD, clientId: "quant",
        redirectUri: `${BASE}/api/auth/sso/callback`, state: "e2e-quant-25", next: "/admin/sync"
      })
    }).then((r) => r.json());
    assert(login.redirectUrl, "SSO 登录未返回 redirectUrl");
    const ticket = new URL(login.redirectUrl).searchParams.get("ticket");
    assert(ticket, "SSO 登录未返回 ticket");
    await cdp.navigate(`${BASE}/api/auth/sso/callback?ticket=${encodeURIComponent(ticket)}&state=e2e-quant-25&next=%2Fadmin%2Fsync`);
    await cdp.waitFor("!!localStorage.getItem('qf_token')", "SSO 回调建立 QuantHub 登录态");
    await cdp.waitFor("location.pathname === '/admin/sync'", "回跳到 next 指定页面");
    const shotAdmin = await cdp.screenshot("admin-sync.png");
    record("SSO 回调登录", `账号 ${EMAIL} 成功登录并回跳 /admin/sync，截图 ${shotAdmin}`);

    // 4) 未登录访问受保护页面直接跳 SSO
    await cdp.eval("localStorage.removeItem('qf_token'); localStorage.removeItem('qf_email')");
    await cdp.navigate(`${BASE}/admin/sync`);
    await cdp.waitFor(`location.origin === ${JSON.stringify(SSO)} && location.pathname === '/login'`, "受保护路由守卫直达 SSO");
    record("未登录守卫直达 SSO", "访问 /admin/sync 直接跳转 SSO，未出现本站登录页");

    // 5) 退出登录回到首页（ticket 一次性，需重新签发）
    const relogin = await fetch(`${SSO}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        email: EMAIL, password: PASSWORD, clientId: "quant",
        redirectUri: `${BASE}/api/auth/sso/callback`, state: "e2e-quant-25-logout", next: "/"
      })
    }).then((r) => r.json());
    assert(relogin.redirectUrl, "SSO 重新登录未返回 redirectUrl");
    const freshTicket = new URL(relogin.redirectUrl).searchParams.get("ticket");
    await cdp.navigate(`${BASE}/api/auth/sso/callback?ticket=${encodeURIComponent(freshTicket)}&state=e2e-quant-25-logout&next=%2F`);
    await cdp.waitFor("!!localStorage.getItem('qf_token')", "重新建立登录态");
    await cdp.navigate(`${SSO}/logout?returnUrl=${encodeURIComponent(`${BASE}/`)}`);
    // SSO 的 safeReturnUrl 只保留已登记站点的 pathname，因此退出后落在 SSO 站点；
    // 同时通过 iframe 通知 QuantHub 的 /sso/logout 清除本站 localStorage。
    await cdp.waitFor(`location.origin === ${JSON.stringify(SSO)}`, "SSO 全局登出完成");
    await cdp.navigate(`${BASE}/`);
    await cdp.waitFor("!localStorage.getItem('qf_token')", "退出后本站登录态已清");
    await cdp.waitFor("document.querySelector('button.nav-login[aria-label=\"登录\"]') !== null", "退出后恢复登录入口");
    const shotLogout = await cdp.screenshot("logout-home.png");
    record("SSO 全局登出", `退出后 QuantHub 登录态已清、顶栏恢复 SSO 登录入口，截图 ${shotLogout}`);

    // 6) 从 QuantHub 页面点击「退出登录」按钮，必须撤销 SSO 会话且不出现二次确认页
    const quantLoginUrl = `${SSO}/login?clientId=quant&redirectUri=${encodeURIComponent(`${BASE}/api/auth/sso/callback`)}&state=e2e-quant18-ui-logout&next=%2F`;
    await cdp.navigate(quantLoginUrl);
    await cdp.waitFor(`location.origin === ${JSON.stringify(SSO)} && location.pathname === '/login'`, "打开 SSO 登录页");
    const loginResult = await cdp.eval(`fetch('/api/auth/login', {
      method: 'POST', credentials: 'include', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: ${JSON.stringify(EMAIL)}, password: ${JSON.stringify(PASSWORD)} })
    }).then((r) => r.json())`);
    assert(loginResult, "SSO 登录接口未返回结果");
    await cdp.navigate(quantLoginUrl);
    await cdp.waitFor("document.querySelector('.sso-confirm') !== null", "SSO 会话已建立并显示二次确认页");
    await cdp.eval("document.querySelector('.sso-confirm .sso-button').click()");
    await cdp.waitFor("!!localStorage.getItem('qf_token')", "经 SSO 二次确认登录 QuantHub");
    await cdp.waitFor("document.querySelector('button.account-menu-trigger') !== null", "账户菜单入口");
    await cdp.eval("document.querySelector('button.account-menu-trigger').click()");
    await cdp.waitFor("document.querySelector('button.account-menu-signout') !== null", "退出登录菜单项");
    const shotBeforeUiLogout = await cdp.screenshot("quant18-before-ui-logout.png");
    await cdp.eval("document.querySelector('button.account-menu-signout').click()");
    // SSO /logout 的 safeReturnUrl 只保留 pathname，因此会落到 SSO 站点；
    // 会话已撤销时 SSO 首页随即重定向到 /login，重新进入 QuantHub 时应展示登录表单而非二次确认页。
    await cdp.waitFor(`location.origin === ${JSON.stringify(SSO)} && location.pathname === '/login'`, "UI 退出后回到 SSO 登录页");
    const uiLogoutSession = await cdp.eval("fetch('/api/auth/session').then((r) => r.json())");
    assert(uiLogoutSession.authenticated === false, "从 QuantHub UI 退出后 SSO 会话仍有效");
    // QH-36: 退出后落到 SSO 登录页时必须带 quant 的 clientId/redirectUri，重新登录直接回 QuantHub
    const qh36LogoutPage = await cdp.eval(`(() => ({
      pathname: location.pathname,
      clientId: new URLSearchParams(location.search).get('clientId'),
      redirectUri: new URLSearchParams(location.search).get('redirectUri')
    }))()`);
    assert(qh36LogoutPage.pathname === "/login" && qh36LogoutPage.clientId === "quant"
      && qh36LogoutPage.redirectUri?.includes("/api/auth/sso/callback"),
      `QH-36 退出后 SSO 登录页未携带 quant 目标：${JSON.stringify(qh36LogoutPage)}`);
    await cdp.waitFor("document.querySelector('.sso-form input[type=\"email\"]') !== null", "SSO 登录表单输入");
    await cdp.eval(`(() => {
      const set = (el, value) => {
        const setter = Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, 'value').set;
        setter.call(el, value);
        el.dispatchEvent(new Event('input', { bubbles: true }));
      };
      set(document.querySelector('.sso-form input[type="email"]'), ${JSON.stringify(EMAIL)});
      set(document.querySelector('.sso-form input[type="password"]'), ${JSON.stringify(PASSWORD)});
      document.querySelector('.sso-form .sso-button').click();
    })()`);
    await cdp.waitFor(`location.origin === ${JSON.stringify(BASE)} && !!localStorage.getItem('qf_token')`, "QH-36 重新登录直接返回 QuantHub", 15000);
    const shotQh36 = await cdp.screenshot("qh36-logout-relogin-direct.png");
    record("QH-36 从 QuantHub 退出后重新登录直接跳回",
      `退出后 SSO 登录页携带 clientId=quant 与 QuantHub 回跳地址，输入账号密码后直接回到 ${BASE} 且 qf_token 建立，未出现「选择要进入的系统」，截图 ${shotQh36}`);
    // 再次退出，恢复未登录态供后续用例校验
    await cdp.waitFor("document.querySelector('button.account-menu-trigger') !== null", "账户菜单入口");
    await cdp.eval("document.querySelector('button.account-menu-trigger').click()");
    await cdp.waitFor("document.querySelector('button.account-menu-signout') !== null", "退出登录菜单项");
    await cdp.eval("document.querySelector('button.account-menu-signout').click()");
    await cdp.waitFor(`location.origin === ${JSON.stringify(SSO)} && location.pathname === '/login' && new URLSearchParams(location.search).get('clientId') === 'quant'`, "QH-36 二次退出回到 SSO 登录页");
    await cdp.navigate(`${BASE}/login`);
    await cdp.waitFor(`location.origin === ${JSON.stringify(SSO)} && location.pathname === '/login' && new URLSearchParams(location.search).get('clientId') === 'quant'`, "退出后再进入 QuantHub 登录页");
    await cdp.waitFor("document.querySelector('.sso-form') !== null", "SSO 登录表单渲染完成");
    assert(await cdp.eval("document.querySelector('.sso-confirm') === null"), "从 QuantHub UI 退出后仍显示「检测到你已登录 SSO」二次确认页");
    const shotUiLogout = await cdp.screenshot("quant18-ui-logout-no-confirm.png");
    await cdp.navigate(`${BASE}/`);
    await cdp.waitFor("!localStorage.getItem('qf_token')", "UI 退出后 QuantHub 登录态已清");
    record("QuantHub UI 退出登录不出现 SSO 二次确认",
      `点击账户菜单「退出登录」后 SSO session authenticated=false、再次进入 QuantHub 无二次确认，截图 ${shotBeforeUiLogout} / ${shotUiLogout}`);

    // 7) QH-37: 单点登录未指定 next 时默认回 QuantHub 首页，而不是 /account
    const qh37LoginUrl = `${SSO}/login?clientId=quant&redirectUri=${encodeURIComponent(`${BASE}/api/auth/sso/callback`)}&state=qh37-default-home`;
    await cdp.navigate(qh37LoginUrl);
    await cdp.waitFor("document.querySelector('.sso-form input[type=\"email\"]') !== null", "QH-37 SSO 登录表单");
    await cdp.eval(`(() => {
      const set = (el, value) => {
        const setter = Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, 'value').set;
        setter.call(el, value);
        el.dispatchEvent(new Event('input', { bubbles: true }));
      };
      set(document.querySelector('.sso-form input[type="email"]'), ${JSON.stringify(EMAIL)});
      set(document.querySelector('.sso-form input[type="password"]'), ${JSON.stringify(PASSWORD)});
      document.querySelector('.sso-form .sso-button').click();
    })()`);
    await cdp.waitFor(`location.origin === ${JSON.stringify(BASE)} && !!localStorage.getItem('qf_token')`, "QH-37 登录回跳 QuantHub");
    const qh37Path = await cdp.eval("location.pathname");
    assert(qh37Path === "/", `QH-37 未指定 next 时应回首页，实际 ${qh37Path}`);
    const shotQh37 = await cdp.screenshot("qh37-default-home.png");
    record("QH-37 单点登录未指定跳转页时回首页", `SSO 登录未带 next 时直接回 QuantHub 首页（pathname=/，非 /account），截图 ${shotQh37}`);
  } finally {
    cdp?.close();
    chrome.kill();
  }
}

main().catch((error) => {
  console.error(`[FAIL] ${error.message}`);
  process.exit(1);
});
