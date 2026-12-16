import { Faq } from '@/widgets/faq';

import { PRICING_FAQ_ITEMS } from './model/faqItems';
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
      <Faq title="Frequently asked questions" items={PRICING_FAQ_ITEMS} tone="subtle" />
    </>
  );
}
