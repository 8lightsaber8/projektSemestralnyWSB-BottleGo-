import type { ComponentProps } from 'react';

import { cn } from '@/shared/lib/cn';

import styles from './Skeleton.module.css';

export type SkeletonProps = Omit<ComponentProps<'div'>, 'children' | 'aria-hidden'>;

export function Skeleton(props: SkeletonProps) {
  const { className, ...rest } = props;

  return <div className={cn(styles.skeleton, className)} {...rest} aria-hidden="true" />;
}
