import { formatStepNumber } from '@/shared/lib/formatStepNumber';
import { Section } from '@/shared/ui/section';

import styles from './CouriersSteps.module.css';

type Step = {
  title: string;
  text: string;
};

const STEPS: Step[] = [
  {
    title: 'Register and verify',
    text: 'Create a courier account, add your phone number and a bank account for payouts.',
  },
  {
    title: 'Accept orders near you',
    text: 'Browse the list or the map, check the items and the payout, tap Accept.',
  },
  {
    title: 'Drop off and get paid',
    text: 'Bring the bags to a collection point, confirm drop-off in the app, the payout is added to your earnings.',
  },
];

const REQUIREMENTS = [
  '18 years or older',
  'A smartphone with mobile data',
  'A Polish bank account for payouts',
  'Bike or car helps for 100+ item orders',
];

export function CouriersSteps() {
  return (
    <Section aria-labelledby="couriers-steps-title">
      <div className={styles.inner}>
        <div className={styles.steps}>
          <h2 id="couriers-steps-title" className={styles.title}>
            Start in three steps
          </h2>
          <ol className={styles.list}>
            {STEPS.map(({ title, text }, index) => (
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

        <aside className={styles.requirements} aria-labelledby="couriers-requirements-title">
          <h3 id="couriers-requirements-title" className={styles.requirementsTitle}>
            What you need
          </h3>
          <ul className={styles.requirementsList}>
            {REQUIREMENTS.map(requirement => (
              <li key={requirement}>{requirement}</li>
            ))}
          </ul>
        </aside>
      </div>
    </Section>
  );
}
