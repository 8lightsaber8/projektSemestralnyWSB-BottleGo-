import {
  calculateCourierPayoutMinor,
  COURIER_BASE_PAYOUT_MINOR,
  COURIER_PAYOUT_PER_ITEM_MINOR,
} from '@/entities/payout';
import { SECTION_IDS } from '@/shared/config/routes';
import { formatMoney } from '@/shared/lib/formatMoney';
import { Section } from '@/shared/ui/section';
import { SectionHeading } from '@/shared/ui/section-heading';

import styles from './CouriersPayouts.module.css';

type PayoutPart = {
  part: string;
  rule: string;
  amountMinor: number;
};

const PAYOUT_PARTS: PayoutPart[] = [
  { part: 'Base', rule: 'Every completed pickup', amountMinor: COURIER_BASE_PAYOUT_MINOR },
  {
    part: 'Per item',
    rule: 'Each item accepted by the collection machine',
    amountMinor: COURIER_PAYOUT_PER_ITEM_MINOR,
  },
];

const EXAMPLE_ITEMS = 50;

export function CouriersPayouts() {
  return (
    <Section id={SECTION_IDS.courierPayouts} tone="subtle">
      <div className={styles.inner}>
        <SectionHeading
          title="How payouts work"
          subtitle="The payout for each order is calculated from these parts and shown before you accept."
        />

        <div className={styles.tableWrapper} role="region" aria-label="Payout parts" tabIndex={0}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th scope="col">Part</th>
                <th scope="col">How it is counted</th>
                <th scope="col" className={styles.amount}>
                  Amount
                </th>
              </tr>
            </thead>
            <tbody>
              {PAYOUT_PARTS.map(({ part, rule, amountMinor }) => (
                <tr key={part}>
                  <th scope="row" className={styles.rowHeader}>
                    {part}
                  </th>
                  <td>{rule}</td>
                  <td className={styles.amount}>{formatMoney(amountMinor)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        <p className={styles.example}>
          Example: a pickup with {EXAMPLE_ITEMS} accepted items pays{' '}
          <strong>{formatMoney(calculateCourierPayoutMinor(EXAMPLE_ITEMS))}</strong>. Rejected items do not count, the
          base is paid for every completed pickup.
        </p>
      </div>
    </Section>
  );
}
