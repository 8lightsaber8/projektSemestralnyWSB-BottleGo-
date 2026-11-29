import type { ComponentProps } from 'react';
import styles from './Container.module.css';
import { cn } from '@/shared/lib/cn';

export type ContainerProps = ComponentProps<'div'>;

export function Container(props: ContainerProps) {
  const { className, children, ...rest } = props;

  const containerClassName = cn(styles.container, className);

  return (
    <div className={containerClassName} {...rest}>
      {children}
    </div>
  );
}
