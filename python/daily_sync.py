#!/usr/bin/env python3
"""Tushare ``daily`` (doc_id=27, A股日线行情) sync task, written in Python.

This script is launched by the .NET sync job ``tushare.daily`` (see
``Services/Sync/Jobs/DailyQuoteSyncJob.cs``). It uses ``pyodbc`` to talk to
SQL Server (same database as the .NET host).

Configuration is passed through environment variables (never command-line args,
so the Tushare token never appears in process listings):

    QDC_TUSHARE_TOKEN        Tushare token (required)
    QDC_TUSHARE_BASE_URL     Tushare HTTP endpoint, e.g. https://api.886018.xyz
    QDC_TUSHARE_PAGE_LIMIT   rows per request (default 6000)
    QDC_TUSHARE_TIMEOUT      per-request timeout in seconds (default 60)
    QDC_DB_CONNECTION        SQL Server connection string (required)
    QDC_DAILY_DAYS           number of most recent trading days (default 5)
    QDC_DAILY_START_DATE     optional explicit range start, YYYYMMDD
    QDC_DAILY_END_DATE       optional explicit range end, YYYYMMDD
    QDC_DAILY_MAX_REQUESTS   hard cap on HTTP requests (default 120)

stdout is a stream of JSON lines consumed by the .NET runner:

    {"level": "INFO", "message": "..."}
    ...
    {"event": "result", "rows": 1234, "days": 5, "requests": 5}

The process exits 0 on success and 1 on failure (with an ERROR log line).
"""

import datetime as _dt
import json
import os
import sys
import time
import urllib.error
import urllib.request

try:
    import pyodbc
except ImportError:
    pyodbc = None

API_NAME = "daily"
TABLE = "DailyQuotes"
COLUMNS = [
    "TsCode", "TradeDate", "Open", "High", "Low", "Close", "PreClose",
    "Change", "PctChg", "Vol", "Amount", "AhVol", "AhAmount", "SyncedAtUtc",
]
NUMERIC = {
    "open", "high", "low", "close", "pre_close", "change", "pct_chg",
    "vol", "amount", "ah_vol", "ah_amount",
}


def emit(level, message):
    print(json.dumps({"level": level, "message": message}, ensure_ascii=False), flush=True)


def info(message):
    emit("INFO", message)


def warn(message):
    emit("WARN", message)


def error(message):
    emit("ERROR", message)


def die(message):
    error(message)
    sys.exit(1)


def env_int(name, default, low, high):
    raw = os.environ.get(name, "").strip()
    try:
        value = int(raw) if raw else default
    except ValueError:
        value = default
    return max(low, min(high, value))


def utc_now_text():
    now = _dt.datetime.now(_dt.timezone.utc)
    return now.strftime("%Y-%m-%d %H:%M:%S.") + f"{now.microsecond:06d}0"


def compact(date):
    return date.strftime("%Y%m%d")


def config():
    token = os.environ.get("QDC_TUSHARE_TOKEN", "").strip()
    base_url = os.environ.get("QDC_TUSHARE_BASE_URL", "").strip().rstrip("/")
    db_conn = os.environ.get("QDC_DB_CONNECTION", "").strip()
    if not token:
        die("Tushare token 未配置（QDC_TUSHARE_TOKEN）。")
    if not base_url:
        die("Tushare 接口地址未配置（QDC_TUSHARE_BASE_URL）。")
    if not db_conn:
        die("SQL Server 连接字符串未配置（QDC_DB_CONNECTION）。")
    if pyodbc is None:
        die("缺少 pyodbc 依赖，请先安装 pyodbc 与 Microsoft ODBC Driver 17/18 for SQL Server。")
    return {
        "token": token,
        "base_url": base_url,
        "db_conn": db_conn,
        "limit": env_int("QDC_TUSHARE_PAGE_LIMIT", 6000, 1, 10000),
        "timeout": env_int("QDC_TUSHARE_TIMEOUT", 60, 5, 300),
        "days": env_int("QDC_DAILY_DAYS", 5, 1, 60),
        "max_requests": env_int("QDC_DAILY_MAX_REQUESTS", 120, 1, 1000),
        "start": os.environ.get("QDC_DAILY_START_DATE", "").strip(),
        "end": os.environ.get("QDC_DAILY_END_DATE", "").strip(),
    }


def workdays_between(start, end):
    """Fallback when the local TradeCals table has no data: Monday..Friday."""
    cur = _dt.datetime.strptime(start, "%Y%m%d").date()
    last = _dt.datetime.strptime(end, "%Y%m%d").date()
    out = []
    while cur <= last:
        if cur.weekday() < 5:
            out.append(compact(cur))
        cur += _dt.timedelta(days=1)
    return out


def trading_days(conn, cfg):
    today = _dt.date.today()
    explicit = cfg["start"] and cfg["end"]
    if explicit:
        start, end = cfg["start"], cfg["end"]
        if len(start) != 8 or len(end) != 8 or not start.isdigit() or not end.isdigit() or start > end:
            die(f"同步日期区间无效：{start} ~ {end}（应为 YYYYMMDD 且开始不晚于结束）。")
        info(f"使用显式日期区间 {start} ~ {end}。")
    else:
        start, end = compact(today - _dt.timedelta(days=45)), compact(today)
        info(f"默认同步最近 {cfg['days']} 个交易日（日历扫描区间 {start} ~ {end}）。")

    try:
        rows = conn.execute(
            "SELECT [CalDate] FROM [TradeCals] "
            "WHERE [Exchange]='SSE' AND [IsOpen]='1' AND [CalDate] >= ? AND [CalDate] <= ? "
            "ORDER BY [CalDate]", (start, end),
        ).fetchall()
        days = [r[0] for r in rows]
    except Exception as exc:
        warn(f"读取交易日历失败（{exc}），回退到工作日推断。")
        days = []

    if days:
        info(f"交易日历命中 {len(days)} 个交易日。")
        if not explicit:
            days = days[-cfg["days"]:]
    else:
        days = workdays_between(start, end)
        if not explicit:
            days = days[-cfg["days"]:]
        warn(f"本地交易日历无数据，按周一至周五推断出 {len(days)} 个交易日。")

    if not days:
        die("没有可同步的交易日。")
    return days


# Requests are buffered and flushed into [TushareApiCalls] when the process exits.
API_CALLS = []


def record_api_call(success, rows, duration_ms, error):
    API_CALLS.append({
        "success": 1 if success else 0,
        "rows": rows,
        "duration_ms": duration_ms,
        "called_at": utc_now_text() + "+00:00",
        "called_at_ms": int(time.time() * 1000),
        "error": error,
    })


def flush_api_calls(db_conn):
    """Persist the call counter so the Token 管理 page includes Python sync calls."""
    if not API_CALLS:
        return
    try:
        writer = open_db(db_conn)
        try:
            writer.executemany(
                "INSERT INTO [TushareApiCalls] ([ApiName], [Source], [Success], [Rows], [DurationMs],"
                " [CalledAtUtc], [CalledAtUnixMs], [ErrorMessage]) VALUES (?, ?, ?, ?, ?, ?, ?, ?)",
                [(API_NAME, "python-daily-sync", call["success"], call["rows"], call["duration_ms"],
                  call["called_at"], call["called_at_ms"], call["error"]) for call in API_CALLS],
            )
            writer.commit()
        finally:
            writer.close()
    except Exception as exc:  # noqa: BLE001 - call accounting must never fail the sync itself
        warn(f"写入 Tushare 调用统计失败：{exc}")


def post_json(cfg, params):
    payload = {"api_name": API_NAME, "token": cfg["token"], "params": params}
    data = json.dumps(payload, separators=(",", ":")).encode("utf-8")
    req = urllib.request.Request(
        cfg["base_url"], data=data,
        headers={
            "Content-Type": "application/json",
            "User-Agent": "Mozilla/5.0 (Windows NT 10.0; Win64; x64) "
                          "AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
        }, method="POST",
    )
    started = time.monotonic()
    try:
        with urllib.request.urlopen(req, timeout=cfg["timeout"]) as resp:
            body = resp.read().decode("utf-8", errors="replace")
    except Exception as exc:  # noqa: BLE001 - record the failed attempt, then re-raise
        record_api_call(False, 0, int((time.monotonic() - started) * 1000), str(exc)[:2000])
        raise
    try:
        envelope = json.loads(body)
    except ValueError as exc:
        record_api_call(False, 0, int((time.monotonic() - started) * 1000), f"返回非法 JSON：{body[:160]}")
        raise RuntimeError(f"Tushare 返回不是合法 JSON：{body[:160]}") from exc
    record_api_call(True, 0, int((time.monotonic() - started) * 1000), None)
    return envelope


def fetch_day(cfg, day):
    """Fetch every page for one trade_date; returns (fields, items, pages)."""
    fields, items, offset, pages = [], [], 0, 0
    while True:
        params = {"trade_date": day, "limit": cfg["limit"], "offset": offset}
        try:
            envelope = post_json(cfg, params)
        except (urllib.error.URLError, TimeoutError, OSError) as exc:
            raise RuntimeError(f"请求 Tushare daily({day}) 失败：{exc}") from exc

        code = envelope.get("code")
        if code not in (0, None):
            if API_CALLS:
                API_CALLS[-1]["success"] = 0
                API_CALLS[-1]["error"] = f"code={code}"
            raise RuntimeError(
                f"Tushare daily({day}) 返回错误（code={code}）：{envelope.get('msg') or envelope.get('message') or ''}"
            )
        payload = envelope.get("data") or {}
        fields = payload.get("fields") or fields
        page = payload.get("items") or []
        if API_CALLS:
            API_CALLS[-1]["rows"] = len(page)
        items.extend(page)
        pages += 1

        has_more = bool(payload.get("has_more"))
        if not has_more and len(page) < cfg["limit"]:
            break
        offset += len(page)
        if len(page) == 0:
            break
        if pages >= 20:
            warn(f"{day} 已达 20 页上限，停止翻页。")
            break
        time.sleep(0.2)
    return fields, items, pages


def cell(row, index, field):
    pos = index.get(field)
    if pos is None or pos >= len(row):
        return None
    value = row[pos]
    if value is None or value == "":
        return None
    if field in NUMERIC:
        try:
            return float(value)
        except (TypeError, ValueError):
            return None
    return str(value)


def to_rows(fields, items, synced_at):
    index = {name: i for i, name in enumerate(fields)}
    unique = {}
    for item in items:
        ts_code = cell(item, index, "ts_code")
        trade_date = cell(item, index, "trade_date")
        if not ts_code or not trade_date:
            continue
        unique[(ts_code, trade_date)] = (
            ts_code, trade_date,
            cell(item, index, "open"), cell(item, index, "high"), cell(item, index, "low"),
            cell(item, index, "close"), cell(item, index, "pre_close"),
            cell(item, index, "change"), cell(item, index, "pct_chg"),
            cell(item, index, "vol"), cell(item, index, "amount"),
            cell(item, index, "ah_vol"), cell(item, index, "ah_amount"), synced_at,
        )
    return list(unique.values())


def make_merge_sql(batch_size):
    cols = ", ".join(f"[{c}]" for c in COLUMNS)
    source_cols = ", ".join(f"S.[{c}]" for c in COLUMNS)
    update_set = ", ".join(f"T.[{c}] = S.[{c}]" for c in COLUMNS[2:])
    values = ", ".join(
        "(" + ", ".join("?" for _ in COLUMNS) + ")" for _ in range(batch_size)
    )
    return (
        "MERGE INTO [DailyQuotes] AS T "
        f"USING (VALUES {values}) AS S ({cols}) "
        "ON T.[TsCode] = S.[TsCode] AND T.[TradeDate] = S.[TradeDate] "
        f"WHEN MATCHED THEN UPDATE SET {update_set} "
        f"WHEN NOT MATCHED THEN INSERT ({cols}) VALUES ({source_cols});"
    )


MERGE_CACHE = {}


def merge_sql(batch_size):
    if batch_size not in MERGE_CACHE:
        MERGE_CACHE[batch_size] = make_merge_sql(batch_size)
    return MERGE_CACHE[batch_size]


def open_db(db_conn):
    """Open a short-lived connection; never hold it while doing HTTP requests."""
    conn = pyodbc.connect(db_conn, timeout=30, autocommit=False)
    return conn


def write_rows(conn, rows):
    if not rows:
        return 0
    # SQL Server VALUES 构造函数单条语句最多 1000 行，按 400 行分块。
    for start in range(0, len(rows), 400):
        chunk = rows[start:start + 400]
        flat = [value for row in chunk for value in row]
        conn.execute(merge_sql(len(chunk)), *flat)
    conn.commit()
    return len(rows)


def main():
    cfg = config()
    info(
        f"启动 Python 同步任务：{API_NAME}（doc_id=27 A股日线行情）→ {TABLE}，"
        f"接口 {cfg['base_url']}，单页 {cfg['limit']} 行，超时 {cfg['timeout']}s。"
    )

    conn = open_db(cfg["db_conn"])
    try:
        exists = conn.execute(
            "SELECT 1 FROM sys.tables WHERE [name] = ?", (TABLE,)
        ).fetchone()
        if not exists:
            die(f"数据表 {TABLE} 不存在，请确认发布包中的迁移脚本已执行。")

        days = trading_days(conn, cfg)
    finally:
        conn.close()
    info(f"待同步交易日：{', '.join(days)}。")

    try:
        total, requests, synced_at = 0, 0, utc_now_text()
        for day in days:
            fields, items, pages = fetch_day(cfg, day)
            requests += pages
            rows = to_rows(fields, items, synced_at)
            writer = open_db(cfg["db_conn"])
            try:
                written = write_rows(writer, rows)
            finally:
                writer.close()
            total += written
            info(f"{day}：接口返回 {len(items)} 行（{pages} 次请求），去重写入 {written} 行。")
            if requests >= cfg["max_requests"]:
                warn(f"已达请求数上限 {cfg['max_requests']}，提前结束本次同步。")
                break
            time.sleep(0.25)

        info(f"同步完成：{len(days)} 个交易日、{requests} 次请求、累计写入 {total} 行。")
        print(json.dumps({"event": "result", "rows": total, "days": len(days), "requests": requests}), flush=True)
    except Exception as exc:  # noqa: BLE001 - surface every failure to the .NET runner
        die(f"Python 同步任务失败：{type(exc).__name__}: {exc}")
    finally:
        flush_api_calls(cfg["db_conn"])


if __name__ == "__main__":
    main()
