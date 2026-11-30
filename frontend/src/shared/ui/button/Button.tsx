import type { ComponentProps } from 'react';

import { type ButtonVariant, type ButtonSize, buttonClassName, type ButtonClassNameParams } from './buttonClassName';

export type ButtonProps = ComponentProps<'button'> &
  Omit<ButtonClassNameParams, 'className'> & {
    variant?: ButtonVariant;
    size?: ButtonSize;
    fullWidth?: boolean;
  };

export function Button(props: ButtonProps) {
  const { variant, size, fullWidth, children, className, type = 'button', ...rest } = props;

  const buttonClasses = buttonClassName({ variant, size, fullWidth, className });

  return (
    <button className={buttonClasses} type={type} {...rest}>
      {children}
    </button>
  );
}
