import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../app-context";
import { usePurchase } from "../purchase-context";
import { SectionLabel } from "../site-layout";
import { openPasswordDialog } from "../components/password-dialog";
import { useMyTokens } from "../hooks/use-my-tokens";
import { useMyTrialRequests } from "../hooks/use-my-trial-requests";
import { copyText } from "../lib/clipboard";
import { redirectToSsoLogin } from "../lib/sso-login";
import { formatBeijingTime, formatCount, maskToken } from "../lib/format";
import { TokenTestResultView, useTokenTest } from "../components/token-test";

const ROLE_LABELS = { admin: "管理员", user: "普通用户" };
const TRIAL_STATUS_LABELS: Record<string, string> = {
  Pending: "待审批",
  Approved: "已通过",
  Rejected: "已拒绝"
};

/** 会员中心「我的账户」：展示当前账号信息、我的 API Token，并提供修改密码入口。 */
export default function AccountPage() {
  const { accountEmail, isAuthenticated, roles, profileLoaded, signOut } = useAuth();
  const { purchaseEnabled } = usePurchase();
  const navigate = useNavigate();
  const [copiedId, setCopiedId] = useState<number | null>(null);
  const [testingTokenId, setTestingTokenId] = useState<number | null>(null);
  const tokenTest = useTokenTest();

  useEffect(() => {
    if (!isAuthenticated) void redirectToSsoLogin("/account");
  }, [isAuthenticated, navigate]);

  const tokensQuery = useMyTokens(accountEmail ?? null, isAuthenticated);
  const tokens = tokensQuery.data?.items ?? [];
  const trialsQuery = useMyTrialRequests(accountEmail ?? null, isAuthenticated);
  const trials = trialsQuery.data?.items ?? [];
  const hasTrialRequest = trials.length > 0;

  if (!isAuthenticated) return null;

  const roleList = Array.isArray(roles) ? roles : [];
  const roleLabels = roleList.length ? roleList.map((role) => ROLE_LABELS[role] ?? role).join("、") : "普通用户";

  const copyToken = async (id: number, token: string) => {
    if (await copyText(token)) {
      setCopiedId(id);
      window.setTimeout(() => setCopiedId((current) => (current === id ? null : current)), 2000);
    }
  };

  const testToken = (id: number, token: string) => {
    setTestingTokenId(id);
    tokenTest.reset();
    tokenTest.test("/my-tokens/test", { token });
  };

  return <main className="member-page account-page">
    <SectionLabel>MEMBER CENTER · ACCOUNT</SectionLabel>
    <h1>我的账户</h1>
    <p className="account-page-lead">查看当前登录的账号信息，并管理账户安全设置。</p>

    <section className="account-info-card">
      <div className="account-info-icon">q</div>
      <div className="account-info-main">
        <span className="account-info-label">当前账户</span>
        <strong className="account-info-email">{accountEmail || "—"}</strong>
        <span className="account-info-status"><i />{isAuthenticated ? "已登录" : "未登录"}{!profileLoaded && <em>· 信息加载中…</em>}</span>
      </div>
    </section>

    <div className="account-detail-grid">
      <div className="account-detail-item">
        <span>登录邮箱</span>
        <strong>{accountEmail || "—"}</strong>
      </div>
      <div className="account-detail-item">
        <span>账户角色</span>
        <strong>{roleLabels}</strong>
      </div>
      <div className="account-detail-item">
        <span>账户类型</span>
        <strong>QuantFold 会员</strong>
      </div>
      <div className="account-detail-item">
        <span>数据访问</span>
        <strong>已开通</strong>
      </div>
    </div>

    <section className="my-trials-section">
      <div className="my-trials-head">
        <h2>我的试用申请</h2>
        {!hasTrialRequest && <Link to="/trial" className="my-tokens-apply">申请试用 <span aria-hidden="true">↗</span></Link>}
      </div>
      <p className="my-tokens-hint">这里展示当前邮箱提交的试用申请与审批进度，审批通过后签发的 API token 会显示在下方。</p>

      {trialsQuery.isLoading && <p className="my-tokens-empty">加载中…</p>}
      {trialsQuery.isError && <p className="my-tokens-empty my-tokens-error">{trialsQuery.error?.message ?? "加载失败"}</p>}
      {trialsQuery.isSuccess && trials.length === 0 && (
        <p className="my-tokens-empty">当前邮箱还没有试用申请。</p>
      )}
      {trials.length > 0 && <div className="my-trials-list">
        {trials.map((trial) => (
          <div className="my-trial-card" key={trial.id}>
            <div className="my-trial-card-head">
              <span className={"my-trial-status " + trial.status.toLowerCase()}>
                {TRIAL_STATUS_LABELS[trial.status] ?? trial.status}
              </span>
              <span className="my-trial-time">提交：{formatBeijingTime(trial.createdAtUtc)}</span>
            </div>
            <div className="my-trial-meta">
              {trial.company && <span>公司：{trial.company}</span>}
              {trial.purpose && <span>用途：{trial.purpose}</span>}
              {trial.reviewedAtUtc && <span>审批：{formatBeijingTime(trial.reviewedAtUtc)}</span>}
            </div>
            {trial.reviewNote && <p className="my-trial-note">审批备注：{trial.reviewNote}</p>}
          </div>
        ))}
      </div>}
    </section>

    <section className="my-tokens-section">
      <div className="my-tokens-head">
        <h2>我的 API Token</h2>
      </div>
      <p className="my-tokens-hint">这里展示审批通过后签发给当前邮箱的 token，可随时复制使用。请妥善保管，勿泄露给他人。</p>

      {tokensQuery.isLoading && <p className="my-tokens-empty">加载中…</p>}
      {tokensQuery.isError && <p className="my-tokens-empty my-tokens-error">{tokensQuery.error?.message ?? "加载失败"}</p>}
      {tokensQuery.isSuccess && tokens.length === 0 && (
        <p className="my-tokens-empty">{hasTrialRequest
          ? "试用申请已提交，审批通过后 API token 会展示在这里。"
          : <>当前邮箱还没有 API token。<Link to="/trial">去申请试用</Link></>}</p>
      )}

      {tokens.length > 0 && <div className="my-tokens-grid">
        {tokens.map((token) => (
          <div className="my-token-card" key={token.id}>
            <div className="my-token-card-head">
              <span className={"my-token-status " + (token.isActive ? "active" : "inactive")}>
                {token.isActive ? "生效中" : (token.isEnabled ? "已过期" : "已停用")}
              </span>
              <span className="my-token-prefix">{token.tokenPrefix}</span>
            </div>
            {token.token ? (
              <div className="my-token-value">
                <code title={token.token}>{maskToken(token.token)}</code>
                <button type="button" onClick={() => copyToken(token.id, token.token)}>
                  {copiedId === token.id ? "已复制" : "复制"}
                </button>
              </div>
            ) : (
              <p className="my-token-legacy">历史 token 无法查看明文，请重新申请试用。</p>
            )}
            <div className="my-token-meta">
              <span>签发：{formatBeijingTime(token.issuedAtUtc)}</span>
              <span>到期：{formatBeijingTime(token.expiresAtUtc)}</span>
              <span>调用：{formatCount(token.callCount)} 次</span>
              <span>最近调用：{formatBeijingTime(token.lastCalledAtUtc)}</span>
            </div>
            {token.token && <div className="my-token-test">
              <button type="button" onClick={() => testToken(token.id, token.token)}
                disabled={tokenTest.testing && testingTokenId === token.id}>
                {tokenTest.testing && testingTokenId === token.id ? "测试中…" : "测试 Token"}
              </button>
              {testingTokenId === token.id && <TokenTestResultView result={tokenTest.result} error={tokenTest.error} testing={tokenTest.testing} />}
            </div>}
          </div>
        ))}
      </div>}
    </section>

    <div className="account-actions">
      <button type="button" className="button button-lime" onClick={openPasswordDialog}>修改密码 <span aria-hidden="true">↗</span></button>
      {purchaseEnabled && <Link className="button button-outline" to="/orders">我的订单 <span aria-hidden="true">↗</span></Link>}
      <button type="button" className="button button-outline account-signout" onClick={signOut}>退出登录</button>
    </div>

    <p className="account-page-note">修改密码后，当前会话会刷新，其他设备需重新登录。演示项目未集成邮箱验证与找回密码能力。</p>
  </main>;
}
