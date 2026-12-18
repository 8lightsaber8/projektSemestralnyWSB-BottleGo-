import { SECTION_IDS } from '@/shared/config/routes';
import { Faq } from '@/widgets/faq';
import { PageHeader } from '@/widgets/page-header';

import { PRICING_FAQ_ITEMS } from './model/faqItems';
import { PlanCards } from './ui/PlanCards';
import { PlanComparison } from './ui/PlanComparison';

export function PricingPage() {
  return (
    <>
      <title>Pricing - BottleGo</title>
      <PageHeader
        title="Pricing"
        subtitle="Pay per pickup, or subscribe if you return bottles every week. The deposit is always yours."
      />
      <PlanCards />
      <PlanComparison />
      <Faq id={SECTION_IDS.pricingFaq} title="Frequently asked questions" items={PRICING_FAQ_ITEMS} tone="subtle" />
    </>
  );
}
