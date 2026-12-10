import type { ComponentProps } from 'react';

import { cn } from '@/shared/lib/cn';
import { controlStyles, Field, type FieldProps, useField } from '@/shared/ui/field';

import styles from './Input.module.css';

export type InputProps = ComponentProps<'input'> & Omit<FieldProps, 'children' | 'id'>;

export function Input(props: InputProps) {
  const { id, label, hint, error, className, hideLabel, labelAction, ...rest } = props;

  const { elementId: inputId, describedBy, isInvalid } = useField({ id, hint, error });

  const inputClassName = cn(controlStyles.control, styles.input, className);

  return (
    <Field id={inputId} label={label} hint={hint} error={error} hideLabel={hideLabel} labelAction={labelAction}>
      <input
        id={inputId}
        className={inputClassName}
        aria-invalid={isInvalid}
        aria-describedby={describedBy}
        {...rest}
      />
    </Field>
  );
}
