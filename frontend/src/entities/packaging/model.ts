export const PACKAGING_TYPES = [
  { id: 'plastic', label: 'Plastic bottles (up to 3 l)', rateMinor: 50 },
  { id: 'can', label: 'Metal cans (up to 1 l)', rateMinor: 50 },
  { id: 'glass', label: 'Reusable glass bottles', rateMinor: 100 },
] as const satisfies readonly { id: string; label: string; rateMinor: number }[];

export type PackagingId = (typeof PACKAGING_TYPES)[number]['id'];

export type PackagingQuantities = Record<PackagingId, number>;

export function calculateDepositMinor(quantityInputs: PackagingQuantities): number {
  return PACKAGING_TYPES.reduce((sum, { id, rateMinor }) => sum + quantityInputs[id] * rateMinor, 0);
}
