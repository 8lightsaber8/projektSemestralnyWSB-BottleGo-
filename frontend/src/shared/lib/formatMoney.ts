const zlotyFormatter = new Intl.NumberFormat('en-GB', {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

export function formatMoney(amountGrosz: number): string {
  const amountZloty = amountGrosz / 100;

  return `${zlotyFormatter.format(amountZloty)} PLN`;
}
