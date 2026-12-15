import { useEffect, useState } from "react";
import { Link, useParams, useSearchParams } from "react-router-dom";
import { apiRequest, apiUrl } from "../api.js";
import { fieldDescriptions, fieldTypes, formatNumber, markets } from "../catalog-data.js";
import { DatasetCard, Layout, SectionLabel } from "../site-layout.jsx";

export function CatalogPage() {
  const [params, setParams] = useSearchParams();
  const [datasets, setDatasets] = useState([]);
  const [total, setTotal] = useState(0);
  const [error, setError] = useState("");
  const market = params.get("market") ?? "";
  const query = params.get("q") ?? "";

  useEffect(() => {
    const search = new URLSearchParams({ pageSize: "30" });
    if (market) search.set("market", market);
    if (query) search.set("q", query);
    apiRequest(`/datasets?${search}`)
      .then((result) => { setDatasets(result.items); setTotal(result.total); setError(""); })
      .catch((err) => setError(err.message));
  }, [market, query]);

  const setFilter = (key, value) => {
    const next = new URLSearchParams(params);
    if (value) next.set(key, value); else next.delete(key);
    setParams(next);
  };

  return <Layout><main className="page-shell">
    <div className="page-intro"><SectionLabel>数据目录 · {formatNumber(total)} 个数据集</SectionLabel><h1>找到你的研究数据。</h1><p>从经过整理的市场数据开始。浏览字段、覆盖区间和样本预览。</p></div>
    <div className="catalog-toolbar"><label className="search-field"><span>⌕</span><input value={query} onChange={(event) => setFilter("q", event.target.value)} placeholder="搜索名称、市场或字段…" /><kbd>⌘ K</kbd></label><div className="filter-group">{markets.map((item) => <button key={item} className={(market === (item === "全部市场" ? "" : item)) ? "filter-pill active" : "filter-pill"} onClick={() => setFilter("market", item === "全部市场" ? "" : item)}>{item}</button>)}</div></div>
    {error ? <div className="inline-error">{error}</div> : datasets.length ? <div className="dataset-grid">{datasets.map((dataset) => <DatasetCard key={dataset.slug} dataset={dataset} />)}</div> : <div className="empty-state">没有匹配的数据集，试试调整搜索条件。</div>}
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
      {dataset.frequency === "Tick" ? <div className="empty-state">当前演示库仅提供逐笔数据字段字典，暂未准备逐笔记录。</div> : <div className="table-scroll"><table className="data-table"><thead><tr><th>交易日期</th><th>代码</th><th>开盘</th><th>最高</th><th>最低</th><th>收盘</th><th>成交量</th></tr></thead><tbody>{rows.length ? rows.map((row) => <tr key={`${row.symbol}-${row.tradeDate}`}><td>{row.tradeDate}</td><td className="symbol-cell">{row.symbol}</td><td>{Number(row.open).toFixed(2)}</td><td>{Number(row.high).toFixed(2)}</td><td>{Number(row.low).toFixed(2)}</td><td className="price-up">{Number(row.close).toFixed(2)}</td><td>{formatNumber(row.volume)}</td></tr>) : <tr><td className="empty-sample" colSpan="7">当前演示库暂未为这个数据集准备行情记录；字段定义可用于验证接入流程。</td></tr>}</tbody></table></div>}
    </section>
  </main></Layout>;
}
