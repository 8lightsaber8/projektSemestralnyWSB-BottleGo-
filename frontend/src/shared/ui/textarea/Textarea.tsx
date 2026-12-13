import type { ComponentProps } from 'react';

import { cn } from '@/shared/lib/cn';
import { controlStyles, Field, type FieldProps, useField } from '@/shared/ui/field';

import styles from './Textarea.module.css';

export type TextareaProps = ComponentProps<'textarea'> & Omit<FieldProps, 'children' | 'id'>;

export function Textarea(props: TextareaProps) {
  const { id, label, hint, error, className, hideLabel, labelAction, ...rest } = props;

  const { elementId: textareaId, describedBy, isInvalid } = useField({ id, hint, error });

  const textareaClassName = cn(controlStyles.control, styles.textarea, className);

  return (
    <Field id={textareaId} label={label} hint={hint} error={error} hideLabel={hideLabel} labelAction={labelAction}>
      <textarea
        id={textareaId}
        className={textareaClassName}
        aria-invalid={isInvalid}
        aria-describedby={describedBy}
        {...rest}
      />
    </Field>
  );
}
