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
    </>
  );
}
