import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const doses = [
  { id: "d1", medicine: "Paracetamol", status: "Due", ward: "North" },
  { id: "d2", medicine: "Insulin", status: "Due", ward: "South" },
  { id: "d3", medicine: "Warfarin", status: "Given", ward: "North" },
];

const moveCard: Gesture = async (page, probe) => {
  const from = await probe.box(page.locator(".e-card", { hasText: "Paracetamol" }));
  const to = await probe.box(page.locator(".e-content-cells").nth(1));
  await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
  await page.mouse.down();
  await page.mouse.move(from.x + from.width / 2 + 20, from.y + from.height / 2 + 5, { steps: 4 });
  await page.mouse.move(to.x + to.width / 2, to.y + 20, { steps: 8 });
  await page.mouse.up();
};

const moveColumn: OwnPage = {
  options: { allowColumnDragAndDrop: true },
  act: async (page, probe) => {
    const from = await probe.box(page.locator(".e-header-cells").first());
    const to = await probe.box(page.locator(".e-header-cells").nth(1));
    await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
    await page.mouse.down();
    await page.mouse.move(from.x + from.width / 2 + 20, from.y + from.height / 2, { steps: 4 });
    await page.mouse.move(to.x + to.width - 10, to.y + to.height / 2, { steps: 8 });
    await page.mouse.up();
  },
};

const dialog: Gesture = async (page) => {
  await page.locator(".e-card", { hasText: "Insulin" }).dblclick();
  await page.getByRole("button", { name: "Cancel" }).click();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-kanban", name: "Kanban", global: "ej.kanban.Kanban" },
  summary: "A Kanban board: EJ2's Kanban, cards in columns by the value of their key member.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: {
    dataSource: doses,
    keyField: "status",
    columns: [{ headerText: "To give", keyField: "Due" }, { headerText: "Given", keyField: "Given" }],
    cardSettings: { headerField: "id", contentField: "medicine" },
    enableTooltip: true,
  },
  gestures: {
    cardClick: (page) => page.locator(".e-card", { hasText: "Warfarin" }).click(),
    dialogOpen: dialog,
    dialogClose: dialog,
    cardDoubleClick: dialog,
    tooltipTemplate: (page) => page.locator(".e-card", { hasText: "Warfarin" }).hover(),
    dragStart: moveCard,
    drag: moveCard,
    dragStop: moveCard,
    actionBegin: moveCard,
    actionComplete: moveCard,
    columnDragStart: moveColumn,
    columnDrag: moveColumn,
    columnDrop: moveColumn,
    dataSourceChanged: { options: { dataSource: { result: doses, count: 3 } }, act: moveCard },
  },
  unraisable: {
    actionFailure: "EJ2 raises it in Data.dataManagerFailure when a DataManager query fails, and the shared DataManager has no door on a component",
    dataStateChange: "EJ2 raises it in Data.eventPromise for rows the page binds as { result, count } only once the page's code calls the endEdit that dataSourceChanged hands it, and the probe's listener calls nothing it is handed",
  },
});
