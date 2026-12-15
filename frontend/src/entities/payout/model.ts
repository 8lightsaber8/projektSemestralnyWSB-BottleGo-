export const COURIER_BASE_PAYOUT_MINOR = 700;
export const COURIER_PAYOUT_PER_ITEM_MINOR = 4;

export function calculateCourierPayoutMinor(acceptedItems: number): number {
  if (!Number.isInteger(acceptedItems) || acceptedItems < 0) {
    throw new RangeError(`Accepted items must be a non-negative integer, got ${acceptedItems}`);
  }

  return COURIER_BASE_PAYOUT_MINOR + COURIER_PAYOUT_PER_ITEM_MINOR * acceptedItems;
}
