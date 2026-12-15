import { useId } from 'react';

import { Section, type SectionTone } from '@/shared/ui/section';

import styles from './Faq.module.css';

export type FaqItem = {
  question: string;
  answer: string;
};

export type FaqProps = {
  title: string;
  items: FaqItem[];
  tone?: SectionTone;
  id?: string;
};

export function Faq(props: FaqProps) {
  const { title, items, tone, id } = props;

  const titleId = useId();

  return (
    <Section id={id} tone={tone} aria-labelledby={titleId}>
      <div className={styles.inner}>
        <h2 id={titleId} className={styles.title}>
          {title}
        </h2>
        <div className={styles.list}>
          {items.map(({ question, answer }, index) => (
            <details key={question} className={styles.item} open={index === 0}>
              <summary className={styles.question}>{question}</summary>
              <p className={styles.answer}>{answer}</p>
            </details>
          ))}
        </div>
      </div>
    </Section>
  );
}
