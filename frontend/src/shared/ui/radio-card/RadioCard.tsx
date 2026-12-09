import type { ComponentProps } from 'react';

import { cn } from '@/shared/lib/cn';

import styles from './RadioCard.module.css';

export type RadioCardProps = Omit<ComponentProps<'input'>, 'type'> & {
  label: string;
  description: string;
};

export function RadioCard(props: RadioCardProps) {
  const { label, description, className, ...rest } = props;

  return (
    <label className={cn(styles.card, className)}>
      <input type="radio" className={styles.input} {...rest} />

      <span className={styles.content}>
        <span className={styles.label}>{label}</span>
        <span className={styles.description}>{description}</span>
      </span>
    </label>
  );
}
