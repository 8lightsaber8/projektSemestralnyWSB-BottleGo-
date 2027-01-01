import { QueryClient } from '@tanstack/react-query';

import { ApiError } from '@/shared/api';

const MAX_RETRIES = 3;

export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: (failureCount, error) => {
        if (error instanceof ApiError && error.status >= 400 && error.status < 500) {
          return false;
        }

        if (failureCount < MAX_RETRIES) {
          return true;
        }

        return false;
      },
    },
  },
});
