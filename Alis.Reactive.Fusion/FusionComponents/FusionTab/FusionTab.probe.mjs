export default {
  root: { module: "@syncfusion/ej2-navigations", name: "Tab", global: "ej.navigations.Tab" },
  summary: "A tab set: EJ2's Tab, panels a person switches between by their headers.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { items: [{ header: { text: "Overview" }, content: "First" }, { header: { text: "Notes" }, content: "Second" }] },
  gestures: {
    selecting: (page) => page.getByRole("tab", { name: "Notes" }).click(),
    selected: (page) => page.getByRole("tab", { name: "Overview" }).click(),
    adding: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].addTab([{ header: { text: "Visits" }, content: "Third" }], 2)),
    added: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].addTab([{ header: { text: "Diet" }, content: "Fourth" }], 2)),
    removing: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].removeTab(1)),
    removed: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].removeTab(1)),
    destroyed: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].destroy()),
    onDragStart: {
      options: { allowDragAndDrop: true },
      act: async (page) => {
        const from = await page.getByRole("tab", { name: "Overview" }).boundingBox();
        const to = await page.getByRole("tab", { name: "Notes" }).boundingBox();
        await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
        await page.mouse.down();
        await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2, { steps: 4 });
        await page.mouse.move(to.x + to.width - 4, to.y + to.height / 2, { steps: 8 });
        await page.mouse.up();
      },
    },
    dragging: {
      options: { allowDragAndDrop: true },
      act: async (page) => {
        const from = await page.getByRole("tab", { name: "Overview" }).boundingBox();
        const to = await page.getByRole("tab", { name: "Notes" }).boundingBox();
        await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
        await page.mouse.down();
        await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2, { steps: 4 });
        await page.mouse.move(to.x + to.width - 4, to.y + to.height / 2, { steps: 8 });
        await page.mouse.up();
      },
    },
    dragged: {
      options: { allowDragAndDrop: true },
      act: async (page) => {
        const from = await page.getByRole("tab", { name: "Overview" }).boundingBox();
        const to = await page.getByRole("tab", { name: "Notes" }).boundingBox();
        await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
        await page.mouse.down();
        await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2, { steps: 4 });
        await page.mouse.move(to.x + to.width - 4, to.y + to.height / 2, { steps: 8 });
        await page.mouse.up();
      },
    },
  },
};
