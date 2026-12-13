import type { ComponentProps } from 'react';

import { cn } from '@/shared/lib/cn';

import styles from './Form.module.css';

export type FormProps = ComponentProps<'form'>;

export function Form(props: FormProps) {
  const { className, children, ...rest } = props;

  const formClassName = cn(styles.form, className);

  return (
    <form className={formClassName} {...rest}>
      {children}
    </form>
  );
}
