import type { ComponentProps } from 'react';

import { buttonClassName, type ButtonClassNameParams } from './buttonClassName';

export type ButtonProps = ComponentProps<'button'> & Omit<ButtonClassNameParams, 'className'>;

export function Button(props: ButtonProps) {
  const { variant, size, fullWidth, children, className, type = 'button', ...rest } = props;

  const buttonClasses = buttonClassName({ variant, size, fullWidth, className });

  return (
    <button className={buttonClasses} type={type} {...rest}>
      {children}
    </button>
  );
}
