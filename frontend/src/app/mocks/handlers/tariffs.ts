import { http, HttpResponse } from 'msw/http';

import { env } from '@/shared/config/env';

import { TARIFFS } from '../lib/tariffs';

export const tariffHandlers = [
  http.get(`${env.apiUrl}/api/tariffs`, () => {
    return HttpResponse.json(TARIFFS);
  }),
];
