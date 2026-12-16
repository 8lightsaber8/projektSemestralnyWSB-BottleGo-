export type CourierMatching = 'standard' | 'priority';

export const PLANS = [
  {
    id: 'basic',
    name: 'Basic',
    tagline: 'For an occasional big clear-out',
    monthlyPriceMinor: 0,
    pickupFeeMinor: 1299,
    minItems: 50,
    courierMatching: 'standard',
    scheduledPickups: false,
    returnStatistics: false,
    isFeatured: false,
  },
  {
    id: 'plus',
    name: 'Plus',
    tagline: 'For regular pickups at home or the office',
    monthlyPriceMinor: 1999,
    pickupFeeMinor: 799,
    minItems: 20,
    courierMatching: 'priority',
    scheduledPickups: true,
    returnStatistics: true,
    isFeatured: true,
  },
] as const satisfies readonly {
  id: string;
  name: string;
  tagline: string;
  monthlyPriceMinor: number;
  pickupFeeMinor: number;
  minItems: number;
  courierMatching: CourierMatching;
  scheduledPickups: boolean;
  returnStatistics: boolean;
  isFeatured: boolean;
}[];

export type Plan = (typeof PLANS)[number];

export type PlanId = (typeof PLANS)[number]['id'];
