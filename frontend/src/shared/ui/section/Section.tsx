import type { ComponentProps } from 'react';

import { cn } from '@/shared/lib/cn';
import { Container } from '@/shared/ui/container';

import styles from './Section.module.css';

export type SectionTone = 'default' | 'subtle' | 'soft' | 'brand' | 'dark';

export type SectionProps = ComponentProps<'section'> & {
  tone?: SectionTone;
};

export function Section(props: SectionProps) {
  const { tone = 'default', className, children, ...rest } = props;

  const sectionClassName = cn(styles.section, styles[tone], className);

  return (
    <section className={sectionClassName} {...rest}>
      <Container>{children}</Container>
    </section>
  );
}
