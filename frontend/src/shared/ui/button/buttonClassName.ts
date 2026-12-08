import { cn } from '@/shared/lib/cn';

import styles from './Button.module.css';

export type ButtonVariant = 'primary' | 'secondary' | 'outline' | 'inverse' | 'inverseOutline';

export type ButtonSize = 'sm' | 'md' | 'lg';

export type ButtonClassNameParams = {
  variant?: ButtonVariant;
  size?: ButtonSize;
  fullWidth?: boolean;
  className?: string;
};

export function buttonClassName({
  variant = 'primary',
  size = 'md',
  fullWidth,
  className,
}: ButtonClassNameParams): string {
  return cn(styles.button, styles[variant], styles[size], fullWidth && styles.fullWidth, className);
}
