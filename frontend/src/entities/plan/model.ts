export const PLANS = [
  {
    id: 'basic',
    name: 'Basic',
    monthlyPriceMinor: 0,
    pickupFeeMinor: 1299,
    minItems: 50,
    scheduledPickups: false,
    isFeatured: false,
  },
  {
    id: 'plus',
    name: 'Plus',
    monthlyPriceMinor: 1999,
    pickupFeeMinor: 799,
    minItems: 20,
    scheduledPickups: true,
    isFeatured: true,
  },
] as const satisfies readonly {
  id: string;
  name: string;
  monthlyPriceMinor: number;
  pickupFeeMinor: number;
  minItems: number;
  scheduledPickups: boolean;
  isFeatured: boolean;
}[];

export type Plan = (typeof PLANS)[number];

export type PlanId = (typeof PLANS)[number]['id'];
