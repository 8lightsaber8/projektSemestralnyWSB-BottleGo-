import { SECTION_IDS } from '@/shared/config/routes';
import { Section } from '@/shared/ui/section';

import { AcceptedPackaging } from './AcceptedPackaging';
import { DepositCalculator } from './DepositCalculator';

import styles from './DepositInfo.module.css';

export function DepositInfo() {
  return (
    <Section tone="soft" id={SECTION_IDS.whatWeAccept}>
      <div className={styles.grid}>
        <DepositCalculator />
        <AcceptedPackaging />
      </div>
    </Section>
  );
}
