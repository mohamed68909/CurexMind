import axios from 'axios';

const baseURL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5252';

export const apiClient = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json',
  },
});

apiClient.interceptors.request.use((config) => {
  if (typeof window !== 'undefined') {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
  }
  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    if (error.response?.status === 401 && typeof window !== 'undefined') {
      const refreshToken = localStorage.getItem('refreshToken');
      const token = localStorage.getItem('token');

      // Attempt token refresh if available and not retried yet
      if (refreshToken && token && !error.config._retry) {
        error.config._retry = true;
        try {
          const res = await axios.post(`${baseURL}/api/Auth/refresh-token`, {
            token,
            refreshToken,
          });

          if (res.data?.token) {
            localStorage.setItem('token', res.data.token);
            if (res.data.refreshToken) {
              localStorage.setItem('refreshToken', res.data.refreshToken);
            }
            error.config.headers.Authorization = `Bearer ${res.data.token}`;
            return axios(error.config);
          }
        } catch {
          // Token refresh failed -> clear stored credentials
          localStorage.removeItem('token');
          localStorage.removeItem('refreshToken');
          localStorage.removeItem('userName');
        }
      } else {
        // Clear invalid token credentials
        localStorage.removeItem('token');
        localStorage.removeItem('refreshToken');
        localStorage.removeItem('userName');
      }

      // If user is accessing protected routes, redirect to login cleanly
      const currentPath = window.location.pathname;
      if (
        !currentPath.startsWith('/login') &&
        !currentPath.startsWith('/register') &&
        currentPath !== '/' &&
        currentPath !== '/unauthorized'
      ) {
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);
