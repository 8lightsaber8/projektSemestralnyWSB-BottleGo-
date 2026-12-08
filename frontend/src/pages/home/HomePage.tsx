import { Audiences } from '@/widgets/audiences';
import { DepositInfo } from '@/widgets/deposit-info';
import { Hero } from '@/widgets/hero';
import { HowItWorks } from '@/widgets/how-it-works';
import { PricingOverview } from '@/widgets/pricing-overview';

export function HomePage() {
  return (
    <>
      <Hero />
      <Audiences />
      <HowItWorks />
      <DepositInfo />
      <PricingOverview />
    </>
  );
}
