import { Link } from 'react-router';

import { ROUTES } from '@/shared/config/routes';
import { buttonClassName } from '@/shared/ui/button';
import { CtaBanner } from '@/widgets/cta-banner';

import { Audiences } from './ui/audiences';
import { DepositInfo } from './ui/deposit-info';
import { Hero } from './ui/hero';
import { HowItWorks } from './ui/how-it-works';
import { PricingOverview } from './ui/pricing-overview';

export function HomePage() {
  return (
    <>
      <title>BottleGo - bottle pickup service</title>
      <Hero />
      <Audiences />
      <HowItWorks />
      <DepositInfo />
      <PricingOverview />
      <CtaBanner
        title="Ready to clear the balcony?"
        actions={
          <>
            <Link to={ROUTES.order} className={buttonClassName({ variant: 'inverse' })}>
              Order a pickup
            </Link>
            <Link to={ROUTES.couriers} className={buttonClassName({ variant: 'inverseOutline' })}>
              Become a courier
            </Link>
          </>
        }
      />
    </>
  );
}
