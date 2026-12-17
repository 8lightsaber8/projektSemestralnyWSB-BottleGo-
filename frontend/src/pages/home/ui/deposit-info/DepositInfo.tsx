import { Section } from '@/shared/ui/section';

import { AcceptedPackaging } from './AcceptedPackaging';
import { DepositCalculator } from './DepositCalculator';

import styles from './DepositInfo.module.css';

export function DepositInfo() {
  return (
    <Section tone="soft" id="what-we-accept">
      <div className={styles.grid}>
        <DepositCalculator />
        <AcceptedPackaging />
      </div>
    </Section>
  );
}
