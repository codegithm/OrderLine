import axios, {
  AxiosInstance,
  AxiosError,
  InternalAxiosRequestConfig,
} from "axios";
import { msalInstance, apiTokenRequest } from "@/lib/auth/msalConfig";
import { ApiError } from "@/types/api";

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5000";

// Create axios instance
const apiClient: AxiosInstance = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    "Content-Type": "application/json",
  },
  timeout: 30000,
});

// Request interceptor to add auth token
apiClient.interceptors.request.use(
  async (config: InternalAxiosRequestConfig) => {
    try {
      const accounts = msalInstance.getAllAccounts();
      if (accounts.length > 0) {
        const account = accounts[0];
        const response = await msalInstance.acquireTokenSilent({
          ...apiTokenRequest,
          account,
        });

        if (response.accessToken) {
          config.headers.Authorization = `Bearer ${response.accessToken}`;
        }
      }
    } catch (error) {
      console.error("Failed to acquire token:", error);
      // If silent acquisition fails, try interactive
      try {
        const response = await msalInstance.acquireTokenPopup(apiTokenRequest);
        if (response.accessToken) {
          config.headers.Authorization = `Bearer ${response.accessToken}`;
        }
      } catch (popupError) {
        console.error("Failed to acquire token via popup:", popupError);
      }
    }

    // Add correlation ID for request tracing
    config.headers["X-Correlation-Id"] = generateCorrelationId();

    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response interceptor for error handling
apiClient.interceptors.response.use(
  (response) => response,
  (error: AxiosError<ApiError>) => {
    if (error.response) {
      const apiError: ApiError = {
        title: error.response.data?.title || "An error occurred",
        status: error.response.status,
        detail: error.response.data?.detail,
        errors: error.response.data?.errors,
      };

      // Handle specific status codes
      if (error.response.status === 401) {
        // Unauthorized - redirect to login
        window.location.href = "/";
      } else if (error.response.status === 403) {
        // Forbidden - show access denied
        console.error("Access denied:", apiError);
      } else if (error.response.status === 409) {
        // Conflict - likely concurrency issue
        console.error("Conflict:", apiError);
      }

      return Promise.reject(apiError);
    }

    return Promise.reject({
      title: "Network Error",
      status: 0,
      detail: "Unable to connect to the server",
    } as ApiError);
  }
);

// Generate correlation ID for request tracing
function generateCorrelationId(): string {
  return `${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
}

export default apiClient;

// Helper function to add idempotency key
export function withIdempotencyKey(
  headers: Record<string, string> = {}
): Record<string, string> {
  return {
    ...headers,
    "Idempotency-Key": `${Date.now()}-${Math.random()
      .toString(36)
      .substr(2, 9)}`,
  };
}

// Helper function for conditional requests (ETag)
export function withETag(
  etag: string,
  headers: Record<string, string> = {}
): Record<string, string> {
  return {
    ...headers,
    "If-None-Match": etag,
  };
}
