import { z } from 'zod';

import { emailSchema } from './emailSchema';

export const loginFormSchema = z.object({
  email: emailSchema,
  password: z.string().min(1, { error: 'Enter your password' }),
  remember: z.boolean(),
});

export type LoginFormValues = z.infer<typeof loginFormSchema>;
