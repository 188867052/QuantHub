import { memo, useCallback, useEffect, useMemo, useRef, useState } from "react";
import type { ReactNode } from "react";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { formatTime } from "../lib/format";
import { AdminFeedback, AdminPermissionNotice, AdminHeading } from "../components/admin-ui";

const REFRESH_OPTIONS = [[0, "暂停"], [3, "3 秒"], [5, "5 秒"], [10, "10 秒"], [30, "30 秒"]];
const BYTE_UNITS = ["B", "KB", "MB", "GB", "TB", "PB"];
const EMPTY_HISTORY = [];

function formatBytes(value, digits = 1) {
  const number = Number(value ?? 0);
  if (!Number.isFinite(number) || number <= 0) return "0 B";
  let unit = 0;
  let scaled = number;
  while (scaled >= 1024 && unit < BYTE_UNITS.length - 1) {
    scaled /= 1024;
    unit += 1;
  }
  return `${scaled.toFixed(unit === 0 ? 0 : digits)} ${BYTE_UNITS[unit]}`;
}

function formatUptime(seconds) {
  const total = Math.max(0, Math.floor(Number(seconds ?? 0)));
  const days = Math.floor(total / 86400);
  const hours = Math.floor((total % 86400) / 3600);
  const minutes = Math.floor((total % 3600) / 60);
  const parts = [];
  if (days) parts.push(`${days} 天`);
  if (hours) parts.push(`${hours} 小时`);
  parts.push(`${minutes} 分钟`);
  return parts.join(" ");
}

// 轮询页每次 setBusy 都会重渲染父组件；这三个展示组件只依赖 props，
// 配合下方 useMemo 稳定的数组引用即可跳过无谓的 SVG 重算。
const Sparkline = memo(function Sparkline({ values, max, tone = "lime", secondaryValues }: {
  values: number[];
  max?: number;
  tone?: string;
  secondaryValues?: number[];
}) {
  const width = 260;
  const height = 62;
  const pad = 4;
  const primary = values.length > 1 ? values : [0, ...values, 0];
  const secondary = secondaryValues && secondaryValues.length > 1 ? secondaryValues : null;
  const ceiling = Math.max(max ?? 0, ...primary, ...(secondary ?? [0]), 1);
  const toPoints = (series) => series.map((value, index) => {
    const x = pad + (index * (width - pad * 2)) / Math.max(1, series.length - 1);
    const y = height - pad - (Math.max(0, Math.min(value, ceiling)) / ceiling) * (height - pad * 2);
    return `${x.toFixed(1)},${y.toFixed(1)}`;
  }).join(" ");
  const primaryPoints = toPoints(primary);

  return <svg className={`system-sparkline system-sparkline-${tone}`} viewBox={`0 0 ${width} ${height}`} preserveAspectRatio="none" aria-hidden="true">
    <polygon className="system-spark-area" points={`${pad},${height - pad} ${primaryPoints} ${width - pad},${height - pad}`} />
    {secondary && <polyline className="system-spark-secondary" points={toPoints(secondary)} />}
    <polyline className="system-spark-line" points={primaryPoints} />
  </svg>;
});

const MetricCard = memo(function MetricCard({ label, value, sub, percent, tone = "lime", children }: {
  label: ReactNode;
  value: ReactNode;
  sub?: ReactNode;
  percent?: number;
  tone?: string;
  children?: ReactNode;
}) {
  return <article className={`system-metric-card system-tone-${tone}`}>
    <span className="system-metric-label">{label}</span>
    <strong className="system-metric-value">{value}</strong>
    {typeof percent === "number" && <div className="system-progress" role="progressbar" aria-valuenow={Math.round(percent)} aria-valuemin={0} aria-valuemax={100}>
      <span style={{ width: `${Math.max(0, Math.min(100, percent))}%` }} />
    </div>}
    <p className="system-metric-sub">{sub}</p>
    {children}
  </article>;
});

const ChartCard = memo(function ChartCard({ title, value, sub, values, max, tone, secondaryValues }: {
  title: ReactNode;
  value: ReactNode;
  sub?: ReactNode;
  values: number[];
  max?: number;
  tone?: string;
  secondaryValues?: number[];
}) {
  const peak = Math.max(0, ...values);
  return <article className={`system-chart-card system-tone-${tone}`}>
    <div className="system-chart-head">
      <div><span className="system-chart-title">{title}</span><strong>{value}</strong></div>
      <span className="system-chart-peak">峰值 {sub ?? `${peak.toFixed(1)}`}</span>
    </div>
    <Sparkline values={values} max={max} tone={tone} secondaryValues={secondaryValues} />
    <div className="system-chart-foot"><span>{values.length} 个采样点</span><span>最近 {Math.round(values.length * 2)} 秒</span></div>
  </article>;
});

export default function AdminSystemPage() {
  const { isAuthenticated, hasPermission, signOut } = useAuth();
  const canManage = isAuthenticated && hasPermission("system.monitor");
  const [data, setData] = useState(null);
  const [refreshSeconds, setRefreshSeconds] = useState(5);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [lastUpdated, setLastUpdated] = useState(null);
  const requestId = useRef(0);

  const load = useCallback(async () => {
    if (!canManage) return;
    const id = ++requestId.current;
    setBusy(true);
    try {
      const response = await apiRequest("/admin/system");
      if (id !== requestId.current) return;
      setData(response);
      setError("");
      setLastUpdated(new Date());
    } catch (requestError) {
      if (id !== requestId.current) return;
      if (requestError.status === 401) signOut();
      else setError(requestError.message);
    } finally {
      if (id === requestId.current) setBusy(false);
    }
  }, [canManage, signOut]);

  useEffect(() => { load(); }, [load]);

  useEffect(() => {
    if (!canManage || refreshSeconds <= 0) return undefined;
    const timer = window.setInterval(load, refreshSeconds * 1000);
    return () => window.clearInterval(timer);
  }, [canManage, refreshSeconds, load]);

  const history = data?.history ?? EMPTY_HISTORY;
  const cpu = data?.cpu ?? { usagePercent: 0, processUsagePercent: 0, processorCount: 0, source: "—" };
  const memory = data?.memory ?? { totalBytes: 0, usedBytes: 0, availableBytes: 0, usagePercent: 0, processWorkingSetBytes: 0 };
  const network = data?.network ?? { receiveBytesPerSecond: 0, sendBytesPerSecond: 0, totalReceivedBytes: 0, totalSentBytes: 0, interfaces: [] };
  const database = data?.database ?? { provider: "—", path: "—", fileSizeBytes: 0, walSizeBytes: 0, shmSizeBytes: 0, totalSizeBytes: 0, lastModifiedUtc: null, diskTotalBytes: 0, diskFreeBytes: 0 };
  const selfProcess = data?.selfProcess ?? { pid: 0, name: "—", workingSetBytes: 0, privateBytes: 0, threads: 0, managedHeapBytes: 0 };
  const topProcesses = data?.topProcesses ?? [];
  // 图表数组只在采样数据变化时重算；setBusy 等无关渲染保持引用稳定，配合 memo 子组件跳过 SVG 重绘。
  const cpuHistory = useMemo(() => history.map((sample) => sample.cpuPercent), [history]);
  const memoryHistory = useMemo(() => history.map((sample) => sample.memoryPercent), [history]);
  const rxHistory = useMemo(() => history.map((sample) => sample.receiveBytesPerSecond), [history]);
  const txHistory = useMemo(() => history.map((sample) => sample.sendBytesPerSecond), [history]);
  const networkPeak = useMemo(() => Math.max(0, ...rxHistory, ...txHistory, 1), [rxHistory, txHistory]);

  return <div className="admin-shell system-admin-shell">
    <AdminHeading eyebrow="QUANTHUB ADMIN · SYSTEM MONITOR" title={<>系统监控</>} description={<>实时查看服务器 CPU、内存、网络吞吐以及 SQL Server 数据库文件大小，数据每 {data?.sampleIntervalSeconds ?? 2} 秒采样一次。</>} backTo="/admin" />

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="系统监控" />

    {canManage && <>
      <div className="system-toolbar">
        <div className="system-toolbar-meta">
          <span className={`system-live${refreshSeconds === 0 ? " is-paused" : ""}`}>● {refreshSeconds === 0 ? "已暂停" : "实时采集中"}</span>
          <span>最后更新 {lastUpdated ? lastUpdated.toLocaleTimeString("zh-CN", { hour12: false }) : "—"}</span>
          <span>采样间隔 {data?.sampleIntervalSeconds ?? 2} 秒</span>
        </div>
        <label className="system-refresh">自动刷新
          <select value={refreshSeconds} onChange={(event) => setRefreshSeconds(Number(event.target.value))}>
            {REFRESH_OPTIONS.map(([seconds, label]) => <option value={seconds} key={seconds}>{label}</option>)}
          </select>
        </label>
        <button type="button" className="button button-outline" onClick={load} disabled={busy}>立即刷新</button>
      </div>

      <AdminFeedback error={error} />
      {!data && busy && <div className="admin-loading">正在读取系统指标…</div>}

      {data && <>
        <div className="system-metric-grid">
          <MetricCard
            label="CPU 占用"
            value={`${cpu.usagePercent.toFixed(1)}%`}
            sub={`进程 ${cpu.processUsagePercent.toFixed(1)}% · ${cpu.processorCount} 核 · ${cpu.source}`}
            percent={cpu.usagePercent}
            tone="lime"
          />
          <MetricCard
            label="内存占用"
            value={`${memory.usagePercent.toFixed(1)}%`}
            sub={`已用 ${formatBytes(memory.usedBytes)} / ${formatBytes(memory.totalBytes)} · 可用 ${formatBytes(memory.availableBytes)}`}
            percent={memory.usagePercent}
            tone="blue"
          />
          <MetricCard
            label="网络吞吐"
            value={`↓ ${formatBytes(network.receiveBytesPerSecond)}/s`}
            sub={`↑ ${formatBytes(network.sendBytesPerSecond)}/s · 累计接收 ${formatBytes(network.totalReceivedBytes)}`}
            tone="purple"
          />
          <MetricCard
            label="SQL Server 数据库文件大小"
            value={formatBytes(database.totalSizeBytes)}
            sub={`数据文件 ${formatBytes(database.fileSizeBytes)} · 日志文件 ${formatBytes(database.walSizeBytes)}`}
            tone="amber"
          />
        </div>

        <div className="system-chart-grid">
          <ChartCard title="CPU 使用率" value={`${cpu.usagePercent.toFixed(1)}%`} values={cpuHistory} max={100} tone="lime" sub="100%" />
          <ChartCard title="内存使用率" value={`${memory.usagePercent.toFixed(1)}%`} values={memoryHistory} max={100} tone="blue" sub="100%" />
          <ChartCard
            title="网络吞吐（↓ 接收 / ↑ 发送）"
            value={`${formatBytes(network.receiveBytesPerSecond)}/s`}
            values={rxHistory}
            secondaryValues={txHistory}
            max={networkPeak}
            tone="purple"
            sub={formatBytes(networkPeak) + "/s"}
          />
        </div>

        <section className="admin-panel system-detail-panel">
          <div className="admin-panel-heading">
            <h2>内存占用 Top 10 进程</h2>
            <span className="admin-count">API 进程 {selfProcess.pid} · {selfProcess.threads} 线程</span>
          </div>
          <ul className="system-detail-list">
            {[
              ["API 工作集", formatBytes(selfProcess.workingSetBytes)],
              ["API 私有内存", formatBytes(selfProcess.privateBytes)],
              ["托管堆", formatBytes(selfProcess.managedHeapBytes)],
              ["线程数", String(selfProcess.threads)]
            ].map(([label, value]) => <li key={label}><span>{label}</span><em title={String(value)}>{value}</em></li>)}
          </ul>
          {topProcesses.length === 0 && <p className="admin-empty">暂未采集到进程数据。</p>}
          {topProcesses.length > 0 && <div className="table-scroll">
            <table className="data-table">
              <thead><tr><th>进程</th><th>PID</th><th>工作集</th><th>私有内存</th><th>线程</th></tr></thead>
              <tbody>
                {topProcesses.map((item) => <tr key={item.pid} style={item.pid === selfProcess.pid ? { fontWeight: 600 } : undefined}>
                  <td><code>{item.name}</code>{item.pid === selfProcess.pid && <span className="admin-count"> · 本服务</span>}</td>
                  <td>{item.pid}</td>
                  <td className="order-time-cell">{formatBytes(item.workingSetBytes)}</td>
                  <td className="order-time-cell">{formatBytes(item.privateBytes)}</td>
                  <td>{item.threads}</td>
                </tr>)}
              </tbody>
            </table>
          </div>}
        </section>

        <div className="system-detail-grid">
          <section className="admin-panel system-detail-panel">
            <div className="admin-panel-heading"><h2>数据库与磁盘</h2><span className="admin-count">{database.provider}</span></div>
            <ul className="system-detail-list">
              {[
                ["文件路径", database.path],
                ["主文件大小", formatBytes(database.fileSizeBytes)],
                ["日志文件", formatBytes(database.walSizeBytes)],
                ["内存映射文件", formatBytes(database.shmSizeBytes)],
                ["合计占用", formatBytes(database.totalSizeBytes)],
                ["最后修改", formatTime(database.lastModifiedUtc)],
                ["磁盘总量", formatBytes(database.diskTotalBytes)],
                ["磁盘可用", formatBytes(database.diskFreeBytes)],
                ["进程内存", formatBytes(memory.processWorkingSetBytes)]
              ].map(([label, value]) => <li key={label}><span>{label}</span><em title={String(value)}>{value}</em></li>)}
            </ul>
          </section>

          <section className="admin-panel system-detail-panel">
            <div className="admin-panel-heading"><h2>网卡累计流量</h2><span className="admin-count">{network.interfaces.length} 个接口</span></div>
            {network.interfaces.length === 0 && <p className="admin-empty">当前平台没有可统计的物理网卡。</p>}
            {network.interfaces.length > 0 && <div className="table-scroll system-interface-table">
              <table className="data-table">
                <thead><tr><th>接口</th><th>接收</th><th>发送</th></tr></thead>
                <tbody>
                  {network.interfaces.map((item) => <tr key={item.name}>
                    <td><code>{item.name}</code></td>
                    <td className="order-time-cell">{formatBytes(item.receivedBytes)}</td>
                    <td className="order-time-cell">{formatBytes(item.sentBytes)}</td>
                  </tr>)}
                </tbody>
              </table>
            </div>}
            <div className="system-runtime-bar">
              <span>平台 <b>{data.platform}</b></span>
              <span>运行时间 <b>{formatUptime(data.uptimeSeconds)}</b></span>
              <span>采样点 <b>{history.length}</b></span>
            </div>
            <p className="system-runtime-note">{data.osDescription}</p>
          </section>
        </div>
      </>}
    </>}
  </div>;
}
