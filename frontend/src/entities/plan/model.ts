export type CourierMatching = 'standard' | 'priority';

export type PlanCode = 'BASIC' | 'PLUS';

export type Plan = {
  id: string;
  name: string;
  code: PlanCode;
  tagline: string;
  monthlyPriceMinor: number;
  pickupFeeMinor: number;
  minItems: number;
  courierMatching: CourierMatching;
  scheduledPickups: boolean;
  returnStatistics: boolean;
  isFeatured: boolean;
};

type PlanDetails = Pick<Plan, 'tagline' | 'courierMatching' | 'scheduledPickups' | 'returnStatistics' | 'isFeatured'>;

export const PLAN_DETAILS: Record<PlanCode, PlanDetails> = {
  BASIC: {
    tagline: 'For an occasional big clear-out',
    courierMatching: 'standard',
    scheduledPickups: false,
    returnStatistics: false,
    isFeatured: false,
  },
  PLUS: {
    tagline: 'For regular pickups at home or the office',
    courierMatching: 'priority',
    scheduledPickups: true,
    returnStatistics: true,
    isFeatured: true,
  },
};
