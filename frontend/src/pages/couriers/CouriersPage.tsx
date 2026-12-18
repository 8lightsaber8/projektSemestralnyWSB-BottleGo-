import { Link } from 'react-router';

import { getSignupPath } from '@/features/auth';
import { SECTION_IDS } from '@/shared/config/routes';
import { buttonClassName } from '@/shared/ui/button';
import { CtaBanner } from '@/widgets/cta-banner';
import { Faq } from '@/widgets/faq';

import { COURIER_FAQ_ITEMS } from './model/faqItems';
import { CouriersBenefits } from './ui/CouriersBenefits';
import { CouriersHero } from './ui/CouriersHero';
import { CouriersPayouts } from './ui/CouriersPayouts';
import { CouriersSteps } from './ui/CouriersSteps';

export function CouriersPage() {
  return (
    <>
      <title>For couriers - BottleGo</title>
      <CouriersHero />
      <CouriersBenefits />
      <CouriersSteps />
      <CouriersPayouts />
      <Faq id={SECTION_IDS.courierFaq} title="Courier FAQ" items={COURIER_FAQ_ITEMS} />
      <CtaBanner
        tone="brand"
        title="Your first pickup can be today."
        actions={
          <Link to={getSignupPath('courier')} className={buttonClassName({ variant: 'inverse' })}>
            Sign up as a courier
          </Link>
        }
      />
    </>
  );
}
