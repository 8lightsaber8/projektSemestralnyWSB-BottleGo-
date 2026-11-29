import type { ComponentProps } from 'react';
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

  const classList = [styles.button, styles[variant], styles[size], fullWidth && styles.fullWidth, className];

  const buttonClassName = classList.filter(value => Boolean(value)).join(' ');

  return (
    <button className={buttonClassName} type={type} {...rest}>
      {children}
    </button>
  );
}
