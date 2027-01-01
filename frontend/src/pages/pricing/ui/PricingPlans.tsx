import { useQuery } from '@tanstack/react-query';

import { plansQueryOptions } from '@/entities/plan';
import { ErrorMessage } from '@/shared/ui/error-message';
import { Section } from '@/shared/ui/section';
import { Skeleton } from '@/shared/ui/skeleton';

import { PlanCards } from './PlanCards';
import { PlanComparison } from './PlanComparison';

import styles from './PricingPlans.module.css';

export function PricingPlans() {
  const { data, isError, refetch } = useQuery(plansQueryOptions);

  if (data) {
    return (
      <>
        <PlanCards plans={data} />
        <PlanComparison plans={data} />
      </>
    );
  }

  if (isError) {
    return (
      <Section>
        <ErrorMessage message="We couldn't load the plans." onRetry={() => refetch()} />
      </Section>
    );
  }

  return (
    <>
      <p role="status" className="visually-hidden">
        Loading plans...
      </p>
      <Section>
        <div className={styles.cards}>
          <Skeleton className={styles.card} />
          <Skeleton className={styles.card} />
        </div>
      </Section>
      <Section className={styles.comparison}>
        <Skeleton className={styles.table} />
      </Section>
    </>
  );
}
