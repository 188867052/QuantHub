/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_API_BASE_URL?: string;
  readonly VITE_GITHUB_REPO?: string;
  readonly VITE_JIRA_BASE_URL?: string;
  readonly VITE_SSO_BASE_URL?: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}
