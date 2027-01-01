import type { ReactNode } from 'react';

import { cn } from '@/shared/lib/cn';
import { formatMoney } from '@/shared/lib/formatMoney';

import type { Plan } from '../model';

import styles from './PlanComparisonTable.module.css';

export type PlanComparisonRow = {
  label: string;
  getValue: (plan: Plan) => ReactNode;
};

export type PlanComparisonTableProps = {
  plans: Plan[];
  rows: PlanComparisonRow[];
  label: string;
  cornerLabel?: string;
  showPrices?: boolean;
  highlightFeatured?: boolean;
};

function formatMonthlyPrice(priceMinor: number): string {
  return priceMinor === 0 ? 'Free' : `${formatMoney(priceMinor)} / month`;
}

export function PlanComparisonTable(props: PlanComparisonTableProps) {
  const { plans, rows, label, cornerLabel, showPrices = false, highlightFeatured = false } = props;

  function getFeaturedClassName(plan: Plan) {
    return cn(highlightFeatured && plan.isFeatured && styles.featured);
  }

  return (
    <div className={styles.tableWrapper} role="region" aria-label={label} tabIndex={0}>
      <table className={styles.table}>
        <thead>
          <tr>
            {cornerLabel ? (
              <th scope="col" className={styles.corner}>
                {cornerLabel}
              </th>
            ) : (
              <td className={styles.corner} />
            )}
            {plans.map(plan => (
              <th key={plan.id} scope="col" className={cn(styles.planHeader, getFeaturedClassName(plan))}>
                {showPrices ? (
                  <>
                    <span className={styles.planName}>{plan.name}</span>
                    <span className={styles.planPrice}>{formatMonthlyPrice(plan.monthlyPriceMinor)}</span>
                  </>
                ) : (
                  plan.name
                )}
              </th>
            ))}
          </tr>
        </thead>

        <tbody>
          {rows.map(({ label: rowLabel, getValue }) => (
            <tr key={rowLabel}>
              <th scope="row" className={styles.rowHeader}>
                {rowLabel}
              </th>
              {plans.map(plan => (
                <td key={plan.id} className={getFeaturedClassName(plan)}>
                  {getValue(plan)}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
