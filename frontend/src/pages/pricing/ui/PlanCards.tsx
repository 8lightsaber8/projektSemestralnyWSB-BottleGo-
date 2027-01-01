import { Link } from 'react-router';

import type { Plan } from '@/entities/plan';
import { ROUTES } from '@/shared/config/routes';
import { cn } from '@/shared/lib/cn';
import { formatMoney } from '@/shared/lib/formatMoney';
import { buttonClassName } from '@/shared/ui/button';
import { Section } from '@/shared/ui/section';

import styles from './PlanCards.module.css';

const COURIER_MATCHING_LABELS: Record<Plan['courierMatching'], string> = {
  standard: 'Standard courier matching',
  priority: 'Priority courier matching',
};

function getPlanFeatures(plan: Plan): string[] {
  const features = [
    `Minimum ${plan.minItems} items per pickup`,
    `${formatMoney(plan.pickupFeeMinor)} pickup fee`,
    COURIER_MATCHING_LABELS[plan.courierMatching],
  ];

  if (plan.scheduledPickups) features.push('Scheduled weekly pickups');
  features.push(plan.returnStatistics ? 'Return statistics' : 'Order history');

  return features;
}

type PlanCardsProps = {
  plans: Plan[];
};

export function PlanCards({ plans }: PlanCardsProps) {
  return (
    <Section aria-label="Plans">
      <ul className={styles.list}>
        {plans.map(plan => (
          <li key={plan.id} className={cn(styles.card, plan.isFeatured && styles.featured)}>
            <div className={styles.top}>
              <div className={styles.titleRow}>
                <h2 className={styles.name}>{plan.name}</h2>
                {plan.isFeatured && <span className={styles.badge}>Most chosen</span>}
              </div>
              <p className={styles.tagline}>{plan.tagline}</p>
              <p className={styles.price}>
                <span className={styles.priceValue}>{formatMoney(plan.monthlyPriceMinor)}</span>
                <span className={styles.pricePeriod}> / month</span>
              </p>
            </div>

            <div className={styles.bottom}>
              <ul className={styles.features}>
                {getPlanFeatures(plan).map(feature => (
                  <li key={feature}>{feature}</li>
                ))}
              </ul>
              <Link
                to={ROUTES.signup}
                className={buttonClassName({
                  variant: plan.isFeatured ? 'primary' : 'outline',
                  size: 'lg',
                  fullWidth: true,
                })}
              >
                {plan.isFeatured ? `Choose ${plan.name}` : `Start with ${plan.name}`}
              </Link>
            </div>
          </li>
        ))}
      </ul>
    </Section>
  );
}
