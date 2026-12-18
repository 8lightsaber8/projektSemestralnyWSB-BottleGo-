import { Link } from 'react-router';

import { ROUTES } from '@/shared/config/routes';
import { cn } from '@/shared/lib/cn';

import styles from './Logo.module.css';

function LogoIcon() {
  return (
    <svg aria-hidden width="32" height="32" viewBox="0 0 32 32" fill="none">
      <rect width="32" height="32" rx="4" fill="var(--color-primary)" />
      <path
        d="M14 7h4v3.5l2.5 3.5V24a2 2 0 0 1-2 2h-5a2 2 0 0 1-2-2V14L14 10.5V7Z"
        stroke="var(--color-text-inverse)"
        strokeWidth="1.75"
        strokeLinejoin="round"
      />
      <path d="M11.5 17.5h9" stroke="var(--color-text-inverse)" strokeWidth="1.75" strokeLinecap="round" />
    </svg>
  );
}

export type LogoTone = 'default' | 'inverse';

export type LogoProps = {
  className?: string;
  tone?: LogoTone;
  withIcon?: boolean;
};

export function Logo(props: LogoProps) {
  const { className, tone = 'default', withIcon = true } = props;

  const logoClassName = cn(styles.logo, styles[tone], className);

  return (
    <Link to={ROUTES.home} className={logoClassName}>
      {withIcon && <LogoIcon />}
      <span className={styles.text}>BottleGo</span>
    </Link>
  );
}
