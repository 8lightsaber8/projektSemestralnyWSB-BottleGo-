import { ROUTES } from '@/shared/config/routes';
import { Button } from '@/shared/ui/button';
import { Input } from '@/shared/ui/input';
import { Select } from '@/shared/ui/select';

import styles from './BookingForm.module.css';

export function BookingForm() {
  return (
    <form className={styles.form} action={ROUTES.order} method="get">
      <Input label="Pickup address" name="address" placeholder="ul. Nowogrodzka 12, Warszawa" required />

      <div className={styles.row}>
        <Select defaultValue="50-99" name="items" label="Items">
          <option value="20-49">20–49</option>
          <option value="50-99">50–99</option>
          <option value="100-199">100–199</option>
          <option value="200-plus">200+</option>
        </Select>

        <Select defaultValue="today" name="when" label="When">
          <option value="today">Today</option>
          <option value="tomorrow">Tomorrow</option>
          <option value="this-week">This week</option>
        </Select>
      </div>

      <Button type="submit" fullWidth>
        See price and book
      </Button>

      <p className={styles.note}>Pickup fee from 7.99 PLN. You see the full price before you confirm.</p>
    </form>
  );
}
