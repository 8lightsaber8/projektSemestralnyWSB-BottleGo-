import { http, HttpResponse } from 'msw/http';

import type { TariffDto } from '@/shared/api';
import { env } from '@/shared/config/env';

const TARIFFS: TariffDto[] = [
  {
    id: '11111111-1111-1111-1111-111111111111',
    name: 'Basic',
    code: 'BASIC',
    monthlyFeeMinor: 0,
    pickupFeeMinor: 1299,
    minimumItems: 50,
  },
  {
    id: '22222222-2222-2222-2222-222222222222',
    name: 'Plus',
    code: 'PLUS',
    monthlyFeeMinor: 1999,
    pickupFeeMinor: 799,
    minimumItems: 20,
  },
];

export const tariffHandlers = [
  http.get(`${env.apiUrl}/api/tariffs`, () => {
    return HttpResponse.json(TARIFFS);
  }),
];
