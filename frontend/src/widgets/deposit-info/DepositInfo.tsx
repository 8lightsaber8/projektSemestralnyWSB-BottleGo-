import { Section } from '@/shared/ui/section';

import { DepositCalculator } from './DepositCalculator';
import { AcceptedPackaging } from './AcceptedPackaging';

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
