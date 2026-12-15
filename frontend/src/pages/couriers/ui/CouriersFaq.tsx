import { Section } from '@/shared/ui/section';

import styles from './CouriersFaq.module.css';

type FaqItem = {
  question: string;
  answer: string;
};

const FAQ_ITEMS: FaqItem[] = [
  {
    question: 'Do I need a car?',
    answer:
      'No. Small orders fit in a backpack or on a bike. Filter the list by number of items to match what you can carry.',
  },
  {
    question: 'When do I get paid?',
    answer:
      'The payout is added to your earnings as soon as you confirm the drop-off in the app. Once a week we settle your balance.',
  },
  {
    question: 'Can I take several orders at once?',
    answer: 'Yes. You can accept several orders on one route, as long as you can carry all the bags.',
  },
  {
    question: 'Where do I take the bottles?',
    answer: 'To any deposit collection point or machine in Warsaw. The app shows the nearest ones on your route.',
  },
  {
    question: 'What if the count does not match?',
    answer:
      'You enter the number of items the machine accepted. Your payout and the client’s deposit are calculated from that number, rejected items are recorded too.',
  },
];

export function CouriersFaq() {
  return (
    <Section aria-labelledby="couriers-faq-title">
      <div className={styles.inner}>
        <h2 id="couriers-faq-title" className={styles.title}>
          Courier FAQ
        </h2>
        <div className={styles.list}>
          {FAQ_ITEMS.map(({ question, answer }, index) => (
            <details key={question} className={styles.item} open={index === 0}>
              <summary className={styles.question}>{question}</summary>
              <p className={styles.answer}>{answer}</p>
            </details>
          ))}
        </div>
      </div>
    </Section>
  );
}
