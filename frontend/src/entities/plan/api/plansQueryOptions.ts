import { queryOptions } from '@tanstack/react-query';

import { apiClient, type TariffDto } from '@/shared/api';

import { toPlans } from '../lib/toPlans';

export const plansQueryOptions = queryOptions({
  queryKey: ['plans'],
  queryFn: async ({ signal }) => {
    const tariffs = await apiClient.get<TariffDto[]>('/api/tariffs', { signal });
    return toPlans(tariffs);
  },
  staleTime: 1000 * 60 * 5,
});
