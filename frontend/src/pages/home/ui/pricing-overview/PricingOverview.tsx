import { type PlanComparisonRow, PlanComparisonTable, renderYesNo } from '@/entities/plan';
import { ROUTES } from '@/shared/config/routes';
import { formatMoney } from '@/shared/lib/formatMoney';
import { ArrowLink } from '@/shared/ui/arrow-link';
import { Section } from '@/shared/ui/section';
import { SectionHeading } from '@/shared/ui/section-heading';

import styles from './PricingOverview.module.css';

const PLAN_ROWS: PlanComparisonRow[] = [
  { label: 'Minimum per pickup', getValue: plan => `${plan.minItems} items` },
  { label: 'Pickup fee', getValue: plan => formatMoney(plan.pickupFeeMinor) },
  { label: 'Scheduled pickups', getValue: plan => renderYesNo(plan.scheduledPickups) },
];

export function PricingOverview() {
  return (
    <Section>
      <div className={styles.inner}>
        <SectionHeading
          title="Two plans. No surprises."
          action={<ArrowLink to={ROUTES.pricing}>Compare plans and FAQ</ArrowLink>}
        />
        <PlanComparisonTable rows={PLAN_ROWS} label="Plans comparison" showPrices highlightFeatured />
      </div>
    </Section>
  );
}
