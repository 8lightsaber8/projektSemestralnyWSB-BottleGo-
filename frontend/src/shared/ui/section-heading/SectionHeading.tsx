import type { ReactNode } from 'react';

import { cn } from '@/shared/lib/cn';

import styles from './SectionHeading.module.css';

export type SectionHeadingProps = {
  title: string;
  subtitle?: string;
  action?: ReactNode;
  className?: string;
};

export function SectionHeading(props: SectionHeadingProps) {
  const { title, subtitle, action, className } = props;

  const headingClassName = cn(styles.heading, className);

  return (
    <div className={headingClassName}>
      <div className={styles.text}>
        <h2 className={styles.title}>{title}</h2>
        {subtitle && <p className={styles.subtitle}>{subtitle}</p>}
      </div>
      {action && <div className={styles.action}>{action}</div>}
    </div>
  );
}
