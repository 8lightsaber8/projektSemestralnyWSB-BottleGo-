type TabIds = {
  buttonId: string;
  panelId: string;
};

export function getTabIds(baseId: string, id: string): TabIds {
  const buttonId = `${baseId}-tab-${id}`;
  const panelId = `${baseId}-panel-${id}`;

  return { buttonId, panelId };
}
