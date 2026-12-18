import { ROUTES } from '@/shared/config/routes';
import { Breadcrumbs } from '@/shared/ui/breadcrumbs';
import { Section } from '@/shared/ui/section';

import styles from './PricingHeader.module.css';

export function PricingHeader() {
  return (
    <Section tone="soft" className={styles.header}>
      <div className={styles.inner}>
        <Breadcrumbs items={[{ label: 'Home', to: ROUTES.home }, { label: 'Pricing' }]} />
        <h1 className={styles.title}>Pricing</h1>
        <p className={styles.subtitle}>
          Pay per pickup, or subscribe if you return bottles every week. The deposit is always yours.
        </p>
      </div>
    </Section>
  );
}
