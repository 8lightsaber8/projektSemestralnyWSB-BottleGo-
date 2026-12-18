import { useForm } from 'react-hook-form';
import { Link } from 'react-router';
import { zodResolver } from '@hookform/resolvers/zod';

import { loginFormSchema, type LoginFormValues } from '@/features/auth';
import { ROUTES } from '@/shared/config/routes';
import { Button } from '@/shared/ui/button';
import { Checkbox } from '@/shared/ui/checkbox';
import { Form } from '@/shared/ui/form';
import { Input } from '@/shared/ui/input';

import styles from './LoginPage.module.css';

export function LoginPage() {
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginFormSchema),
    defaultValues: { email: '', password: '', remember: false },
  });

  function onValid(data: LoginFormValues) {
    // TODO: connect to API
    console.log(data);
  }

  return (
    <>
      <title>Log in - BottleGo</title>
      <h1>Welcome back</h1>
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
        <Input
          type="password"
          label="Password"
          labelAction={
            <Link className={styles.forgotLink} to={ROUTES.forgotPassword}>
              Forgot password?
            </Link>
          }
          autoComplete="current-password"
          required
          error={errors.password?.message}
          {...register('password')}
        />
        <Checkbox label="Keep me logged in" {...register('remember')} />
        <Button type="submit" fullWidth disabled={isSubmitting}>
          Log in
        </Button>
      </Form>
      <p className={styles.note}>Courier? Log in here too - we open the courier panel for courier accounts.</p>
    </>
  );
}
