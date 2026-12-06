import { useState } from 'react';

import {
  PACKAGING_TYPES,
  calculateDepositMinor,
  type PackagingId,
  type PackagingQuantities,
} from '@/entities/packaging';
import { formatMoney } from '@/shared/lib/formatMoney';
import { Input } from '@/shared/ui/input';

import styles from './DepositCalculator.module.css';

const MIN_QUANTITY = 0;
const MAX_QUANTITY = 9999;
const MAX_QUANTITY_DIGITS = 4;

type QuantityInputs = Record<PackagingId, string>;

function parseQuantity(value: string): number {
  const numberValue = Number(value);

  if (Number.isNaN(numberValue)) return 0;

  return Math.min(Math.max(Math.trunc(numberValue), MIN_QUANTITY), MAX_QUANTITY);
}

function sanitizeQuantityInput(value: string): string {
  return value.replace(/\D/g, '').slice(0, MAX_QUANTITY_DIGITS);
}

export function DepositCalculator() {
  const [quantityInputs, setQuantityInputs] = useState<QuantityInputs>({ plastic: '', can: '', glass: '' });

  function handleQuantityChange(id: PackagingId, value: string) {
    setQuantityInputs(prev => ({ ...prev, [id]: sanitizeQuantityInput(value) }));
  }

  const quantities = Object.fromEntries(
    PACKAGING_TYPES.map(({ id }) => [id, parseQuantity(quantityInputs[id])]),
    // Safe: keys come from PACKAGING_TYPES, the same source PackagingId is derived from.
  ) as PackagingQuantities;

  const totalMinor = calculateDepositMinor(quantities);

  return (
    <div className={styles.root}>
      <div className={styles.heading}>
        <h2 className={styles.title}>Deposit calculator</h2>
        <p className={styles.subtitle}>Rates of the Polish deposit system.</p>
      </div>
      <div className={styles.card}>
        <table className={styles.table}>
          <thead>
            <tr>
              <th scope="col">Type</th>
              <th scope="col">Rate</th>
              <th scope="col" className={styles.qty}>
                Qty
              </th>
            </tr>
          </thead>

          <tbody>
            {PACKAGING_TYPES.map(({ id, label, rateMinor }) => (
              <tr key={id}>
                <th scope="row">{label}</th>
                <td className={styles.rate}>{formatMoney(rateMinor)}</td>
                <td className={styles.qty}>
                  <Input
                    className={styles.qtyInput}
                    label={`Quantity of ${label.toLowerCase()}`}
                    hideLabel
                    type="text"
                    inputMode="numeric"
                    value={quantityInputs[id]}
                    onChange={event => handleQuantityChange(id, event.target.value)}
                    onFocus={event => event.target.select()}
                  />
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        <div className={styles.total}>
          <span className={styles.totalLabel}>Estimated deposit</span>
          <p className={styles.totalValue} aria-live="polite">
            {formatMoney(totalMinor)}
          </p>
          <p className={styles.note}>Estimate only. The final deposit is based on items accepted by the machine.</p>
        </div>
      </div>
    </div>
  );
}
