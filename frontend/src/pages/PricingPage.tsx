import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { Layout, SectionLabel } from "../site-layout";
import { formatMoney } from "../lib/format";
import { planKindLabel } from "../lib/orders";
import { OfferChannel } from "../lib/enums";
import { useEscapeKey } from "../hooks/use-escape-key";
import { redirectToSsoLogin } from "../lib/sso-login";

// 打包类商品名里常带「（打包）」，与右侧的「打包」角标重复，展示时去掉后缀只留角标
const offerName = (offer) => (offer.bundle ? offer.name.replace(/（打包）/g, "").trim() : offer.name);

const badges = [
  ["数据库免维护", "每日增量同步"],
  ["多种格式", "Parquet / DuckDB / CSV"],
  ["含退市股", "消除幸存者偏差"],
  ["API 在线查询", "脚本 / Agent 直接取数"]
];

const channelNotes = {
  download: {
    title: "A 股从来不是孤岛",
    lines: [
      "隔夜外盘怎么收、大宗怎么走、汇率怎么动 —— 很多事，在 A 股开盘前就已经定了。",
      "只盯一个市场，你看到的是结果；原因在更早、更远的地方。",
      "所以全球股指 / 期货 / 外汇 / 宏观这一层直接放进套餐，不另外收钱。"
    ]
  },
  api: {
    title: "要哪段拿哪段，不用先下载整包",
    lines: [
      "一行代码取数，每天的增量自动跟上；要整段历史，接口直接给下载链接。",
      "一次取不完会返回书签，接着取就行 —— 一行不少。",
      "API 方案包含对应套餐的全部下载权益，下载与查询一次买齐。"
    ]
  }
};

function PlanIcon({ id }) {
  const paths = {
    pkg_core: <><path d="M4 20V10M10 20V4M16 20v-7M22 20H2" /></>,
    pkg_pro: <><path d="M12 3 2 8l10 5 10-5-10-5z" /><path d="m2 13 10 5 10-5" /><path d="m2 18 10 5 10-5" opacity=".55" /></>,
    api_basic: <><path d="m8 9-3 3 3 3M16 9l3 3-3 3M13 5l-2 14" /></>,
    api_pro: <><path d="m8 9-3 3 3 3M16 9l3 3-3 3M13 5l-2 14" /><circle cx="20" cy="4" r="2" /></>
  };
  return <div className="plan-icon"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">{paths[id] ?? paths.pkg_core}</svg></div>;
}

function DetailModal({ offer, onClose }) {
  useEscapeKey(true, onClose);

  const lines = offer.detail?.length ? offer.detail : offer.features ?? [];
  return <div className="modal-backdrop" onClick={onClose} role="presentation">
    <div className="offer-modal" role="dialog" aria-modal="true" aria-label={`${offer.name} 明细`} onClick={(event) => event.stopPropagation()}>
      <div className="offer-modal-head"><b>{offer.name} · 包含明细</b><button type="button" className="modal-close" onClick={onClose} aria-label="关闭">✕</button></div>
      <div className="offer-modal-body">
        <p className="modal-lead">{offer.description}</p>
        {lines.length > 0 ? <ul>{lines.map((line) => <li key={line}><span>✓</span>{line}</li>)}</ul> : <p className="modal-lead">该数据集的详细字段可在数据目录页查看。</p>}
        <div className="modal-foot"><span>{offer.coverage}</span><strong>{formatMoney(offer.price)} <small>{offer.billing}</small></strong></div>
      </div>
    </div>
  </div>;
}

function PlanCard({ plan, onBuy, onDetail }) {
  return <article className={plan.featured ? "plan-card featured" : "plan-card"}>
    {plan.tag && <div className="plan-ribbon">{plan.tag}</div>}
    <PlanIcon id={plan.id} />
    <span className="plan-label">{planKindLabel(plan.kind)}</span>
    <h2 className="plan-name">{plan.name}</h2>
    <p className="plan-description">{plan.description}</p>
    <div className="plan-promo">{plan.originalPrice ? <><s>原价 {formatMoney(plan.originalPrice)}</s><b>限时特惠</b></> : <span>&nbsp;</span>}</div>
    <div className="plan-price"><strong>{formatMoney(plan.price)}</strong><span>{plan.billing}</span></div>
    {plan.monthlyNote && <div className="plan-per">{plan.monthlyNote}</div>}
    {plan.historyNote && <div className="plan-history">{plan.historyNote}</div>}
    <button className={plan.featured ? "button button-lime" : "button button-outline"} type="button" onClick={() => onBuy(plan.id)}>
      {plan.channel === OfferChannel.api ? "订阅方案" : "购买年付"} <span>↗</span>
    </button>
    <ul className="plan-features">{(plan.features ?? []).map((item) => <li key={item}><span>✓</span>{item}</li>)}</ul>
    {(plan.detail?.length ?? 0) > 0 && <button className="plan-more" type="button" onClick={() => onDetail(plan)}>查看包含什么 ▾</button>}
  </article>;
}

export default function PricingPage() {
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  const [catalog, setCatalog] = useState(null);
  const [loadError, setLoadError] = useState("");
  const [channel, setChannel] = useState(OfferChannel.download);
  const [query, setQuery] = useState("");
  const [category, setCategory] = useState("全部");
  const [cart, setCart] = useState([]);
  const [quote, setQuote] = useState(null);
  const [quoteState, setQuoteState] = useState("idle");
  const [detail, setDetail] = useState(null);
  const quoteId = useRef(0);

  const loadCatalog = useCallback(() => {
    setLoadError("");
    apiRequest("/offers").then(setCatalog).catch((error) => setLoadError(error.message));
  }, []);
  useEffect(loadCatalog, [loadCatalog]);

  useEffect(() => {
    const current = ++quoteId.current;
    if (cart.length === 0) { setQuote(null); setQuoteState("idle"); return undefined; }
    setQuoteState("loading");
    const timer = setTimeout(() => {
      apiRequest("/orders/quote", { method: "POST", body: JSON.stringify({ offerIds: cart }) })
        .then((result) => { if (current === quoteId.current) { setQuote(result); setQuoteState("ready"); } })
        .catch((error) => { if (current === quoteId.current) { setQuote({ error: error.message }); setQuoteState("error"); } });
    }, 200);
    return () => { clearTimeout(timer); quoteId.current++; };
  }, [cart, isAuthenticated]);

  const packages = useMemo(() => (catalog?.packages ?? []).filter((x) => x.channel === channel), [catalog, channel]);
  const items = useMemo(() => {
    const all = catalog?.items ?? [];
    const q = query.trim().toLowerCase();
    return all.filter((x) => (category === "全部" || x.category === category)
      && (!q || `${x.name} ${x.description} ${x.category} ${x.coverage}`.toLowerCase().includes(q)));
  }, [catalog, query, category]);
  const groups = useMemo(() => (catalog?.categories ?? [])
    .map((name) => [name, items.filter((x) => x.category === name)])
    .filter(([, rows]) => rows.length > 0), [catalog, items]);

  const toggle = (id) => setCart((current) => current.includes(id) ? current.filter((x) => x !== id) : [...current, id]);
  const goCheckout = (ids) => navigate(`/checkout?offer=${encodeURIComponent(ids.join(","))}`);
  const onCartGo = () => {
    if (!isAuthenticated) { void redirectToSsoLogin(`/checkout?offer=${cart.join(",")}`); return; }
    else goCheckout(cart);
  };
  const checkoutEnabled = quoteState === "ready" && !quote?.alreadyOwned?.length && !quote?.error;

  return <Layout><main className="page-shell pricing-page">
    <div className="page-intro centered-intro"><SectionLabel>产品与价格</SectionLabel><h1>从逐笔行情，到可复现的研究。</h1><p>先选年度方案，也可以按需要只买单项数据。所有价格均为演示数据。</p></div>

    <div className="pricing-badges">{badges.map(([bold, text]) => <span className="pricing-badge" key={bold}><b>{bold}</b> · {text}</span>)}</div>

    <div className="channel-tabs" role="tablist" aria-label="购买类型">
      <button type="button" role="tab" aria-selected={channel === OfferChannel.download} className={channel === OfferChannel.download ? "on" : ""} onClick={() => setChannel(OfferChannel.download)}>量化数据</button>
      <button type="button" role="tab" aria-selected={channel === OfferChannel.api} className={channel === OfferChannel.api ? "on" : ""} onClick={() => setChannel(OfferChannel.api)}>API 与查询</button>
    </div>

    {loadError && <div className="pricing-notice error">商品目录加载失败：{loadError} <button type="button" onClick={loadCatalog}>重试</button></div>}
    {!catalog && !loadError && <div className="empty-state">正在加载商品目录…</div>}

    {catalog && <>
      <section className="pricing-section">
        <div className="pricing-section-head"><h2>选一个方案</h2><span>年付 · 含一年每日更新</span></div>
        <div className="pricing-grid">{packages.map((plan) => <PlanCard key={plan.id} plan={plan} onBuy={(id) => goCheckout([id])} onDetail={setDetail} />)}</div>
        <p className="pricing-note">方案均为年付，到期续费恢复更新。已购买单项数据的账号，购买方案时会自动抵扣此前付过的金额。</p>
      </section>

      <section className="pricing-callout">
        <h2>{channelNotes[channel].title}</h2>
        {channelNotes[channel].lines.map((line) => <p key={line}>{line}</p>)}
      </section>

      <section className="pricing-section catalog-section" id="catalog">
        <div className="pricing-section-head"><h2>单项数据目录</h2><span>{items.length} 项 · 一次付费，单项全历史</span></div>
        <div className="catalog-tools">
          <label className="search-field catalog-search"><span>⌕</span><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="搜索数据集、字段或市场…" /></label>
          <div className="catalog-filters">
            {["全部", ...catalog.categories].map((name) => <button type="button" key={name} className={category === name ? "filter-pill on" : "filter-pill"} onClick={() => setCategory(name)}>{name}</button>)}
          </div>
        </div>

        {groups.length === 0 && <div className="empty-state">没有匹配的数据集，试试换个关键词。</div>}
        {groups.map(([name, rows]) => <div className="offer-group" key={name}>
          <h3>{name} <small>{rows.length} 项</small></h3>
          <div className="offer-table-wrap"><table className="offer-table">
            <thead><tr><th>数据集</th><th>说明</th><th>覆盖</th><th>购买</th></tr></thead>
            <tbody>{rows.map((offer) => <tr key={offer.id} className={cart.includes(offer.id) ? "picked" : ""}>
              <td className="offer-title">
                <label className="pick" title="勾选可以一次买多个"><input type="checkbox" checked={cart.includes(offer.id)} onChange={() => toggle(offer.id)} aria-label={`选择 ${offer.name}`} /></label>
                <span className="offer-name">{offerName(offer)}</span>
                {offer.exclusive && <span className="offer-mark">独家</span>}
                {offer.bundle && <span className="offer-mark bundle">打包</span>}
                {(offer.detail?.length ?? 0) > 0 && <button type="button" className="detail-link" onClick={() => setDetail(offer)}>明细 ▾</button>}
              </td>
              <td className="offer-desc">{offer.description}</td>
              <td className="offer-year">{offer.coverage}</td>
              <td className="offer-buy"><button type="button" className="buy-btn" onClick={() => goCheckout([offer.id])}>{formatMoney(offer.price)} 购买</button></td>
            </tr>)}</tbody>
          </table></div>
        </div>)}
      </section>

      <footer className="pricing-footer">
        <p>确认订单后会自动记到当前账号，可在账户页查看订单记录。本站为演示环境，不产生真实付款、发货或权限变更。</p>
        <p>单项：一次付费 · 方案与 API：年付，到期续费恢复更新 · <Link to="/custom-data">需要专属数据？提交定制需求 ↗</Link></p>
      </footer>

      <div className={cart.length ? "cart-bar on" : "cart-bar"}>
        <div className="cart-info"><span>已选 <b>{cart.length}</b> 项 · 实付 <b>{quoteState === "loading" ? "核算中…" : quoteState === "error" ? "核价失败" : quote?.alreadyOwned?.length ? "包含已购商品" : !quote?.signedIn ? "请先登录" : formatMoney(quote?.totalAmount)}</b></span>
          {quoteState === "ready" && quote?.creditAmount > 0 && <small>原价 {formatMoney(quote.listPrice)} · 已购抵扣 {formatMoney(quote.creditAmount)}</small>}
          {(quote?.alreadyOwned?.length ?? 0) > 0 && <small>{quote.alreadyOwned.join("、")} 已拥有，请取消勾选</small>}
          {quoteState === "error" && <small>{quote?.error}</small>}
        </div>
        <button type="button" className="cart-clear" onClick={() => setCart([])}>清空</button>
        <button type="button" className="button button-lime cart-go" disabled={!checkoutEnabled} onClick={onCartGo}>{!isAuthenticated ? "登录后结算" : "去结算"} <span>↗</span></button>
      </div>
    </>}

    {detail && <DetailModal offer={detail} onClose={() => setDetail(null)} />}
  </main></Layout>;
}
