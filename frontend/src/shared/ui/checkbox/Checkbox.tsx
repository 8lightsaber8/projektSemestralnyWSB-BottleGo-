import type { ComponentProps, ReactNode } from 'react';

import { cn } from '@/shared/lib/cn';
import { useField } from '@/shared/ui/field';

import styles from './Checkbox.module.css';

export type CheckboxProps = Omit<ComponentProps<'input'>, 'type'> & {
  error?: string;
  label: ReactNode;
};

export function Checkbox(props: CheckboxProps) {
  const { error, label, className, id, ...rest } = props;

  const { elementId: inputId, errorId, describedBy, isInvalid } = useField({ id, error });

  return (
    <div className={cn(styles.checkbox, className)}>
      <label className={styles.label}>
        <input
          className={styles.input}
          id={inputId}
          type="checkbox"
          aria-invalid={isInvalid}
          aria-describedby={describedBy}
          {...rest}
        />
        <span className={styles.text}>{label}</span>
      </label>
      {error && (
        <p id={errorId} className={styles.error}>
          {error}
        </p>
      )}
    </div>
  );
}
