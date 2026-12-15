import { useMemo, useState } from "react";
import { Link } from "react-router-dom";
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

const plans = [
  {
    id: "core",
    label: "量化核心包",
    price: "239",
    originalPrice: "299",
    description: "面向 A 股量化研究的基础年度方案。",
    history: "15 年历史数据（方案展示）",
    items: ["股票日 / 周 / 月与分钟行情", "ETF、可转债及常用研究数据", "CSV / JSON 接口样例"],
    featured: false
  },
  {
    id: "pro",
    label: "量化进阶包",
    price: "399",
    originalPrice: "559",
    description: "在核心研究基础上，扩展到更多市场。",
    history: "20 年历史数据（方案展示）",
    items: ["包含量化核心包展示内容", "港股、美股及期货期权数据", "机构持仓与新闻事件数据"],
    featured: true
  }
];

export function PricingPage() {
  const [selectedPlan, setSelectedPlan] = useState("");

  return <Layout><main className="page-shell">
    <div className="page-intro centered-intro"><SectionLabel>产品与价格</SectionLabel><h1>选择适合你的研究方案。</h1><p>按数据覆盖范围选择年度套餐，之后可随需求升级。</p></div>
    <div className="pricing-grid">{plans.map((plan) => <article className={plan.featured ? "plan-card featured" : "plan-card"} key={plan.id}>
      {plan.featured && <div className="plan-ribbon">推荐方案</div>}
      <span className="plan-label">{plan.label}</span>
      <p className="plan-description">{plan.description}</p>
      <div className="plan-price"><strong>¥{plan.price}</strong><span>/ 年</span><del>¥{plan.originalPrice}</del></div>
      <div className="plan-history">{plan.history}</div>
      <ul>{plan.items.map((item) => <li key={item}><span>✓</span>{item}</li>)}</ul>
      <button className={plan.featured ? "button button-lime" : "button button-outline"} type="button" onClick={() => setSelectedPlan(plan.id)}>选择此方案 <span>↗</span></button>
    </article>)}</div>
    <div className="pricing-notice" role="status" aria-live="polite">
      {selectedPlan ? `已选择${plans.find((plan) => plan.id === selectedPlan).label}。当前为演示版本，暂未开放下单或支付。` : "展示价格与套餐内容仅供页面演示；当前服务只提供少量模拟数据，不会产生订单或扣款。"}
    </div>
    <section className="pricing-sample"><div><SectionLabel>先从样本开始</SectionLabel><h2>先看看数据，再决定研究方案。</h2><p>浏览现有演示数据集、字段字典与 CSV 样本。</p></div><Link className="button button-lime" to="/catalog">浏览数据目录 <span>↗</span></Link></section>
  </main></Layout>;
}
