import { toast } from 'react-toastify';
import type { ToastOptions } from 'react-toastify';

const defaultOptions: ToastOptions = {
  position: 'top-right',
  autoClose: 3000,
  hideProgressBar: false,
  closeOnClick: true,
  pauseOnHover: true,
  draggable: true,
};

const errorOptions: ToastOptions = {
  ...defaultOptions,
  autoClose: 5000, // Longer duration for errors
};

export const showSuccess = (message: string, options?: ToastOptions) => {
  toast.success(message, { ...defaultOptions, ...options });
};

export const showError = (message: string, options?: ToastOptions) => {
  toast.error(message, { ...errorOptions, ...options });
};

export const showInfo = (message: string, options?: ToastOptions) => {
  toast.info(message, { ...defaultOptions, ...options });
};

export const showWarning = (message: string, options?: ToastOptions) => {
  toast.warning(message, { ...defaultOptions, ...options });
};

/**
 * Enhanced error message extraction with comprehensive Turkish error messages
 * Handles various error formats from API responses and network errors
 */
export const getErrorMessage = (error: any, defaultMessage: string = 'Bir hata oluştu'): string => {
  // Check if error is already a string
  if (typeof error === 'string') {
    return error;
  }

  // Check for API response error message
  if (error.response?.data?.message) {
    return error.response.data.message;
  }

  // Check for API response title (validation errors)
  if (error.response?.data?.title) {
    return error.response.data.title;
  }

  // Check for validation errors array
  if (error.response?.data?.errors) {
    const errors = error.response.data.errors;
    if (typeof errors === 'object') {
      const errorMessages = Object.values(errors).flat();
      if (errorMessages.length > 0) {
        return errorMessages.join(', ');
      }
    }
  }

  // Check for axios error message (enhanced by interceptor)
  if (error.message) {
    return error.message;
  }

  // Check for network errors
  if (error.request && !error.response) {
    return 'Sunucuya bağlanılamadı. Lütfen internet bağlantınızı kontrol edin.';
  }

  // Check for timeout errors
  if (error.code === 'ECONNABORTED') {
    return 'İstek zaman aşımına uğradı. Lütfen tekrar deneyin.';
  }

  // Return default message
  return defaultMessage;
};

/**
 * Show error with automatic retry option
 */
export const showErrorWithRetry = (
  message: string,
  onRetry: () => void,
  options?: ToastOptions
) => {
  toast.error(
    <div>
      <div>{message}</div>
      <button
        onClick={() => {
          toast.dismiss();
          onRetry();
        }}
        style={{
          marginTop: '8px',
          padding: '4px 12px',
          backgroundColor: '#fff',
          color: '#dc3545',
          border: '1px solid #dc3545',
          borderRadius: '4px',
          cursor: 'pointer',
          fontSize: '0.875rem'
        }}
      >
        Tekrar Dene
      </button>
    </div>,
    { ...errorOptions, ...options, autoClose: false }
  );
};

/**
 * Specific error messages for common scenarios
 */
export const ERROR_MESSAGES = {
  // Network errors
  NETWORK_ERROR: 'Ağ bağlantısı hatası. Lütfen internet bağlantınızı kontrol edin.',
  TIMEOUT_ERROR: 'İstek zaman aşımına uğradı. Lütfen tekrar deneyin.',
  SERVER_ERROR: 'Sunucu hatası oluştu. Lütfen daha sonra tekrar deneyin.',
  
  // Authentication errors
  UNAUTHORIZED: 'Bu işlem için yetkiniz bulunmamaktadır.',
  SESSION_EXPIRED: 'Oturumunuzun süresi doldu. Lütfen tekrar giriş yapın.',
  
  // Appointment errors
  APPOINTMENT_NOT_FOUND: 'Randevu bulunamadı. Sayfa yenilenecek.',
  APPOINTMENT_ALREADY_CANCELLED: 'Bu randevu zaten iptal edilmiş.',
  APPOINTMENT_ALREADY_COMPLETED: 'Tamamlanmış randevu iptal edilemez.',
  APPOINTMENT_CREATE_ERROR: 'Randevu oluşturulurken bir hata oluştu.',
  
  // Compensation credit errors
  NO_AVAILABLE_CREDIT: 'Kullanılabilir telafi krediniz bulunmamaktadır.',
  CREDIT_EXPIRED: 'Seçilen telafi kredisinin süresi dolmuş.',
  CREDIT_ALREADY_USED: 'Bu telafi kredisi daha önce kullanılmış.',
  MAX_HOURS_EXCEEDED: 'Maksimum telafi saati limitine ulaşıldı. Yeni telafi kredisi oluşturulamaz.',
  
  // Validation errors
  VALIDATION_ERROR: 'Lütfen tüm gerekli alanları doldurun.',
  INVALID_DATE: 'Geçersiz tarih. Lütfen geçerli bir tarih seçin.',
  INVALID_TIME: 'Geçersiz saat. Lütfen geçerli bir saat seçin.',
  
  // Generic errors
  UNKNOWN_ERROR: 'Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.',
  LOAD_ERROR: 'Veriler yüklenirken bir hata oluştu.',
  SAVE_ERROR: 'Kaydetme işlemi sırasında bir hata oluştu.',
  DELETE_ERROR: 'Silme işlemi sırasında bir hata oluştu.',
};
