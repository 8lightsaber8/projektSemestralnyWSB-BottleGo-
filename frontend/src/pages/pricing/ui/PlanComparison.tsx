import { type Plan, type PlanComparisonRow, PlanComparisonTable, renderYesNo } from '@/entities/plan';
import { formatMoney } from '@/shared/lib/formatMoney';
import { Section } from '@/shared/ui/section';
import { SectionHeading } from '@/shared/ui/section-heading';

import styles from './PlanComparison.module.css';

const COURIER_MATCHING_LABELS: Record<Plan['courierMatching'], string> = {
  standard: 'Standard',
  priority: 'Priority',
};

const COMPARISON_ROWS: PlanComparisonRow[] = [
  { label: 'Monthly price', getValue: plan => formatMoney(plan.monthlyPriceMinor) },
  { label: 'Pickup fee', getValue: plan => formatMoney(plan.pickupFeeMinor) },
  { label: 'Minimum items per pickup', getValue: plan => plan.minItems },
  { label: 'Courier matching', getValue: plan => COURIER_MATCHING_LABELS[plan.courierMatching] },
  { label: 'Scheduled weekly pickups', getValue: plan => renderYesNo(plan.scheduledPickups) },
  { label: 'Return statistics', getValue: plan => renderYesNo(plan.returnStatistics) },
  { label: 'Deposit returned in full', getValue: () => renderYesNo(true) },
];

type PlanComparisonProps = {
  plans: Plan[];
};

export function PlanComparison({ plans }: PlanComparisonProps) {
  return (
    <Section className={styles.section}>
      <div className={styles.inner}>
        <SectionHeading title="Compare in detail" />
        <PlanComparisonTable
          plans={plans}
          rows={COMPARISON_ROWS}
          label="Detailed plans comparison"
          cornerLabel="Feature"
        />
      </div>
    </Section>
  );
}
