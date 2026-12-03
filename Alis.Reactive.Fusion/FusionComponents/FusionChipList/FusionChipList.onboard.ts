import { slice } from "../../Onboarding/slice.ts";
import type { OwnPage } from "../../Onboarding/facts.ts";

const reorder: OwnPage = {
  options: { allowDragAndDrop: true },
  act: async (page, probe) => {
    const from = await probe.box(page.getByText("Penicillin", { exact: true }));
    const to = await probe.box(page.getByText("Peanuts", { exact: true }));
    await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
    await page.mouse.down();
    await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2 + 10, { steps: 4 });
    await page.mouse.move(to.x + to.width / 2, to.y + to.height / 2 + 4, { steps: 8 });
    await page.mouse.up();
  },
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-buttons", name: "ChipList", global: "ej.buttons.ChipList" },
  summary: "A chip list: EJ2's ChipList, a row of chips a person clicks, chooses or deletes.",
  generic: null,
  returns: { getSelectedChips: "SelectedItems" },
  html: "<div id=\"subject\"></div>",
  options: { chips: ["Penicillin", "Latex", "Peanuts"], selection: "Multiple", selectedChips: [0], enableDelete: true },
  gestures: {
    beforeClick: (page) => page.getByText("Latex", { exact: true }).click(),
    click: (page) => page.getByText("Peanuts", { exact: true }).click(),
    delete: (page) => page.locator(".e-chip-delete").first().click(),
    deleted: (page) => page.locator(".e-chip-delete").first().click(),
    dragStart: reorder,
    dragging: reorder,
    dragStop: reorder,
  },
});
