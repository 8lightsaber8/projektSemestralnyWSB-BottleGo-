import { useQuery } from '@tanstack/react-query';

import { type PlanComparisonRow, PlanComparisonTable, plansQueryOptions, renderYesNo } from '@/entities/plan';
import { ROUTES } from '@/shared/config/routes';
import { formatMoney } from '@/shared/lib/formatMoney';
import { ArrowLink } from '@/shared/ui/arrow-link';
import { ErrorMessage } from '@/shared/ui/error-message';
import { Section } from '@/shared/ui/section';
import { SectionHeading } from '@/shared/ui/section-heading';
import { Skeleton } from '@/shared/ui/skeleton';

import styles from './PricingOverview.module.css';

const PLAN_ROWS: PlanComparisonRow[] = [
  { label: 'Minimum per pickup', getValue: plan => `${plan.minItems} items` },
  { label: 'Pickup fee', getValue: plan => formatMoney(plan.pickupFeeMinor) },
  { label: 'Scheduled pickups', getValue: plan => renderYesNo(plan.scheduledPickups) },
];

function PlansTable() {
  const { data, isError, refetch } = useQuery(plansQueryOptions);

  if (data) {
    return <PlanComparisonTable plans={data} rows={PLAN_ROWS} label="Plans comparison" showPrices highlightFeatured />;
  }

  if (isError) {
    return <ErrorMessage message="We couldn't load the plans." onRetry={() => refetch()} />;
  }

  return (
    <>
      <p role="status" className="visually-hidden">
        Loading plans...
      </p>
      <Skeleton className={styles.table} />
    </>
  );
}

export function PricingOverview() {
  return (
    <Section>
      <div className={styles.inner}>
        <SectionHeading
          title="Two plans. No surprises."
          action={<ArrowLink to={ROUTES.pricing}>Compare plans and FAQ</ArrowLink>}
        />
        <PlansTable />
      </div>
    </Section>
  );
}
