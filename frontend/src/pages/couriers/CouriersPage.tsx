import { Link } from 'react-router';

import { buttonClassName } from '@/shared/ui/button';
import { CtaBanner } from '@/widgets/cta-banner';

import { CouriersBenefits } from './ui/CouriersBenefits';
import { CouriersFaq } from './ui/CouriersFaq';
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
      <CouriersFaq />
      <CtaBanner
        tone="brand"
        title="Your first pickup can be today."
        actions={
          <Link to="/signup?role=courier" className={buttonClassName({ variant: 'inverse' })}>
            Sign up as a courier
          </Link>
        }
      />
    </>
  );
}
