import type { TariffDto } from '@/shared/api';

import { type Plan, PLAN_DETAILS, type PlanCode } from '../model';

function isPlanCode(code: string): code is PlanCode {
  return Object.hasOwn(PLAN_DETAILS, code);
}

export function toPlans(tariffs: TariffDto[]): Plan[] {
  return tariffs
    .flatMap(({ id, code, name, monthlyFeeMinor, pickupFeeMinor, minimumItems }) => {
      if (!isPlanCode(code)) {
        return [];
      }

      return [
        {
          id,
          code,
          name,
          monthlyPriceMinor: monthlyFeeMinor,
          pickupFeeMinor,
          minItems: minimumItems,
          ...PLAN_DETAILS[code],
        },
      ];
    })
    .toSorted((a, b) => a.monthlyPriceMinor - b.monthlyPriceMinor);
}
