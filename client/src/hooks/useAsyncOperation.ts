import { useState, useCallback } from 'react';
import { showError, getErrorMessage } from '../utils/toast';

interface UseAsyncOperationOptions {
  onSuccess?: () => void;
  onError?: (error: any) => void;
  showErrorToast?: boolean;
  errorMessage?: string;
}

interface UseAsyncOperationResult<T> {
  loading: boolean;
  error: string | null;
  execute: (...args: any[]) => Promise<T | undefined>;
  reset: () => void;
}

/**
 * Custom hook for handling async operations with loading and error states
 * Provides consistent error handling and loading state management
 * 
 * @example
 * const { loading, error, execute } = useAsyncOperation(
 *   async (id: number) => await api.delete(`/item/${id}`),
 *   {
 *     onSuccess: () => showSuccess('Deleted successfully'),
 *     errorMessage: 'Failed to delete item'
 *   }
 * );
 */
export function useAsyncOperation<T = any>(
  operation: (...args: any[]) => Promise<T>,
  options: UseAsyncOperationOptions = {}
): UseAsyncOperationResult<T> {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const {
    onSuccess,
    onError,
    showErrorToast = true,
    errorMessage = 'İşlem sırasında bir hata oluştu'
  } = options;

  const execute = useCallback(
    async (...args: any[]): Promise<T | undefined> => {
      setLoading(true);
      setError(null);

      try {
        const result = await operation(...args);
        
        if (onSuccess) {
          onSuccess();
        }
        
        return result;
      } catch (err: any) {
        const errMsg = getErrorMessage(err, errorMessage);
        setError(errMsg);
        
        if (showErrorToast) {
          showError(errMsg);
        }
        
        if (onError) {
          onError(err);
        }
        
        console.error('Async operation error:', err);
        
        return undefined;
      } finally {
        setLoading(false);
      }
    },
    [operation, onSuccess, onError, showErrorToast, errorMessage]
  );

  const reset = useCallback(() => {
    setLoading(false);
    setError(null);
  }, []);

  return {
    loading,
    error,
    execute,
    reset
  };
}

/**
 * Hook for handling data fetching with loading and error states
 * Automatically executes on mount and provides refetch capability
 */
export function useAsyncData<T = any>(
  fetcher: () => Promise<T>,
  options: UseAsyncOperationOptions & { immediate?: boolean } = {}
) {
  const [data, setData] = useState<T | null>(null);
  const { immediate = true, ...asyncOptions } = options;

  const { loading, error, execute, reset } = useAsyncOperation(
    async () => {
      const result = await fetcher();
      setData(result);
      return result;
    },
    asyncOptions
  );

  // Execute immediately on mount if immediate is true
  useState(() => {
    if (immediate) {
      execute();
    }
  });

  const refetch = useCallback(() => {
    return execute();
  }, [execute]);

  return {
    data,
    loading,
    error,
    refetch,
    reset
  };
}
