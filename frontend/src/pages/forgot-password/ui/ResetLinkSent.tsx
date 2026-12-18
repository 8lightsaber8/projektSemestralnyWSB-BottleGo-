import { useEffect, useRef } from 'react';
import { Link } from 'react-router';

import { ROUTES } from '@/shared/config/routes';

import styles from './ResetLinkSent.module.css';

type ResetLinkSentProps = {
  email: string;
};

export function ResetLinkSent(props: ResetLinkSentProps) {
  const { email } = props;

  const headingRef = useRef<HTMLHeadingElement>(null);

  useEffect(() => {
    headingRef.current?.focus();
  }, []);

  return (
    <div className={styles.message}>
      <h2 ref={headingRef} tabIndex={-1} className={styles.title}>
        Check your inbox
      </h2>
      <p className={styles.text}>
        If an account exists for <strong>{email}</strong>, we sent a link to reset your password.
      </p>
      <Link to={ROUTES.login} className={styles.link}>
        Back to log in
      </Link>
    </div>
  );
}
