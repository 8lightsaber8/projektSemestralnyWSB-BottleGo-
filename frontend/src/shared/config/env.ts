import { z } from 'zod';

const envSchema = z.object({
  apiUrl: z.url({ protocol: /^https?$/ }).transform(url => url.replace(/\/+$/, '')),
});

const result = envSchema.safeParse({ apiUrl: import.meta.env.VITE_API_URL });

if (!result.success) {
  throw new Error(
    `Invalid VITE_API_URL: set it in frontend/.env.local (see .env.example).\n${z.prettifyError(result.error)}`,
  );
}

export const env = result.data;
