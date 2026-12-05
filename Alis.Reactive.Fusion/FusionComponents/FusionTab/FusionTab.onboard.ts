import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "Tab", global: "ej.navigations.Tab" },
  summary: "A tab set: EJ2's Tab, panels a person switches between by their headers.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { items: [{ header: { text: "Overview" }, content: "First" }, { header: { text: "Notes" }, content: "Second" }] },
  gestures: {
    selecting: (page) => page.getByRole("tab", { name: "Notes" }).click(),
    selected: (page) => page.getByRole("tab", { name: "Overview" }).click(),
    adding: (_page, probe) => probe.call("addTab", [{ header: { text: "Visits" }, content: "Third" }], 2),
    added: (_page, probe) => probe.call("addTab", [{ header: { text: "Diet" }, content: "Fourth" }], 2),
    removing: (_page, probe) => probe.call("removeTab", 1),
    removed: (_page, probe) => probe.call("removeTab", 1),
    destroyed: (_page, probe) => probe.call("destroy"),
    onDragStart: {
      options: { allowDragAndDrop: true },
      act: async (page, probe) => {
        const from = await probe.box(page.getByRole("tab", { name: "Overview" }));
        const to = await probe.box(page.getByRole("tab", { name: "Notes" }));
        await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
        await page.mouse.down();
        await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2, { steps: 4 });
        await page.mouse.move(to.x + to.width - 4, to.y + to.height / 2, { steps: 8 });
        await page.mouse.up();
      },
    },
    dragging: {
      options: { allowDragAndDrop: true },
      act: async (page, probe) => {
        const from = await probe.box(page.getByRole("tab", { name: "Overview" }));
        const to = await probe.box(page.getByRole("tab", { name: "Notes" }));
        await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
        await page.mouse.down();
        await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2, { steps: 4 });
        await page.mouse.move(to.x + to.width - 4, to.y + to.height / 2, { steps: 8 });
        await page.mouse.up();
      },
    },
    dragged: {
      options: { allowDragAndDrop: true },
      act: async (page, probe) => {
        const from = await probe.box(page.getByRole("tab", { name: "Overview" }));
        const to = await probe.box(page.getByRole("tab", { name: "Notes" }));
        await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
        await page.mouse.down();
        await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2, { steps: 4 });
        await page.mouse.move(to.x + to.width - 4, to.y + to.height / 2, { steps: 8 });
        await page.mouse.up();
      },
    },
  },
});
