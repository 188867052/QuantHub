import { useMemo, useState } from "react";
import { Layout, SectionLabel } from "../site-layout.jsx";

const guides = [
  ["研究起步", "如何建立可复现的量化研究环境？", "从目录结构、数据版本到实验记录，搭好一个稳定的研究工作流。", "6 分钟"],
  ["数据基础", "日线、分钟线与 Tick 如何选择？", "按策略周期与研究问题选择合适的行情粒度。", "8 分钟"],
  ["数据质量", "回测前需要检查哪些数据问题？", "缺失值、复权口径和幸存者偏差的基础检查清单。", "10 分钟"],
  ["开发实践", "用 Python 快速读取市场数据", "通过 HTTP 与 pandas 构建轻量级数据验证脚本。", "5 分钟"]
];

export function LearnPage() {
  const [query, setQuery] = useState("");
  const filtered = useMemo(() => guides.filter((guide) => guide.join(" ").toLowerCase().includes(query.toLowerCase())), [query]);
  return <Layout><main className="page-shell">
    <div className="page-intro learn-intro"><SectionLabel>研究指南</SectionLabel><h1>把复杂问题，拆成清晰步骤。</h1><p>围绕数据、量化研究与开发流程的实用笔记。</p><label className="search-field learn-search"><span>⌕</span><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="搜索文章…" /></label></div>
    <div className="guide-grid">{filtered.map(([category, title, description, duration], index) => <article className="guide-card" key={title}><div className="guide-art"><span>0{index + 1}</span><div className={`guide-orbit orbit-${index}`}><i /></div></div><div className="guide-body"><span className="market-chip">{category}</span><h2>{title}</h2><p>{description}</p><div><span>{duration} 阅读</span><span>阅读文章 ↗</span></div></div></article>)}</div>
    {filtered.length === 0 && <div className="empty-state">没有找到相关文章。</div>}
  </main></Layout>;
}
