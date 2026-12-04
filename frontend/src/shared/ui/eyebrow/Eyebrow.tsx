import type { ComponentProps, ReactNode } from 'react';

import { cn } from '@/shared/lib/cn';

import styles from './Eyebrow.module.css';

export type EyebrowTone = 'default' | 'inverse';

export type EyebrowProps = ComponentProps<'p'> & {
  tone?: EyebrowTone;
  children: ReactNode; // required: an eyebrow without text makes no sense
};

export function Eyebrow(props: EyebrowProps) {
  const { tone = 'default', className, children, ...rest } = props;

  const eyebrowClassName = cn(styles.eyebrow, styles[tone], className);

  return (
    <p className={eyebrowClassName} {...rest}>
      {children}
    </p>
  );
}
