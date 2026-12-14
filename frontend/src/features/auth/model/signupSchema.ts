import { z } from 'zod';

import { emailSchema } from './emailSchema';

export const PASSWORD_MIN_LENGTH = 8;
const FULL_NAME_MIN_LENGTH = 2;

export const signupFormSchema = z.object({
  role: z.enum(['client', 'courier']),
  fullName: z
    .string()
    .trim()
    .min(FULL_NAME_MIN_LENGTH, { error: `Name must be at least ${FULL_NAME_MIN_LENGTH} characters` }),
  email: emailSchema,
  password: z
    .string()
    .min(PASSWORD_MIN_LENGTH, { error: `Password must be at least ${PASSWORD_MIN_LENGTH} characters` }),
  accepted: z.boolean().refine(value => value, { error: 'Accept the Terms of service and Privacy policy' }),
});

export type SignupFormValues = z.infer<typeof signupFormSchema>;
