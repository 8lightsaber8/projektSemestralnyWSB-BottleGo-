import type { FormEvent } from 'react';
import { Link } from 'react-router';

import { PASSWORD_MIN_LENGTH } from '@/features/auth';
import { Button } from '@/shared/ui/button';
import { Checkbox } from '@/shared/ui/checkbox';
import { Form } from '@/shared/ui/form';
import { Input } from '@/shared/ui/input';
import { RadioCard } from '@/shared/ui/radio-card';

import styles from './SignupPage.module.css';

export function SignupPage() {
  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const formData = new FormData(event.currentTarget);
    const data = Object.fromEntries(formData);

    // TODO: connect to API
    console.log(data);
  }

  return (
    <>
      <title>Create an account - BottleGo</title>
      <h1>Create an account</h1>

      <Form onSubmit={handleSubmit}>
        <fieldset className={styles.roles}>
          <legend className={styles.legend}>I want to</legend>

          <div className={styles.roleOptions}>
            <RadioCard value="client" label="Return bottles" description="Client account" name="role" defaultChecked />
            <RadioCard value="courier" label="Earn as courier" description="Courier account" name="role" />
          </div>
        </fieldset>

        <Input type="text" label="Full name" autoComplete="name" name="fullName" required />
        <Input type="email" label="Email" placeholder="you@example.com" autoComplete="email" name="email" required />
        <Input
          type="password"
          label="Password"
          minLength={PASSWORD_MIN_LENGTH}
          hint={`At least ${PASSWORD_MIN_LENGTH} characters`}
          autoComplete="new-password"
          name="password"
          required
        />
        <Checkbox
          label={
            <>
              I accept the <Link to="/terms">Terms of service</Link> and <Link to="/privacy">Privacy policy</Link>
            </>
          }
          name="accepted"
          required
        />
        <Button type="submit" fullWidth>
          Create account
        </Button>
      </Form>
    </>
  );
}
