import { useState } from "react";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { copyText } from "../lib/clipboard";
import { formatCount, formatTime, maskToken } from "../lib/format";
import { useCopiedKey, useFlashNotice } from "../hooks/use-flash-notice";
import { useAdminList } from "../hooks/use-admin-list";
import { useEscapeKey } from "../hooks/use-escape-key";
import { AdminFeedback, AdminHeading, AdminModal, AdminPagination, AdminPermissionNotice, AdminSearchForm, PageSizeSelect } from "../components/admin-ui";
import { TokenTestResultView, useTokenTest } from "../components/token-test";

const REQUEST_STATUS = { Pending: "待审批", Approved: "已通过", Rejected: "已拒绝" };

function tokenState(row) {
  if (!row.isEnabled) return <span className="client-token-badge is-off">已停用</span>;
  if (!row.isActive) return <span className="client-token-badge is-expired">已过期</span>;
  return <span className="client-token-badge is-on">有效</span>;
}

export default function AdminClientTokensPage() {
  const { isAuthenticated, hasPermission, signOut } = useAuth();
  const canManage = isAuthenticated && hasPermission("client-tokens.manage");
  const [notice, flash] = useFlashNotice();
  const [copiedKey, markCopied] = useCopiedKey();
  const [issued, setIssued] = useState(null);
  const [busy, setBusy] = useState(false);
  const [testingRow, setTestingRow] = useState(null);
  const tokenTest = useTokenTest();

  const requests = useAdminList({
    path: "/admin/client-tokens/requests",
    enabled: canManage,
    filters: { status: "Pending" },
    initialPageSize: 10,
    onUnauthorized: signOut
  });
  const tokens = useAdminList({
    path: "/admin/client-tokens",
    enabled: canManage,
    initialPageSize: 10,
    onUnauthorized: signOut
  });
  const usage = useAdminList({
    path: "/admin/client-tokens/usage",
    enabled: canManage,
    initialPageSize: 10,
    onUnauthorized: signOut
  });

  useEscapeKey(Boolean(issued), () => setIssued(null));
  useEscapeKey(Boolean(testingRow), () => { setTestingRow(null); tokenTest.reset(); });

  const approve = async (id) => {
    setBusy(true);
    try {
      const result = await apiRequest(`/admin/client-tokens/requests/${id}/approve`, {
        method: "POST", body: JSON.stringify({})
      });
      setIssued(result);
      requests.reload(); tokens.reload();
    } catch (error) {
      flash(`审批失败：${error.message}`);
    } finally {
      setBusy(false);
    }
  };

  const reject = async (id) => {
    setBusy(true);
    try {
      await apiRequest(`/admin/client-tokens/requests/${id}/reject`, {
        method: "POST", body: JSON.stringify({})
      });
      flash("已拒绝申请。");
      requests.reload();
    } catch (error) {
      flash(`操作失败：${error.message}`);
    } finally {
      setBusy(false);
    }
  };

  const toggle = async (id, enabled) => {
    setBusy(true);
    try {
      await apiRequest(`/admin/client-tokens/${id}/enabled`, {
        method: "PUT", body: JSON.stringify({ enabled })
      });
      flash(enabled ? "已启用 token。" : "已停用 token。");
      tokens.reload();
    } catch (error) {
      flash(`操作失败：${error.message}`);
    } finally {
      setBusy(false);
    }
  };

  const copyToken = async (value, key = "issued-token") => {
    if (await copyText(value)) {
      markCopied(key);
    } else {
      flash("复制失败，请手动选择复制。");
    }
  };

  const openTest = (row) => {
    setTestingRow(row);
    tokenTest.reset();
    tokenTest.test("/admin/client-tokens/test", { id: row.id });
  };

  const closeTest = () => { setTestingRow(null); tokenTest.reset(); };

  return <div className="admin-shell client-tokens-admin-shell">
    <AdminHeading eyebrow="QUANTHUB ADMIN · CLIENT TOKENS" title={<>客户 Token 管理</>}
      description={<>审批 Token 申请，管理客户 API token 的启用状态与到期时间，查看各客户的接口调用统计。</>} backTo="/admin" />
    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="客户 Token 管理" />

    {canManage && <>
      <AdminFeedback error={requests.error || tokens.error || usage.error} notice={notice} />

      <section className="admin-panel">
        <div className="admin-panel-head">
          <strong>待审批申请</strong>
          <span className="client-tokens-count">{formatCount(requests.total)} 条待处理</span>
        </div>
        <div className="table-scroll">
          <table className="data-table">
            <thead><tr><th>邮箱</th><th>公司 / 团队</th><th>用途</th><th>申请时间</th><th>操作</th></tr></thead>
            <tbody>
              {requests.items.map((row) => <tr key={row.id}>
                <td>{row.email}</td>
                <td>{row.company || "—"}</td>
                <td className="client-tokens-purpose" title={row.purpose || ""}>{row.purpose || "—"}</td>
                <td className="order-time-cell">{formatTime(row.createdAtUtc)}</td>
                <td>
                  <button type="button" className="detail-link" disabled={busy} onClick={() => approve(row.id)}>通过</button>
                  <button type="button" className="detail-link detail-link-danger" disabled={busy} onClick={() => reject(row.id)}>拒绝</button>
                </td>
              </tr>)}
              {requests.items.length === 0 && <tr><td colSpan={5} className="empty-state">暂无待审批申请。</td></tr>}
            </tbody>
          </table>
        </div>
        {requests.total > requests.pageSize && <AdminPagination info={`第 ${requests.page} 页 · 共 ${requests.total} 条`}
          page={requests.page} totalPages={Math.ceil(requests.total / requests.pageSize)} busy={requests.busy}
          onPageChange={requests.setPage} />}
      </section>

      <section className="admin-panel">
        <div className="admin-panel-head"><strong>已签发 Token</strong><span className="client-tokens-count">{formatCount(tokens.total)} 个</span></div>
        <AdminSearchForm value={tokens.search} onChange={tokens.setSearch} onSubmit={tokens.submitSearch}
          placeholder="搜索客户邮箱…" inputLabel="搜索客户" busy={tokens.busy} />
        <div className="table-scroll">
          <table className="data-table">
            <thead><tr><th>客户邮箱</th><th>Token</th><th>状态</th><th>签发时间</th><th>到期时间</th><th>调用次数</th><th>最近调用</th><th>操作</th></tr></thead>
            <tbody>
              {tokens.items.map((row) => <tr key={row.id}>
                <td>{row.email}</td>
                <td>
                  {row.token
                    ? <span className="client-token-value"><code title={row.token}>{maskToken(row.token)}</code>
                        <button type="button" className="detail-link" onClick={() => copyToken(row.token, `token-${row.id}`)}>
                          {copiedKey === `token-${row.id}` ? "已复制" : "复制"}</button></span>
                    : <code className="client-token-prefix">{row.tokenPrefix}…（历史无明文）</code>}
                </td>
                <td>{tokenState(row)}</td>
                <td className="order-time-cell">{formatTime(row.issuedAtUtc)}</td>
                <td className="order-time-cell">{formatTime(row.expiresAtUtc)}</td>
                <td>{formatCount(row.callCount)}</td>
                <td className="order-time-cell">{row.lastCalledAtUtc ? formatTime(row.lastCalledAtUtc) : "—"}</td>
                <td>
                  <button type="button" className="detail-link" disabled={busy} onClick={() => openTest(row)}>测试</button>
                  <button type="button" className="detail-link" disabled={busy}
                    onClick={() => toggle(row.id, !row.isEnabled)}>{row.isEnabled ? "停用" : "启用"}</button>
                </td>
              </tr>)}
              {tokens.items.length === 0 && <tr><td colSpan={8} className="empty-state">暂无已签发的 token。</td></tr>}
            </tbody>
          </table>
        </div>
        <AdminPagination info={`第 ${tokens.page} 页 · 共 ${tokens.total} 个`}
          page={tokens.page} totalPages={Math.ceil(tokens.total / tokens.pageSize)} busy={tokens.busy}
          onPageChange={tokens.setPage} pageSize={tokens.pageSize} onPageSizeChange={tokens.setPageSize} />
      </section>

      <section className="admin-panel">
        <div className="admin-panel-head"><strong>客户调用统计</strong></div>
        <div className="table-scroll">
          <table className="data-table">
            <thead><tr><th>客户邮箱</th><th>今日调用</th><th>累计调用</th><th>今日拒绝</th><th>最近调用</th></tr></thead>
            <tbody>
              {usage.items.map((row) => <tr key={row.email}>
                <td>{row.email}</td>
                <td>{formatCount(row.todayCalls)}</td>
                <td>{formatCount(row.totalCalls)}</td>
                <td>{formatCount(row.rejectedToday)}</td>
                <td className="order-time-cell">{formatTime(row.lastCalledAtUtc)}</td>
              </tr>)}
              {usage.items.length === 0 && <tr><td colSpan={5} className="empty-state">暂无调用记录。</td></tr>}
            </tbody>
          </table>
        </div>
        <AdminPagination info={`第 ${usage.page} 页 · 共 ${usage.total} 个客户`}
          page={usage.page} totalPages={Math.ceil(usage.total / usage.pageSize)} busy={usage.busy}
          onPageChange={usage.setPage} />
      </section>
    </>}

    {issued && <AdminModal className="client-token-issued-modal" title="Token 已签发" onClose={() => setIssued(null)}
      headActions={<button type="button" className="detail-link" onClick={() => copyToken(issued.token)}>
        {copiedKey === "issued-token" ? "已复制" : "复制"}</button>}>
      <p className="client-token-issued-hint">此 token 可访问全部数据接口；管理员可在列表、客户可在「我的账户」随时查看完整明文，请提醒客户妥善保管。</p>
      <code className="client-token-issued-value" title={issued.token}>{maskToken(issued.token)}</code>
      <ul className="log-detail-list">
        <li><span>客户邮箱</span><em>{issued.email}</em></li>
        <li><span>到期时间</span><em>{formatTime(issued.expiresAtUtc)}</em></li>
      </ul>
    </AdminModal>}

    {testingRow && <AdminModal className="client-token-test-modal" title="测试 Token" onClose={closeTest}>
      <p className="client-token-issued-hint">正在测试 <code className="client-token-prefix">{testingRow.tokenPrefix}…</code>（{testingRow.email}）的有效性。测试为只读，不会消耗客户调用额度。</p>
      <TokenTestResultView result={tokenTest.result} error={tokenTest.error} testing={tokenTest.testing} />
    </AdminModal>}
  </div>;
}
