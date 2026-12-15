import { PlanCards } from './ui/PlanCards';
import { PlanComparison } from './ui/PlanComparison';
import { PricingHeader } from './ui/PricingHeader';

export function PricingPage() {
  return (
    <>
      <title>Pricing - BottleGo</title>
      <PricingHeader />
      <PlanCards />
      <PlanComparison />
    </>
  );
}
