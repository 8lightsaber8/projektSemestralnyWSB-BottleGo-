import type { ReactNode } from 'react';

import { Section, type SectionTone } from '@/shared/ui/section';

import styles from './CtaBanner.module.css';

export type CtaBannerTone = Extract<SectionTone, 'brand' | 'dark'>;

export type CtaBannerProps = {
  title: string;
  actions: ReactNode;
  tone?: CtaBannerTone;
};

export function CtaBanner(props: CtaBannerProps) {
  const { title, actions, tone = 'dark' } = props;

  return (
    <Section tone={tone}>
      <div className={styles.content}>
        <h2 className={styles.title}>{title}</h2>
        <div className={styles.actions}>{actions}</div>
      </div>
    </Section>
  );
}
