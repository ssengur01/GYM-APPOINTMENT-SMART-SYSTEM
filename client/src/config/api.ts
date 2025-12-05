import axios, { AxiosError, type InternalAxiosRequestConfig } from 'axios';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api';

// Retry configuration
const MAX_RETRIES = 3;
const RETRY_DELAY = 1000; // 1 second
const RETRY_STATUS_CODES = [408, 429, 500, 502, 503, 504];

interface RetryConfig extends InternalAxiosRequestConfig {
  _retry?: boolean;
  _retryCount?: number;
}

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 30000, // 30 seconds timeout
});

// Request interceptor to add JWT token
apiClient.interceptors.request.use(
  (config: InternalAxiosRequestConfig) => {
    const token = localStorage.getItem('authToken');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Helper function to delay retry
const delay = (ms: number) => new Promise(resolve => setTimeout(resolve, ms));

// Helper function to check if error is retryable
const isRetryableError = (error: AxiosError): boolean => {
  if (!error.response) {
    // Network errors (no response) are retryable
    return true;
  }
  
  // Check if status code is in retryable list
  return RETRY_STATUS_CODES.includes(error.response.status);
};

// Response interceptor to handle errors and retries
apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const config = error.config as RetryConfig;
    
    // Handle 401 Unauthorized - redirect to login
    if (error.response?.status === 401) {
      localStorage.removeItem('authToken');
      localStorage.removeItem('user');
      window.location.href = '/login';
      return Promise.reject(error);
    }
    
    // Retry logic for retryable errors
    if (config && isRetryableError(error)) {
      config._retryCount = config._retryCount || 0;
      
      if (config._retryCount < MAX_RETRIES) {
        config._retryCount += 1;
        config._retry = true;
        
        // Calculate exponential backoff delay
        const retryDelay = RETRY_DELAY * Math.pow(2, config._retryCount - 1);
        
        console.log(`Retrying request (attempt ${config._retryCount}/${MAX_RETRIES}) after ${retryDelay}ms...`);
        
        await delay(retryDelay);
        
        return apiClient(config);
      }
    }
    
    // Enhance error with Turkish messages
    if (error.response) {
      // Server responded with error status
      const status = error.response.status;
      const data = error.response.data as any;
      
      // If backend provides Turkish message, use it
      if (data?.message) {
        error.message = data.message;
      } else {
        // Provide default Turkish error messages
        switch (status) {
          case 400:
            error.message = data?.title || 'Geçersiz istek. Lütfen girdiğiniz bilgileri kontrol edin.';
            break;
          case 403:
            error.message = 'Bu işlem için yetkiniz bulunmamaktadır.';
            break;
          case 404:
            error.message = 'İstenen kaynak bulunamadı.';
            break;
          case 408:
            error.message = 'İstek zaman aşımına uğradı. Lütfen tekrar deneyin.';
            break;
          case 409:
            error.message = 'Bu işlem çakışma nedeniyle gerçekleştirilemedi.';
            break;
          case 429:
            error.message = 'Çok fazla istek gönderildi. Lütfen bir süre bekleyin.';
            break;
          case 500:
            error.message = 'Sunucu hatası oluştu. Lütfen daha sonra tekrar deneyin.';
            break;
          case 502:
            error.message = 'Sunucu geçici olarak kullanılamıyor. Lütfen tekrar deneyin.';
            break;
          case 503:
            error.message = 'Servis şu anda kullanılamıyor. Lütfen daha sonra tekrar deneyin.';
            break;
          case 504:
            error.message = 'Sunucu zaman aşımına uğradı. Lütfen tekrar deneyin.';
            break;
          default:
            error.message = `Bir hata oluştu (${status}). Lütfen tekrar deneyin.`;
        }
      }
    } else if (error.request) {
      // Request was made but no response received (network error)
      if (error.code === 'ECONNABORTED') {
        error.message = 'İstek zaman aşımına uğradı. Lütfen internet bağlantınızı kontrol edin.';
      } else if (error.code === 'ERR_NETWORK') {
        error.message = 'Ağ bağlantısı hatası. Lütfen internet bağlantınızı kontrol edin.';
      } else {
        error.message = 'Sunucuya bağlanılamadı. Lütfen internet bağlantınızı kontrol edin.';
      }
    } else {
      // Something else happened
      error.message = 'Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.';
    }
    
    return Promise.reject(error);
  }
);

export default apiClient;
