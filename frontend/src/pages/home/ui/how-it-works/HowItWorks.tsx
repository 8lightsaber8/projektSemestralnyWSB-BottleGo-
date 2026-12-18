import { SECTION_IDS } from '@/shared/config/routes';
import { formatStepNumber } from '@/shared/lib/formatStepNumber';
import { Section } from '@/shared/ui/section';
import { SectionHeading } from '@/shared/ui/section-heading';

import styles from './HowItWorks.module.css';

type Step = {
  title: string;
  text: string;
};

const PICKUP_STEPS: Step[] = [
  { title: 'Create an order', text: 'Address, number of bottles and cans, and a time window that suits you.' },
  { title: 'A courier accepts', text: "You get the courier's name and arrival time. Follow them on the map." },
  { title: 'Hand over the bags', text: 'The courier checks the count with you and confirms the pickup in the app.' },
  { title: 'Get your deposit', text: 'It lands in your wallet after drop-off. Withdraw it to your bank account.' },
];

export function HowItWorks() {
  return (
    <Section id={SECTION_IDS.howItWorks}>
      <div className={styles.inner}>
        <SectionHeading title="How a pickup works" />
        <ol className={styles.list}>
          {PICKUP_STEPS.map(({ title, text }, index) => (
            <li key={title} className={styles.step}>
              <span className={styles.number} aria-hidden="true">
                {formatStepNumber(index)}
              </span>
              <div className={styles.stepBody}>
                <h3 className={styles.stepTitle}>{title}</h3>
                <p className={styles.stepText}>{text}</p>
              </div>
            </li>
          ))}
        </ol>
      </div>
    </Section>
  );
}
