import axios, {
  AxiosError,
  AxiosHeaders,
  type InternalAxiosRequestConfig,
} from "axios";

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  withCredentials: true,
});

const unsafeMethods = new Set(["POST", "PUT", "PATCH", "DELETE"]);

let csrfToken: string | null = null;
let csrfPromise: Promise<void> | null = null;

export const initializeCsrf = async () => {
  if (csrfToken) return;

  if (!csrfPromise) {
    csrfPromise = api
      .get<{ token: string }>("/api/user/csrf")
      .then(({ data }) => {
        if (!data.token) {
          throw new Error("The server did not return a CSRF token.");
        }
        csrfToken = data.token;
      })
      .finally(() => {
        csrfPromise = null;
      });
  }

  await csrfPromise;
};

export const resetCsrfToken = () => {
  csrfToken = null;
};

api.interceptors.request.use(async (config) => {
  const method = config.method?.toUpperCase();

  if (method && unsafeMethods.has(method)) {
    await initializeCsrf();

    config.headers = AxiosHeaders.from(config.headers);
    config.headers.set("X-CSRF-TOKEN", csrfToken!);
  }

  return config;
});

const NO_REFRESH_PATHS = [
  "/api/user/login",
  "/api/user/register",
  "/api/user/refresh",
  "/api/user/csrf",
  "/api/user/logout",
];

let refreshPromise: Promise<void> | null = null;
let onSessionExpired: (() => void) | null = null;

export const setSessionExpiredHandler = (handler: () => void) => {
  onSessionExpired = handler;
};

const refreshSession = () => {
  if (!refreshPromise) {
    resetCsrfToken();
    refreshPromise = api
      .post("/api/user/refresh")
      .then(() => {
        resetCsrfToken();
      })
      .catch((error) => {
        onSessionExpired?.();
        throw error;
      })
      .finally(() => {
        refreshPromise = null;
      });
  }
  return refreshPromise;
};

type RetriableConfig = InternalAxiosRequestConfig & { _retried?: boolean };

api.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const original = error.config as RetriableConfig | undefined;
    const url = original?.url ?? "";

    if (
      error.response?.status !== 401 ||
      !original ||
      original._retried ||
      NO_REFRESH_PATHS.some((path) => url.startsWith(path))
    ) {
      return Promise.reject(error);
    }

    original._retried = true;
    try {
      await refreshSession();
    } catch {
      return Promise.reject(error);
    }
    return api(original);
  }
);
