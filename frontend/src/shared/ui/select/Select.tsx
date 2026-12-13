import type { ComponentProps, ReactNode } from 'react';

import { cn } from '@/shared/lib/cn';
import { controlStyles, Field, type FieldProps, useField } from '@/shared/ui/field';

import styles from './Select.module.css';

export type SelectProps = ComponentProps<'select'> &
  Omit<FieldProps, 'children' | 'id'> & {
    children: ReactNode;
  };

export function Select(props: SelectProps) {
  const { children, id, label, hint, error, className, hideLabel, labelAction, ...rest } = props;

  const { elementId: selectId, describedBy, isInvalid } = useField({ id, hint, error });

  const selectClassName = cn(controlStyles.control, styles.select, className);

  return (
    <Field id={selectId} label={label} hint={hint} error={error} hideLabel={hideLabel} labelAction={labelAction}>
      <select
        id={selectId}
        className={selectClassName}
        aria-invalid={isInvalid}
        aria-describedby={describedBy}
        {...rest}
      >
        {children}
      </select>
    </Field>
  );
}
