import { useEffect, useState } from "react";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { formatBeijingTime, formatCount, formatMilliseconds } from "../lib/format";
import { MigrationStatus, MigrationScriptType } from "../lib/enums";
import { commitUrl, shortRef } from "../lib/github";
import { parseJiraRefs } from "../lib/jira";
import { commitsBetween, loadGitHistory, type GitHistory } from "../lib/git-history";
import { statusToneClass } from "../lib/status";
import { AdminFeedback, AdminHeading, AdminModal, AdminPagination, AdminPermissionNotice, AdminSearchForm, PageSizeSelect, StatCards } from "../components/admin-ui";
import { AdminSortSelects, useAdminSort } from "../components/admin-sort";
import { useAdminList } from "../hooks/use-admin-list";
import { useEscapeKey } from "../hooks/use-escape-key";

const TYPE_OPTIONS = [["", "全部类型"], [MigrationScriptType.Init, "表定义"], [MigrationScriptType.Seed, "数据种子"], [MigrationScriptType.Once, "一次性脚本"], [MigrationScriptType.Legacy, "历史导入"]];
const STATUS_OPTIONS = [["", "全部状态"], [MigrationStatus.Applied, "成功"], [MigrationStatus.Failed, "失败"], [MigrationStatus.Legacy, "历史"]];
const SORT_FIELDS = [["time", "执行时间"], ["duration", "耗时"], ["status", "状态"], ["name", "脚本名"], ["type", "类型"], ["batch", "批次"]];
const DEFAULT_SORT_DIR = { time: "desc", duration: "desc", status: "asc", name: "asc", type: "asc", batch: "asc" };
const SORT_COLUMNS = [["time", "时间"], ["batch", "批次"], ["type", "类型"], ["name", "脚本"], ["status", "状态"], ["duration", "耗时"]];

const typeLabel = (value) => TYPE_OPTIONS.find(([key]) => key === value)?.[1] ?? value;
const statusClass = (status) => status === MigrationStatus.Failed
  ? statusToneClass("error")
  : status === MigrationStatus.Applied ? statusToneClass("ok") : statusToneClass("warn");

// 批次号就是发布时的 git ref（commit sha / tag / 分支），点击到 GitHub 看这次的代码变更。
// 没有 git ref 的旧记录（随机批次号）没有对应提交，保持纯文本。
const ReleaseRef = ({ value, empty = "—", className = "" }) => {
  const text = value ? shortRef(value) : empty;
  const url = commitUrl(value);
  return url
    ? <a className="release-ref" href={url} target="_blank" rel="noreferrer" title={`在 GitHub 查看 ${value} 的代码变更`}><code className={className}>{text}</code></a>
    : <code className={className}>{text}</code>;
};

// 提交说明里的 SSO-N 渲染成 Jira 链接，点击直达看板 issue；其余部分保持纯文本。
const CommitSubject = ({ subject }: { subject: string }) => <>
  {parseJiraRefs(subject).map((part, index) => part.kind === "issue" && part.url
    ? <a key={index} className="jira-ref" href={part.url} target="_blank" rel="noreferrer" title={`在 Jira 查看 ${part.text}`}>{part.text}</a>
    : <span key={index}>{part.text}</span>)}
</>;

export default function AdminReleasesPage() {
  const { isAuthenticated, hasPermission, signOut } = useAuth();
  const canView = isAuthenticated && hasPermission("releases.view");
  const [batchId, setBatchId] = useState("");
  const [scriptType, setScriptType] = useState("");
  const [status, setStatus] = useState("");
  const [detail, setDetail] = useState(null);
  const [gitHistory, setGitHistory] = useState<GitHistory | null>(null);
  const [historyLoaded, setHistoryLoaded] = useState(false);

  useEffect(() => {
    let active = true;
    loadGitHistory().then((history) => {
      if (active) { setGitHistory(history); setHistoryLoaded(true); }
    });
    return () => { active = false; };
  }, []);

  const { sortBy, sortDir, sortLabel, sortHeader, changeField, changeDirection, bindPageReset } = useAdminSort({
    fields: SORT_FIELDS,
    defaultDirections: DEFAULT_SORT_DIR
  });
  const list = useAdminList({
    path: "/admin/releases",
    enabled: canView,
    filters: { batchId, scriptType, status, sortBy, sortDir },
    onUnauthorized: signOut
  });
  const { items, total, page, pageSize, totalPages, search, setSearch, submitSearch, setPage, setPageSize, busy, error, setError, reload } = list;
  bindPageReset(() => setPage(1));

  useEscapeKey(Boolean(detail), () => setDetail(null));

  const stats = list.data?.stats ?? { totalRuns: 0, appliedRuns: 0, failedRuns: 0, batchCount: 0, averageDurationMs: 0, totalDurationMs: 0, lastAppliedAt: null, typeCounts: [] };
  const batches = list.data?.batches ?? [];

  // 选中批次与「上次 release」之间的提交。batches 按时间倒序，选中项的下一条即上一次发布。
  const selectedBatchIndex = batches.findIndex((batch) => batch.batchId === batchId);
  const previousBatch = selectedBatchIndex >= 0
    ? batches.slice(selectedBatchIndex + 1).find((batch) => batch.batchId && !batch.batchId.startsWith("nogit-"))
    : null;
  const releaseCommits = batchId && gitHistory
    ? commitsBetween(gitHistory, previousBatch?.batchId ?? null, batchId)
    : [];

  const resetFilters = () => {
    setBatchId(""); setScriptType(""); setStatus(""); setSearch(""); submitSearch("");
    setPage(1);
  };

  const openDetail = async (id) => {
    try {
      setDetail(await apiRequest(`/admin/releases/${id}`));
    } catch (requestError) {
      setError(requestError.message);
    }
  };

  return <div className="admin-shell releases-admin-shell">
    <AdminHeading eyebrow="QUANTFOLD ADMIN · RELEASES" title={<>Release 记录</>} description={<>每次发布或重启执行的 SQL 脚本都会记录在 __MigrationLogs，可按批次查看执行结果、耗时与校验和。</>} backTo="/admin" />

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canView} feature="Release 执行记录" />

    {canView && <>
      <AdminFeedback error={error} />

      <StatCards items={[
        { label: "执行总次数", value: formatCount(stats.totalRuns) },
        { label: "Release 批次", value: formatCount(stats.batchCount) },
        { label: "失败脚本", value: formatCount(stats.failedRuns) },
        { label: "平均耗时", value: formatMilliseconds(stats.averageDurationMs) }
      ]} />

      <div className="releases-batches">
        <div className="releases-batches-head">
          <strong>Release 批次</strong>
          <span>最近 {batches.length} 个批次{batchId ? ` · 已选 ${batchId}` : ""}</span>
          {batchId && <button type="button" className="button button-outline" onClick={() => { setBatchId(""); setPage(1); }}>全部批次</button>}
        </div>
        <div className="releases-batch-list">
          {batches.map((batch) => <div
            key={batch.batchId || "legacy"}
            className={`releases-batch${batchId === batch.batchId ? " is-active" : ""}`}
          >
            <ReleaseRef value={batch.batchId} empty="(旧版导入)" />
            <button type="button" className="releases-batch-pick" onClick={() => { setBatchId(batch.batchId); setPage(1); }}>
              <span className="releases-batch-time">{formatBeijingTime(batch.lastAppliedAt)}</span>
              <span className="releases-batch-meta">{batch.runCount} 个脚本 · {batch.failedCount > 0 ? `${batch.failedCount} 失败` : "全部成功"} · {formatMilliseconds(batch.totalDurationMs)}</span>
              <span className="releases-batch-types">{batch.types.map((type) => <em key={type}>{type}</em>)}</span>
            </button>
          </div>)}
          {batches.length === 0 && <div className="empty-state">暂无执行批次。</div>}
        </div>
      </div>

      {batchId && <div className="releases-commits">
        <div className="releases-commits-head">
          <strong>本次发布包含的提交</strong>
          <span>
            {previousBatch
              ? <><ReleaseRef value={previousBatch.batchId} /> → <ReleaseRef value={batchId} /></>
              : <ReleaseRef value={batchId} />}
            {' · '}{releaseCommits.length} 个提交
          </span>
        </div>
        <div className="table-scroll">
          <table className="data-table releases-commits-table">
            <thead><tr><th>Commit</th><th>提交说明</th><th>作者</th><th>时间</th></tr></thead>
            <tbody>
              {releaseCommits.map((commit) => <tr key={commit.sha}>
                <td><ReleaseRef value={commit.sha} /></td>
                <td className="releases-commit-subject" title={commit.subject}><CommitSubject subject={commit.subject} /></td>
                <td>{commit.author}</td>
                <td className="order-time-cell">{formatBeijingTime(commit.date)}</td>
              </tr>)}
              {releaseCommits.length === 0 && <tr>
                <td colSpan={4} className="empty-state">
                  {!historyLoaded ? "提交历史加载中…"
                    : !gitHistory ? "提交历史不可用（构建时未打包 git 历史）。"
                    : "该批次与上次发布之间没有可定位的提交（可能是旧版导入）。"}
                </td>
              </tr>}
            </tbody>
          </table>
        </div>
      </div>}

      <div className="logs-admin-toolbar">
        <AdminSearchForm value={search} onChange={setSearch} onSubmit={submitSearch}
          placeholder="搜索脚本名、批次或错误信息…" inputLabel="搜索 SQL 执行记录" busy={busy} />
        <div className="logs-admin-filters">
          <label className="logs-filter">类型
            <select className="releases-type" value={scriptType} onChange={(event) => { setScriptType(event.target.value); setPage(1); }} aria-label="脚本类型">
              {TYPE_OPTIONS.map(([value, label]) => <option value={value} key={value || "all-type"}>{label}</option>)}
            </select>
          </label>
          <label className="logs-filter">状态
            <select className="releases-status" value={status} onChange={(event) => { setStatus(event.target.value); setPage(1); }} aria-label="执行状态">
              {STATUS_OPTIONS.map(([value, label]) => <option value={value} key={value || "all-status"}>{label}</option>)}
            </select>
          </label>
          <AdminSortSelects fields={SORT_FIELDS} sortBy={sortBy} sortDir={sortDir}
            onFieldChange={changeField} onDirectionChange={changeDirection} />
          <button type="button" className="button button-outline" onClick={resetFilters}>重置</button>
          <button type="button" className="button button-outline" disabled={busy} onClick={reload}>刷新</button>
        </div>
      </div>

      <div className="logs-admin-actions">
        <PageSizeSelect value={pageSize} onChange={setPageSize} />
        <span className="releases-last">最近执行：{formatBeijingTime(stats.lastAppliedAt)} · 累计耗时 {formatMilliseconds(stats.totalDurationMs)}</span>
      </div>

      {busy && <div className="admin-loading">正在加载执行记录…</div>}
      {!busy && items.length === 0 && !error && <div className="empty-state">没有符合条件的 SQL 执行记录。</div>}

      {items.length > 0 && <>
        <div className="table-scroll logs-admin-table">
          <table className="data-table">
            <thead>
              <tr>
                {SORT_COLUMNS.map(([field, label]) => sortHeader(field, label))}
                <th>操作</th>
              </tr>
            </thead>
            <tbody>
              {items.map((row) => <tr key={row.id}>
                <td className="order-time-cell">{formatBeijingTime(row.appliedAt)}</td>
                <td><ReleaseRef className="releases-batch-code" value={row.batchId} /></td>
                <td><span className="releases-type-badge">{typeLabel(row.scriptType)}</span></td>
                <td className="logs-path-cell" title={row.name}>{row.name}</td>
                <td><span className={statusClass(row.status)}>{row.status}</span></td>
                <td className="order-time-cell">{formatMilliseconds(row.durationMs)}</td>
                <td><button type="button" className="detail-link" onClick={() => openDetail(row.id)}>详情</button></td>
              </tr>)}
            </tbody>
          </table>
        </div>

        <div className="logs-admin-cards">
          {items.map((row) => <article className="log-card" key={row.id}>
            <div className="log-card-top">
              <span className="releases-type-badge">{typeLabel(row.scriptType)}</span>
              <span className={statusClass(row.status)}>{row.status}</span>
              <button type="button" className="detail-link" onClick={() => openDetail(row.id)}>详情</button>
            </div>
            <p className="logs-path-cell">{row.name}</p>
            <div className="log-card-foot">
              <span>{formatBeijingTime(row.appliedAt)}</span>
              <span>{formatMilliseconds(row.durationMs)}</span>
            </div>
            <p className="log-card-meta">批次 <ReleaseRef value={row.batchId} empty="旧版导入" /></p>
          </article>)}
        </div>

        <AdminPagination info={`第 ${page} / ${totalPages} 页 · 共 ${total} 条记录 · 按${sortLabel}`}
          page={page} totalPages={totalPages} busy={busy} onPageChange={setPage} />
      </>}
    </>}

    {detail && <AdminModal className="log-detail-modal" title={`执行记录 #${detail.id}`} onClose={() => setDetail(null)}>
      <ul className="log-detail-list">
        {[
          ["执行时间", formatBeijingTime(detail.appliedAt)],
          ["Release 批次", detail.batchId ? <ReleaseRef value={detail.batchId} /> : "—"],
          ["脚本类型", typeLabel(detail.scriptType)],
          ["脚本文件", detail.name],
          ["状态", detail.status],
          ["耗时", formatMilliseconds(detail.durationMs)],
          ["SHA-256 校验和", detail.checksum || "—"],
          ["错误信息", detail.message || "—"]
        ].map(([label, value]) => <li key={label}><span>{label}</span><em>{value}</em></li>)}
      </ul>
    </AdminModal>}
  </div>;
}
