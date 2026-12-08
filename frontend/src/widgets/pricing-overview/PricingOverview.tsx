import type { ReactNode } from 'react';

import { type Plan, PLANS } from '@/entities/plan';
import { cn } from '@/shared/lib/cn';
import { formatMoney } from '@/shared/lib/formatMoney';
import { ArrowLink } from '@/shared/ui/arrow-link';
import { Section } from '@/shared/ui/section';
import { SectionHeading } from '@/shared/ui/section-heading';

import styles from './PricingOverview.module.css';

type PlanRow = {
  label: string;
  getValue: (plan: Plan) => ReactNode;
};

function formatMonthlyPrice(priceMinor: number): string {
  return priceMinor === 0 ? 'Free' : `${formatMoney(priceMinor)} / month`;
}

function renderBoolean(value: boolean): ReactNode {
  if (value) return 'Yes';

  return (
    <>
      <span aria-hidden="true">-</span>
      <span className="visually-hidden">No</span>
    </>
  );
}

const PLAN_ROWS: PlanRow[] = [
  { label: 'Minimum per pickup', getValue: plan => `${plan.minItems} items` },
  { label: 'Pickup fee', getValue: plan => formatMoney(plan.pickupFeeMinor) },
  { label: 'Scheduled pickups', getValue: plan => renderBoolean(plan.scheduledPickups) },
];

export function PricingOverview() {
  return (
    <Section id="pricing">
      <div className={styles.inner}>
        <SectionHeading
          title="Two plans. No surprises."
          action={<ArrowLink href="/pricing">Compare plans and FAQ</ArrowLink>}
        />

        <div className={styles.tableWrapper} role="region" aria-label="Plans comparison" tabIndex={0}>
          <table className={styles.table}>
            <thead>
              <tr>
                <td className={styles.corner} />
                {PLANS.map(({ id, name, monthlyPriceMinor, isFeatured }) => (
                  <th key={id} scope="col" className={cn(styles.planHeader, isFeatured && styles.featured)}>
                    <span className={styles.planName}>{name}</span>
                    <span className={styles.planPrice}>{formatMonthlyPrice(monthlyPriceMinor)}</span>
                  </th>
                ))}
              </tr>
            </thead>

            <tbody>
              {PLAN_ROWS.map(({ label, getValue }) => (
                <tr key={label}>
                  <th scope="row" className={styles.rowHeader}>
                    {label}
                  </th>
                  {PLANS.map(plan => (
                    <td key={plan.id} className={cn(plan.isFeatured && styles.featured)}>
                      {getValue(plan)}
                    </td>
                  ))}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </Section>
  );
}
