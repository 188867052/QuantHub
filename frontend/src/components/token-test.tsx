import { useState } from "react";
import { apiRequest } from "../api";
import { formatBeijingTime, formatCount } from "../lib/format";

export interface TokenTestResult {
  valid: boolean;
  message: string;
  email: string | null;
  tokenPrefix?: string | null;
  expiresAtUtc?: string | null;
  matched?: boolean | null;
  dailyLimit?: number;
  todayCalls?: number;
  remainingToday?: number;
}

/** 封装 token 测试请求：loading / result / error，调用方只管传 path 和 body。 */
export function useTokenTest() {
  const [testing, setTesting] = useState(false);
  const [result, setResult] = useState<TokenTestResult | null>(null);
  const [error, setError] = useState("");

  const test = async (path: string, body: object) => {
    setTesting(true);
    setResult(null);
    setError("");
    try {
      setResult(await apiRequest(path, { method: "POST", body: JSON.stringify(body) }));
    } catch (requestError) {
      setError(requestError.message ?? "测试失败");
    } finally {
      setTesting(false);
    }
  };

  const reset = () => { setResult(null); setError(""); };
  return { testing, result, error, test, reset };
}

/** 测试结果展示，后台与会员中心共用；class 用前缀 token-test-，样式两种主题均适配。 */
export function TokenTestResultView({ result, error, testing }: {
  result: TokenTestResult | null; error: string; testing: boolean;
}) {
  if (testing) return <p className="token-test-empty">测试中…</p>;
  if (error) return <p className="token-test-empty token-test-error">{error}</p>;
  if (!result) return null;

  return <div className={"token-test-result " + (result.valid ? "is-valid" : "is-invalid")}>
    <div className="token-test-verdict">
      <span className="token-test-badge">{result.valid ? "测试通过" : "测试失败"}</span>
      <span className="token-test-message">{result.message}</span>
    </div>
    {result.email && <div className="token-test-detail">
      <span>客户邮箱</span><strong>{result.email}</strong>
    </div>}
    {result.tokenPrefix && <div className="token-test-detail">
      <span>Token</span><code>{result.tokenPrefix}…</code>
    </div>}
    {result.expiresAtUtc && <div className="token-test-detail">
      <span>到期时间</span><strong>{formatBeijingTime(result.expiresAtUtc)}</strong>
    </div>}
    {result.matched && <div className="token-test-detail">
      <span>今日调用</span><strong>{formatCount(result.todayCalls ?? 0)} / {(result.dailyLimit ?? 0) > 0 ? formatCount(result.dailyLimit) : "不限"}</strong>
    </div>}
    {result.matched && (result.dailyLimit ?? 0) > 0 && <div className="token-test-detail">
      <span>剩余额度</span><strong>{formatCount(result.remainingToday ?? 0)} 次</strong>
    </div>}
  </div>;
}
