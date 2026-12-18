import { ROUTES } from '@/shared/config/routes';

import type { SignupFormValues } from '../model/signupSchema';

export function getSignupPath(role: SignupFormValues['role']): string {
  const params = new URLSearchParams({ role });

  return `${ROUTES.signup}?${params.toString()}`;
}
