/**
 * QUANT-26 自动 UI 端到端测试（Chrome + CDP，无需额外 npm 依赖）。
 *
 * 运行：npm run test:e2e
 * 环境变量：E2E_BASE / E2E_SSO / E2E_EMAIL / E2E_PASSWORD / E2E_EVIDENCE_DIR / E2E_CHROME
 * 覆盖：SSO 登录 → 提交试用申请 → 会员中心「我的账户」展示申请状态且不再显示「申请试用」链接。
 * 关键步骤截图保存在 artifacts/ui-evidence/QUANT-26/（不提交 git）。
 * 说明：测试会为 E2E 邮箱写入一条 Purpose 含 "QUANT-26 E2E" 的申请，验证后需在服务端清理。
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
const EVIDENCE_DIR = process.env.E2E_EVIDENCE_DIR ?? join(REPO_ROOT, "artifacts/ui-evidence/QUANT-26");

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
  const profileDir = join(tmpdir(), `quant-e2e-26-${Date.now()}-${port}`);
  const chrome = spawn(chromePath, [
    "--headless=new", "--disable-gpu", "--no-sandbox", "--hide-scrollbars",
    "--window-size=1440,900", `--remote-debugging-port=${port}`,
    `--user-data-dir=${profileDir}`, "about:blank"
  ], { stdio: "ignore" });

  let cdp;
  try {
    await waitForCdp(port);
    cdp = await Cdp.connect(port);

    // 1) SSO 登录建立 QuantHub 登录态
    const login = await fetch(`${SSO}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        email: EMAIL, password: PASSWORD, clientId: "quant",
        redirectUri: `${BASE}/api/auth/sso/callback`, state: "e2e-quant-26", next: "/account"
      })
    }).then((r) => r.json());
    assert(login.redirectUrl, "SSO 登录未返回 redirectUrl");
    const ticket = new URL(login.redirectUrl).searchParams.get("ticket");
    assert(ticket, "SSO 登录未返回 ticket");
    await cdp.navigate(`${BASE}/api/auth/sso/callback?ticket=${encodeURIComponent(ticket)}&state=e2e-quant-26&next=%2Faccount`);
    await cdp.waitFor("!!localStorage.getItem('qf_token')", "SSO 回调建立登录态");
    await cdp.waitFor("location.pathname === '/account'", "回跳到 /account");
    record("SSO 登录", `账号 ${EMAIL} 登录并进入 /account`);

    // 2) 提交一条带 E2E 标记的试用申请（若当前邮箱无待审批申请）
    const submit = await fetch(`${BASE}/api/trial-requests`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        email: EMAIL, company: "QUANT-26 E2E", purpose: "QUANT-26 E2E 自动 UI 测试"
      })
    });
    assert(submit.ok || submit.status === 409, `提交试用申请失败：${submit.status} ${await submit.text()}`);
    record("提交试用申请", `HTTP ${submit.status}（409 表示已有待审批申请，同样满足展示条件）`);

    // 3) 刷新账户页，验证「我的 Token 申请」展示且不再出现「申请Token」链接
    await cdp.navigate(`${BASE}/account`);
    await cdp.waitFor("document.querySelector('.my-trials-section .my-trial-card') !== null", "我的 Token 申请卡片");
    const state = await cdp.eval(`(() => {
      const card = document.querySelector('.my-trials-section .my-trial-card');
      return {
        status: card?.querySelector('.my-trial-status')?.textContent?.trim(),
        company: card?.textContent?.includes('QUANT-26 E2E') || card?.textContent?.includes('示例科技'),
        trialLinks: document.querySelectorAll('.account-page a[href="/trial"]').length,
        trialLinkHtml: Array.from(document.querySelectorAll('.account-page a[href="/trial"]')).map((a) => a.outerHTML),
        heading: document.querySelector('.my-trials-head h2')?.textContent?.trim()
      };
    })()`);
    assert(state.heading === "我的 Token 申请", `未找到「我的 Token 申请」区块：${JSON.stringify(state)}`);
    assert(state.status === "待审批" || state.status === "已通过", `申请状态异常：${JSON.stringify(state)}`);
    assert(state.trialLinks === 0, `仍显示「申请Token」链接：${JSON.stringify(state)}`);
    const shot = await cdp.screenshot("account-trial-pending.png");
    record("账户页展示我的 Token 申请", `状态=${state.status}，申请试用链接数=${state.trialLinks}，截图 ${shot}`);
  } finally {
    cdp?.close();
    chrome.kill();
  }
}

main().catch((error) => {
  console.error(`[FAIL] ${error.message}`);
  process.exit(1);
});
