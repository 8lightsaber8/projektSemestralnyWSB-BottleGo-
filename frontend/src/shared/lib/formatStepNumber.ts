export function formatStepNumber(index: number): string {
  return (index + 1).toString().padStart(2, '0');
}
