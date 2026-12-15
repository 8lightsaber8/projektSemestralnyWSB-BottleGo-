import { CouriersBenefits } from './ui/CouriersBenefits';
import { CouriersHero } from './ui/CouriersHero';
import { CouriersSteps } from './ui/CouriersSteps';

export function CouriersPage() {
  return (
    <>
      <title>For couriers - BottleGo</title>
      <CouriersHero />
      <CouriersBenefits />
      <CouriersSteps />
    </>
  );
}
