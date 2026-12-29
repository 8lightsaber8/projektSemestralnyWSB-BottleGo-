export type TariffDto = {
  id: string;
  code: string;
  name: string;
  monthlyFeeMinor: number;
  pickupFeeMinor: number;
  minimumItems: number;
};
