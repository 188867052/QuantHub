import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const money = (value) => `¥${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 2 })}`;
const formatTime = (value) => new Date(value).toLocaleString("zh-CN", { hour12: false });
const kindLabel = (kind) => ({ Package: "套餐", Item: "单品", Dataset: "数据" }[kind] ?? kind);

export default function MyDataPage() {
  const { isAuthenticated, signOut } = useAuth();
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!isAuthenticated) {
      setItems([]);
      setTotal(0);
      return undefined;
    }

    let active = true;
    setLoading(true);
    setError("");
    apiRequest("/orders/my-data")
      .then((result) => {
        if (!active) return;
        setItems(result.items ?? []);
        setTotal(result.total ?? 0);
      })
      .catch((requestError) => {
        if (!active) return;
        if (requestError.status === 401) signOut();
        else setError(requestError.message);
      })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [isAuthenticated, signOut]);

  return <main className="member-page my-data-page">
    <div className="my-data-heading">
      <SectionLabel>MEMBER CENTER · DATA</SectionLabel>
      <h1>我的数据</h1>
      <p>这里汇总当前账户已确认订单中的数据产品和套餐。</p>
    </div>
    <div className="my-data-notice">当前订单为演示订单；本模块展示已购记录，不代表已开通实际下载或 API 权限。</div>
    {!isAuthenticated && <div className="empty-state">登录后可查看已购数据。<Link to={`/account?next=${encodeURIComponent("/my-data")}`}>去登录 ↗</Link></div>}
    {error && <div className="inline-error">{error}</div>}
    {loading && <div className="loading-row">正在加载已购数据…</div>}
    {isAuthenticated && !loading && !error && items.length === 0 && (
      <div className="empty-state">还没有已确认的数据订单。<Link to="/pricing">去挑选数据 ↗</Link></div>
    )}
    {isAuthenticated && !loading && !error && items.length > 0 && <>
      <div className="member-data-summary"><span>已购数据产品 / 套餐</span><strong>{total}</strong></div>
      <div className="member-data-grid">
        {items.map((item) => <article className="member-data-card" key={item.offerId}>
          <div className="member-data-card-top">
            <span className="member-data-category">{item.category}</span>
            <span className="member-data-kind">{kindLabel(item.kind)}</span>
          </div>
          <h2>{item.name}</h2>
          <p className="member-data-description">{item.description || "已购买的数据产品。"}</p>
          <div className="member-data-coverage"><span>覆盖范围</span><strong>{item.coverage || "—"}</strong></div>
          <div className="member-data-card-foot">
            <span>订单 {item.orderNo}</span>
            <strong>{money(item.price)}</strong>
          </div>
          <div className="member-data-card-bottom">
            <time dateTime={item.purchasedAtUtc}>购买于 {formatTime(item.purchasedAtUtc)}</time>
            <Link to={item.channel === "api" ? "/docs" : "/catalog"}>
              {item.channel === "api" ? "查看 API 文档 ↗" : "浏览数据目录 ↗"}
            </Link>
          </div>
        </article>)}
      </div>
    </>}
  </main>;
}
