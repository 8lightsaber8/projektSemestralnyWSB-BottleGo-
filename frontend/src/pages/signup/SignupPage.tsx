import { useForm } from 'react-hook-form';
import { Link, useSearchParams } from 'react-router';
import { zodResolver } from '@hookform/resolvers/zod';

import { PASSWORD_MIN_LENGTH, signupFormSchema, type SignupFormValues } from '@/features/auth';
import { ROUTES } from '@/shared/config/routes';
import { Button } from '@/shared/ui/button';
import { Checkbox } from '@/shared/ui/checkbox';
import { Form } from '@/shared/ui/form';
import { Input } from '@/shared/ui/input';
import { RadioCard } from '@/shared/ui/radio-card';

import styles from './SignupPage.module.css';

const DEFAULT_ROLE: SignupFormValues['role'] = 'client';

function getInitialRole(value: string | null): SignupFormValues['role'] {
  const result = signupFormSchema.shape.role.safeParse(value);

  return result.success ? result.data : DEFAULT_ROLE;
}

export function SignupPage() {
  const [searchParams] = useSearchParams();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<SignupFormValues>({
    resolver: zodResolver(signupFormSchema),
    defaultValues: {
      role: getInitialRole(searchParams.get('role')),
      fullName: '',
      email: '',
      password: '',
      accepted: false,
    },
  });

  function onValid(data: SignupFormValues) {
    // TODO: connect to API
    console.log(data);
  }

  return (
    <>
      <title>Create an account - BottleGo</title>
      <h1>Create an account</h1>

      <Form onSubmit={handleSubmit(onValid)} noValidate>
        <fieldset className={styles.roles}>
          <legend className={styles.legend}>I want to</legend>

          <div className={styles.roleOptions}>
            <RadioCard value="client" label="Return bottles" description="Client account" {...register('role')} />
            <RadioCard value="courier" label="Earn as courier" description="Courier account" {...register('role')} />
          </div>
        </fieldset>

        <Input
          type="text"
          label="Full name"
          autoComplete="name"
          required
          error={errors.fullName?.message}
          {...register('fullName')}
        />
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
          hint={`At least ${PASSWORD_MIN_LENGTH} characters`}
          autoComplete="new-password"
          required
          error={errors.password?.message}
          {...register('password')}
        />
        <Checkbox
          label={
            <>
              I accept the <Link to={ROUTES.terms}>Terms of service</Link> and{' '}
              <Link to={ROUTES.privacy}>Privacy policy</Link>
            </>
          }
          required
          error={errors.accepted?.message}
          {...register('accepted')}
        />
        <Button type="submit" fullWidth disabled={isSubmitting}>
          Create account
        </Button>
      </Form>
    </>
  );
}
