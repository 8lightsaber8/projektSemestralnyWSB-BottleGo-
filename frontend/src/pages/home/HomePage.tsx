import { Link } from 'react-router';

import { buttonClassName } from '@/shared/ui/button';
import { Audiences } from '@/widgets/audiences';
import { CtaBanner } from '@/widgets/cta-banner';
import { DepositInfo } from '@/widgets/deposit-info';
import { Hero } from '@/widgets/hero';
import { HowItWorks } from '@/widgets/how-it-works';
import { PricingOverview } from '@/widgets/pricing-overview';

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
            <Link to="/order" className={buttonClassName({ variant: 'inverse' })}>
              Order a pickup
            </Link>
            <Link to="/couriers" className={buttonClassName({ variant: 'inverseOutline' })}>
              Become a courier
            </Link>
          </>
        }
      />
    </>
  );
}
