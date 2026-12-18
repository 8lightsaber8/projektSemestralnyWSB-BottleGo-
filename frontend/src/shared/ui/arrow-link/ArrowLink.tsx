import type { ComponentProps, ReactNode } from 'react';
import { Link } from 'react-router';

import { cn } from '@/shared/lib/cn';
import { ArrowIcon } from '@/shared/ui/icons';

import styles from './ArrowLink.module.css';

export type ArrowLinkProps = ComponentProps<typeof Link> & {
  children: ReactNode;
  to: string;
};

export function ArrowLink(props: ArrowLinkProps) {
  const { children, to, className, ...rest } = props;

  const arrowLinkClassName = cn(styles.link, className);

  return (
    <Link to={to} className={arrowLinkClassName} {...rest}>
      {children}
      <ArrowIcon className={styles.icon} />
    </Link>
  );
}
