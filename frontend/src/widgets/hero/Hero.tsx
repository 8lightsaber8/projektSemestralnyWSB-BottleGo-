import { Tabs } from '@/shared/ui/tabs';
import { Section } from '@/shared/ui/section';
import { Eyebrow } from '@/shared/ui/eyebrow';

import { BookingForm } from './BookingForm';
import { CourierTeaser } from './CourierTeaser';

import styles from './Hero.module.css';

export function Hero() {
  return (
    <Section tone="brand" className={styles.hero}>
      <div className={styles.inner}>
        <div className={styles.content}>
          <Eyebrow tone="inverse">Deposit bottle pickup · Warsaw</Eyebrow>
          <h1 className={styles.title}>Your empties, picked up. Your deposit, back.</h1>
          <p className={styles.subtitle}>
            Book a pickup for your deposit bottles and cans. A courier nearby collects them from your door and the
            deposit goes to your BottleGo wallet.
          </p>
        </div>

        <div className={styles.card}>
          <Tabs
            label="Booking"
            items={[
              { id: 'return', label: 'Return bottles', content: <BookingForm /> },
              { id: 'drive', label: 'Drive & earn', content: <CourierTeaser /> },
            ]}
          />
        </div>
      </div>
    </Section>
  );
}
