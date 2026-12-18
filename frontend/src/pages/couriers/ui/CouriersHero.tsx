import { Link } from 'react-router';

import { calculateCourierPayoutMinor } from '@/entities/payout';
import { getSignupPath } from '@/features/auth';
import { SECTION_IDS } from '@/shared/config/routes';
import { formatMoney } from '@/shared/lib/formatMoney';
import { buttonClassName } from '@/shared/ui/button';
import { Eyebrow } from '@/shared/ui/eyebrow';
import { Section } from '@/shared/ui/section';

import styles from './CouriersHero.module.css';

const PREVIEW_BOTTLES_COUNT = 30;
const PREVIEW_CANS_COUNT = 10;
const PREVIEW_PAYOUT_MINOR = calculateCourierPayoutMinor(PREVIEW_BOTTLES_COUNT + PREVIEW_CANS_COUNT);

const PREVIEW_DETAILS = [
  { term: 'Items', value: `${PREVIEW_BOTTLES_COUNT} bottles, ${PREVIEW_CANS_COUNT} cans` },
  { term: 'Window', value: 'Today, 16:30-17:00' },
  { term: 'Drop-off', value: 'ul. Puławska 40' },
  { term: 'Bags', value: '2 large' },
];

export function CouriersHero() {
  return (
    <Section tone="dark" className={styles.hero}>
      <div className={styles.inner}>
        <div className={styles.content}>
          <Eyebrow tone="inverse">For couriers</Eyebrow>
          <h1 className={styles.title}>Pick up bottles nearby. Get paid per order.</h1>
          <p className={styles.subtitle}>
            Choose the pickups that fit your route, take the bags to a collection point and see every payout before you
            accept.
          </p>
          <div className={styles.actions}>
            <Link to={getSignupPath('courier')} className={buttonClassName({ variant: 'inverse', size: 'lg' })}>
              Sign up as a courier
            </Link>
            <a
              href={`#${SECTION_IDS.courierPayouts}`}
              className={buttonClassName({ variant: 'inverseOutline', size: 'lg' })}
            >
              How payouts work
            </a>
          </div>
        </div>

        <figure className={styles.preview}>
          <figcaption className={styles.previewCaption}>What you see in the app</figcaption>
          <div className={styles.card}>
            <div className={styles.cardHeader}>
              <p className={styles.location}>Mokotów · 1.2 km</p>
              <p className={styles.amount}>{formatMoney(PREVIEW_PAYOUT_MINOR)}</p>
            </div>
            <dl className={styles.details}>
              {PREVIEW_DETAILS.map(({ term, value }) => (
                <div key={term}>
                  <dt className={styles.term}>{term}</dt>
                  <dd className={styles.value}>{value}</dd>
                </div>
              ))}
            </dl>
            <div className={styles.cardActions} aria-hidden="true">
              <span className={buttonClassName({ size: 'sm', className: styles.accept })}>Accept</span>
              <span className={buttonClassName({ variant: 'outline', size: 'sm' })}>Skip</span>
            </div>
          </div>
        </figure>
      </div>
    </Section>
  );
}
