import { type KeyboardEvent, type ReactNode, useId, useRef, useState } from 'react';

import { getTabIds } from './getTabIds';

import styles from './Tabs.module.css';

export type TabItem = {
  id: string;
  label: string;
  content: ReactNode;
};

export type TabsProps = {
  label: string;
  items: TabItem[];
  defaultTabId?: string;
};

export function Tabs(props: TabsProps) {
  const { label, items, defaultTabId } = props;

  const [activeId, setActiveId] = useState(defaultTabId ?? items[0].id);

  const tabRefs = useRef<(HTMLButtonElement | null)[]>([]);

  const baseId = useId();

  function handleKeyDown(event: KeyboardEvent) {
    if (event.key !== 'ArrowLeft' && event.key !== 'ArrowRight') return;
    event.preventDefault();

    const currentIndex = items.findIndex(item => item.id === activeId);

    let index: number;

    if (event.key === 'ArrowLeft') {
      index = (currentIndex - 1 + items.length) % items.length;
    } else {
      index = (currentIndex + 1) % items.length;
    }

    setActiveId(items[index].id);
    tabRefs.current[index]?.focus();
  }

  return (
    <div>
      <div role="tablist" className={styles.tabList} aria-label={label} onKeyDown={handleKeyDown}>
        {items.map(({ id, label }, index) => {
          const { buttonId, panelId } = getTabIds(baseId, id);

          return (
            <button
              type="button"
              key={id}
              id={buttonId}
              className={styles.tab}
              role="tab"
              aria-selected={id === activeId}
              aria-controls={panelId}
              tabIndex={id === activeId ? 0 : -1}
              ref={element => {
                tabRefs.current[index] = element;
              }}
              onClick={() => setActiveId(id)}
            >
              {label}
            </button>
          );
        })}
      </div>

      {items.map(({ id, content }) => {
        const { buttonId, panelId } = getTabIds(baseId, id);

        return (
          <div
            key={id}
            role="tabpanel"
            id={panelId}
            className={styles.panel}
            aria-labelledby={buttonId}
            hidden={id !== activeId}
          >
            {content}
          </div>
        );
      })}
    </div>
  );
}
