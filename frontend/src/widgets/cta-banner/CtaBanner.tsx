import { Section } from '@/shared/ui/section';
import { buttonClassName } from '@/shared/ui/button';

import styles from './CtaBanner.module.css';

export function CtaBanner() {
  const orderLinkClassName = buttonClassName({ variant: 'inverse' });
  const courierLinkClassName = buttonClassName({ variant: 'inverseOutline' });

  return (
    <Section tone="dark">
      <div className={styles.content}>
        <h2 className={styles.title}>Ready to clear the balcony?</h2>

        <div className={styles.actions}>
          <a href="/order" className={orderLinkClassName}>
            Order a pickup
          </a>
          <a href="/couriers" className={courierLinkClassName}>
            Become a courier
          </a>
        </div>
      </div>
    </Section>
  );
}
