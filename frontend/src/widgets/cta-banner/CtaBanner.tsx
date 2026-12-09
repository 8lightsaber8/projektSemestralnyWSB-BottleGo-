import { Link } from 'react-router';

import { buttonClassName } from '@/shared/ui/button';
import { Section } from '@/shared/ui/section';

import styles from './CtaBanner.module.css';

export function CtaBanner() {
  const orderLinkClassName = buttonClassName({ variant: 'inverse' });
  const courierLinkClassName = buttonClassName({ variant: 'inverseOutline' });

  return (
    <Section tone="dark">
      <div className={styles.content}>
        <h2 className={styles.title}>Ready to clear the balcony?</h2>

        <div className={styles.actions}>
          <Link to="/order" className={orderLinkClassName}>
            Order a pickup
          </Link>
          <Link to="/couriers" className={courierLinkClassName}>
            Become a courier
          </Link>
        </div>
      </div>
    </Section>
  );
}
