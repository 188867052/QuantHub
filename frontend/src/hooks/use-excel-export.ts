import { useCallback, useRef, useState } from "react";
import { apiDownload, saveBlob } from "../api";

export interface ExcelExportOptions {
  /** Content-Disposition 没有文件名时使用的兜底名。 */
  fallbackFileName: string;
  /** 下载并保存成功后调用，可读取 X-Export-* 响应头做提示。 */
  onSuccess?: (headers: Headers) => void;
  /** 下载失败时调用，由页面决定提示方式。 */
  onError?: (error: any) => void;
}

/**
 * 导出文件（Excel / CSV）的统一封装：防重复点击、带令牌下载、保存 Blob，
 * 并把结果与错误交回页面处理。页面只需提供接口路径与各自的提示逻辑。
 */
export function useExcelExport() {
  const [exporting, setExporting] = useState(false);
  const busy = useRef(false);

  const exportFile = useCallback(async (path: string, options: ExcelExportOptions) => {
    if (busy.current) return false;
    busy.current = true;
    setExporting(true);
    try {
      const { blob, fileName, headers } = await apiDownload(path);
      saveBlob(blob, fileName || options.fallbackFileName);
      options.onSuccess?.(headers);
      return true;
    } catch (error) {
      options.onError?.(error);
      return false;
    } finally {
      busy.current = false;
      setExporting(false);
    }
  }, []);

  return { exporting, exportFile };
}
