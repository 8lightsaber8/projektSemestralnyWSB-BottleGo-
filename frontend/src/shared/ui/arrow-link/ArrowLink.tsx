import type { ComponentProps, ReactNode } from 'react';
import { Link } from 'react-router';

import { cn } from '@/shared/lib/cn';

import styles from './ArrowLink.module.css';

export type ArrowLinkProps = ComponentProps<typeof Link> & {
  children: ReactNode;
  to: string;
};

function ArrowIcon() {
  return (
    <svg
      className={styles.icon}
      width="18"
      height="18"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.25"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d="M4 12h15M13 6l6 6-6 6" />
    </svg>
  );
}

export function ArrowLink(props: ArrowLinkProps) {
  const { children, to, className, ...rest } = props;

  const arrowLinkClassName = cn(styles.link, className);

  return (
    <Link to={to} className={arrowLinkClassName} {...rest}>
      {children}
      <ArrowIcon />
    </Link>
  );
}
