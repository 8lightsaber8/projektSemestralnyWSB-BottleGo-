import type { ReactNode } from 'react';

import { getFieldIds } from './getFieldIds';

import styles from './Field.module.css';

export type FieldProps = {
  children: ReactNode;
  id: string;
  label: string;
  hint?: string;
  error?: string;
};

export function Field(props: FieldProps) {
  const { children, id, label, hint, error } = props;

  const { hintId, errorId } = getFieldIds(id);

  return (
    <div className={styles.field}>
      <label htmlFor={id} className={styles.label}>
        {label}
      </label>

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
