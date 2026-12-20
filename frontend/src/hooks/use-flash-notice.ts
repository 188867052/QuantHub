// 后台页面的短暂提示状态：成功提示与「已复制」反馈都会自动消失。
// 之前每个页面各写一份 setNotice + setTimeout，既重复又不会在卸载时清理定时器。
import { useCallback, useEffect, useRef, useState } from "react";
import type { Dispatch, SetStateAction } from "react";

/** 返回 [提示文案, 显示提示, 直接设置提示]。重复调用会重置消失时间。 */
export function useFlashNotice(timeout = 4000): [string, (message: string) => void, Dispatch<SetStateAction<string>>] {
  const [notice, setNotice] = useState("");
  const timer = useRef(null);

  const flash = useCallback((message) => {
    clearTimeout(timer.current);
    setNotice(message);
    timer.current = setTimeout(() => setNotice(""), timeout);
  }, [timeout]);

  useEffect(() => () => clearTimeout(timer.current), []);
  return [notice, flash, setNotice];
}

/** 返回 [已复制的 key, 标记已复制]，用于把按钮文案临时切换成「已复制」。 */
export function useCopiedKey(timeout = 2000): [string, (key: string) => void] {
  const [copiedKey, setCopiedKey] = useState("");
  const timer = useRef(null);

  const markCopied = useCallback((key) => {
    clearTimeout(timer.current);
    setCopiedKey(key);
    timer.current = setTimeout(() => setCopiedKey(""), timeout);
  }, [timeout]);

  useEffect(() => () => clearTimeout(timer.current), []);
  return [copiedKey, markCopied];
}
