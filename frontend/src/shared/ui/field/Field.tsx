import type { ReactNode } from 'react';

import { cn } from '@/shared/lib/cn';

import { getFieldIds } from './getFieldIds';

import styles from './Field.module.css';

export type FieldProps = {
  children: ReactNode;
  id: string;
  label: string;
  hint?: string;
  error?: string;
  hideLabel?: boolean;
  labelAction?: ReactNode;
};

export function Field(props: FieldProps) {
  const { children, id, label, hint, error, hideLabel, labelAction } = props;

  const { hintId, errorId } = getFieldIds(id);

  const labelClassName = cn(styles.label, hideLabel && 'visually-hidden');

  const labelElement = (
    <label htmlFor={id} className={labelClassName}>
      {label}
    </label>
  );

  return (
    <div className={styles.field}>
      {labelAction ? (
        <div className={styles.labelRow}>
          {labelElement}
          <div className={styles.labelAction}>{labelAction}</div>
        </div>
      ) : (
        labelElement
      )}

      {children}

      {hint && !error && (
        <p id={hintId} className={styles.hint}>
          {hint}
        </p>
      )}

      {error && (
        <p id={errorId} className={styles.error}>
          {error}
        </p>
      )}
    </div>
  );
}
