import type { FormEvent } from 'react';
import { Link } from 'react-router';

import { Button } from '@/shared/ui/button';
import { Checkbox } from '@/shared/ui/checkbox';
import { Form } from '@/shared/ui/form';
import { Input } from '@/shared/ui/input';

import styles from './LoginPage.module.css';

export function LoginPage() {
  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const formData = new FormData(event.currentTarget);
    const data = Object.fromEntries(formData);

    // TODO: connect to API
    console.log(data);
  }

  return (
    <>
      <title>Log in - BottleGo</title>
      <h1>Welcome back</h1>
      <Form onSubmit={handleSubmit}>
        <Input type="email" label="Email" placeholder="you@example.com" autoComplete="email" name="email" required />
        <Input
          type="password"
          label="Password"
          labelAction={
            <Link className={styles.forgotLink} to="/forgot-password">
              Forgot password?
            </Link>
          }
          autoComplete="current-password"
          name="password"
          required
        />
        <Checkbox label="Keep me logged in" name="remember" />
        <Button type="submit" fullWidth>
          Log in
        </Button>
      </Form>
      <p className={styles.note}>Courier? Log in here too - we open the courier panel for courier accounts.</p>
    </>
  );
}
