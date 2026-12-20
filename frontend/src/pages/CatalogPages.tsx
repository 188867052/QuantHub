import { useEffect, useMemo, useRef, useState } from "react";
import { Link, useParams, useSearchParams } from "react-router-dom";
import { apiRequest, apiUrl } from "../api";
import { fieldDescriptions, fieldTypes, formatNumber, markets } from "../catalog-data";
import { DatasetCard, Layout, SectionLabel } from "../site-layout";

const CATALOG_TYPES = [
  { key: "all", label: "全部" },
  { key: "dataset", label: "行情数据" },
  { key: "api", label: "数据接口" }
];

function ApiCard({ api }) {
  return (
    <Link className="dataset-card api-card" to={`/docs?api=${encodeURIComponent(api.key)}`}>
      <div className="dataset-card-top">
        <span className="market-chip">{api.provider}</span><span className="card-arrow">↗</span>
      </div>
      <h3>{api.displayName}</h3>
      <p>{api.description}</p>
      <div className="dataset-meta">
        <span><i className="meta-dot" />{api.method ?? "GET"} 接口</span>
        <code className="api-card-name">{api.apiName}</code>
      </div>
      <div className="coverage"><span>对接文档</span><strong>{api.provider} 官方文档 →</strong></div>
    </Link>
  );
}

export function CatalogPage() {
  const [params, setParams] = useSearchParams();
  const [datasets, setDatasets] = useState([]);
  const [total, setTotal] = useState(0);
  const [apis, setApis] = useState([]);
  const [error, setError] = useState("");
  const market = params.get("market") ?? "";
  const query = params.get("q") ?? "";
  const type = params.get("type") ?? "all";

  // 搜索框用本地 state，避免输入法组合过程中每次按键都写入 URL 触发重渲染导致重复输入。
  const [searchInput, setSearchInput] = useState(query);
  const composingRef = useRef(false);
  const debounceRef = useRef(null);
  useEffect(() => { setSearchInput(query); }, [query]);

  // 这两个行情数据集不在目录页展示（日线行情已在 API 区提供）。
  const HIDDEN_DATASETS = ["cn-daily", "cn-minute"];
  const filteredDatasets = useMemo(
    () => datasets.filter((d) => !HIDDEN_DATASETS.includes(d.slug)),
    [datasets]);

  useEffect(() => {
    const search = new URLSearchParams({ pageSize: "30" });
    if (market) search.set("market", market);
    if (query) search.set("q", query);
    apiRequest(`/datasets?${search}`)
      .then((result) => { setDatasets(result.items); setTotal(result.total); setError(""); })
      .catch((err) => setError(err.message));
  }, [market, query]);

  useEffect(() => {
    apiRequest("/docs/apis")
      .then((list) => { setApis(Array.isArray(list) ? list : []); })
      .catch(() => setApis([]));
  }, []);

  const setFilter = (key, value) => {
    const next = new URLSearchParams(params);
    if (value) next.set(key, value); else next.delete(key);
    setParams(next);
  };

  // 防抖写入 URL：仅在输入法未组合时同步，避免中文逐字上屏被打断。
  const commitSearch = (value) => {
    if (composingRef.current) return;
    if (debounceRef.current) window.clearTimeout(debounceRef.current);
    debounceRef.current = window.setTimeout(() => {
      setFilter("q", value);
    }, 300);
  };
  useEffect(() => () => {
    if (debounceRef.current) window.clearTimeout(debounceRef.current);
  }, []);

  const term = query.trim().toLowerCase();
  const filteredApis = useMemo(() => {
    if (!term) return apis;
    return apis.filter((api) => `${api.key} ${api.displayName} ${api.apiName} ${api.table} ${api.description} ${api.provider}`.toLowerCase().includes(term));
  }, [apis, term]);

  const showDatasets = type === "all" || type === "dataset";
  const showApis = type === "all" || type === "api";
  const visibleApis = filteredApis;
  const hasResults = (showDatasets && filteredDatasets.length > 0) || (showApis && visibleApis.length > 0);

  return <Layout><main className="page-shell">
    <div className="page-intro"><SectionLabel>数据目录 · {formatNumber(filteredDatasets.length)} 个数据集 · {apis.length} 个数据接口</SectionLabel><h1>找到你的研究数据。</h1><p>浏览行情数据集与上游数据接口。行情数据进入详情页查看字段与样本，数据接口跳转到对应的 API 文档。</p></div>
    <div className="catalog-toolbar">
      <label className="search-field"><span>⌕</span><input value={searchInput} onChange={(event) => { const value = event.target.value; setSearchInput(value); commitSearch(value); }} onCompositionStart={() => { composingRef.current = true; }} onCompositionEnd={(event) => { composingRef.current = false; commitSearch((event.target as HTMLInputElement).value); }} placeholder="搜索名称、市场或字段…" /><kbd>⌘ K</kbd></label>
      <div className="filter-group catalog-type-filters">
        {CATALOG_TYPES.map((item) => <button key={item.key} className={type === item.key ? "filter-pill active" : "filter-pill"} onClick={() => setFilter("type", item.key === "all" ? "" : item.key)}>{item.label}</button>)}
      </div>
      <div className="filter-group">{markets.map((item) => <button key={item} className={(market === (item === "全部市场" ? "" : item)) ? "filter-pill active" : "filter-pill"} onClick={() => setFilter("market", item === "全部市场" ? "" : item)}>{item}</button>)}</div>
    </div>
    {error ? <div className="inline-error">{error}</div> : hasResults ? <>
      {showDatasets && filteredDatasets.length > 0 && <>
        <div className="catalog-section-heading"><SectionLabel>行情数据集</SectionLabel><span>{filteredDatasets.length} 个</span></div>
        <div className="dataset-grid">{filteredDatasets.map((dataset) => <DatasetCard key={dataset.slug} dataset={dataset} />)}</div>
      </>}
      {showApis && visibleApis.length > 0 && <>
        <div className="catalog-section-heading"><SectionLabel>数据接口 · API</SectionLabel><span>{visibleApis.length} 个</span></div>
        <div className="dataset-grid">{visibleApis.map((api) => <ApiCard key={api.key} api={api} />)}</div>
      </>}
    </> : <div className="empty-state">没有匹配的内容，试试调整搜索或筛选条件。</div>}
  </main></Layout>;
}

export function DatasetPage() {
  const { slug } = useParams();
  const [dataset, setDataset] = useState(null);
  const [rows, setRows] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    Promise.all([apiRequest(`/datasets/${slug}`), apiRequest(`/datasets/${slug}/records?limit=8`)])
      .then(([detail, records]) => { setDataset(detail); setRows(records); setError(""); })
      .catch((err) => setError(err.message));
  }, [slug]);

  if (error) return <Layout><main className="page-shell"><div className="inline-error">{error}</div><Link className="text-link" to="/catalog">← 返回目录</Link></main></Layout>;
  if (!dataset) return <Layout><main className="page-shell"><div className="loading-row">正在加载数据集…</div></main></Layout>;

  return <Layout><main className="page-shell">
    <div className="breadcrumbs"><Link to="/">首页</Link><span>/</span><Link to="/catalog">数据目录</Link><span>/</span><span>{dataset.name}</span></div>
    <div className="detail-heading"><div><span className="market-chip">{dataset.market} · {dataset.frequency}</span><h1>{dataset.name}</h1><p>{dataset.description}</p></div><a className="button button-lime" href={apiUrl(`/datasets/${slug}/records?format=csv&limit=100`)}>下载 CSV 样本 <span>↓</span></a></div>
    <div className="detail-stats"><div><span>覆盖起点</span><b>{dataset.coverageStart}</b></div><div><span>最近更新</span><b>{dataset.updatedOn}</b></div><div><span>记录规模</span><b>{formatNumber(dataset.recordCount)}</b></div><div><span>样本接口</span><b>JSON · CSV</b></div></div>
    <section className="detail-section"><div className="section-heading compact"><div><SectionLabel>字段字典</SectionLabel><h2>数据结构</h2></div><span className="field-count">{dataset.fields.length} 个字段</span></div>
      <div className="field-table-wrap"><table className="field-table"><thead><tr><th>字段</th><th>类型</th><th>说明</th></tr></thead><tbody>{dataset.fields.map((field) => <tr key={field}><td><code>{field}</code></td><td><span className="type-tag">{fieldTypes[field] ?? "string"}</span></td><td>{fieldDescriptions[field] ?? "数据字段"}</td></tr>)}</tbody></table></div>
    </section>
    <section className="detail-section"><div className="section-heading compact"><div><SectionLabel>样本预览</SectionLabel><h2>最近记录</h2></div><span className="sample-label">演示样本 · 非投资建议</span></div>
      {dataset.frequency === "Tick" ? <div className="empty-state">当前演示库仅提供逐笔数据字段字典，暂未准备逐笔记录。</div> : <div className="table-scroll"><table className="data-table"><thead><tr><th>交易日期</th><th>代码</th><th>开盘</th><th>最高</th><th>最低</th><th>收盘</th><th>成交量</th></tr></thead><tbody>{rows.length ? rows.map((row) => <tr key={`${row.symbol}-${row.tradeDate}`}><td>{row.tradeDate}</td><td className="symbol-cell">{row.symbol}</td><td>{Number(row.open).toFixed(2)}</td><td>{Number(row.high).toFixed(2)}</td><td>{Number(row.low).toFixed(2)}</td><td className="price-up">{Number(row.close).toFixed(2)}</td><td>{formatNumber(row.volume)}</td></tr>) : <tr><td className="empty-sample" colSpan={7}>当前演示库暂未为这个数据集准备行情记录；字段定义可用于验证接入流程。</td></tr>}</tbody></table></div>}
    </section>
  </main></Layout>;
}
