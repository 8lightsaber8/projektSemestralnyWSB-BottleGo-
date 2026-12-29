import { http, HttpResponse } from 'msw/http';

import type { TariffDto } from '@/shared/api';
import { env } from '@/shared/config/env';

const TARIFFS: TariffDto[] = [
  {
    id: '14369f00-ca9a-4e70-b679-cdf45ebed165',
    name: 'Basic',
    code: 'BASIC',
    monthlyFeeMinor: 0,
    pickupFeeMinor: 1299,
    minimumItems: 50,
  },
  {
    id: 'e71eb73f-77e5-4dac-a0ff-c096a79b1c70',
    name: 'Plus',
    code: 'PLUS',
    monthlyFeeMinor: 1999,
    pickupFeeMinor: 799,
    minimumItems: 20,
  },
];

export const handlers = [
  http.get(`${env.apiUrl}/api/tariffs`, () => {
    return HttpResponse.json(TARIFFS);
  }),
];
