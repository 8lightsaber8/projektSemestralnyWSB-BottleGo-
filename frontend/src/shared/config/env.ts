import { z } from 'zod';

const envSchema = z.object({
  apiUrl: z.url({ protocol: /^https?$/ }).transform(url => url.replace(/\/+$/, '')),
  enableMocks: z.stringbool().default(false),
});

const result = envSchema.safeParse({
  apiUrl: import.meta.env.VITE_API_URL,
  enableMocks: import.meta.env.VITE_ENABLE_MOCKS,
});

if (!result.success) {
  throw new Error(
    `Invalid env: check VITE_API_URL and VITE_ENABLE_MOCKS in frontend/.env.local (see .env.example).\n${z.prettifyError(result.error)}`,
  );
}

export const env = result.data;
