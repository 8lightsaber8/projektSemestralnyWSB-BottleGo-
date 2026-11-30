import type { ComponentProps } from 'react';

import { cn } from '@/shared/lib/cn';

import styles from './Button.module.css';

export type ButtonVariant = 'primary' | 'secondary' | 'inverse' | 'inverseOutline';

export type ButtonSize = 'sm' | 'md' | 'lg';

export type ButtonProps = ComponentProps<'button'> & {
  variant?: ButtonVariant;
  size?: ButtonSize;
  fullWidth?: boolean;
};

export function Button(props: ButtonProps) {
  const { variant = 'primary', size = 'md', fullWidth, children, className, type = 'button', ...rest } = props;

  const buttonClassName = cn(styles.button, styles[variant], styles[size], fullWidth && styles.fullWidth, className);

  return (
    <button className={buttonClassName} type={type} {...rest}>
      {children}
    </button>
  );
}
