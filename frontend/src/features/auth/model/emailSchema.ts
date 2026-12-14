import { z } from 'zod';

export const emailSchema = z
  .string()
  .trim()
  .pipe(z.email({ error: 'Enter a valid email' }));
