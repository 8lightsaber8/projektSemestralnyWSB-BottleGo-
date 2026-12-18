import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link } from 'react-router';
import { zodResolver } from '@hookform/resolvers/zod';

import { forgotPasswordFormSchema, type ForgotPasswordFormValues } from '@/features/auth';
import { ROUTES } from '@/shared/config/routes';
import { Button } from '@/shared/ui/button';
import { Form } from '@/shared/ui/form';
import { Input } from '@/shared/ui/input';

import { ResetLinkSent } from './ui/ResetLinkSent';

import styles from './ForgotPasswordPage.module.css';

export function ForgotPasswordPage() {
  const [sentToEmail, setSentToEmail] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<ForgotPasswordFormValues>({
    resolver: zodResolver(forgotPasswordFormSchema),
    defaultValues: { email: '' },
  });

  function onValid(data: ForgotPasswordFormValues) {
    // TODO: connect to API
    setSentToEmail(data.email);
  }

  return (
    <>
      <title>Reset password - BottleGo</title>
      <h1>Reset your password</h1>

      {sentToEmail ? (
        <ResetLinkSent email={sentToEmail} />
      ) : (
        <>
          <p className={styles.intro}>
            Enter the email you signed up with and we will send you a link to set a new password.
          </p>
          <Form onSubmit={handleSubmit(onValid)} noValidate>
            <Input
              type="email"
              label="Email"
              placeholder="you@example.com"
              autoComplete="email"
              required
              error={errors.email?.message}
              {...register('email')}
            />
            <Button type="submit" fullWidth disabled={isSubmitting}>
              Send reset link
            </Button>
          </Form>
          <p className={styles.note}>
            Remembered it?{' '}
            <Link to={ROUTES.login} className={styles.link}>
              Log in
            </Link>
          </p>
        </>
      )}
    </>
  );
}
