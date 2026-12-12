import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

const drag: Gesture = async (page, probe) => {
  const panel = await probe.box(page.locator("#census"));
  await page.mouse.move(panel.x + panel.width / 2, panel.y + 15);
  await page.mouse.down();
  await page.mouse.move(panel.x + panel.width * 2.5, panel.y + panel.height * 1.5, { steps: 10 });
  await page.mouse.up();
};

const resize: Gesture = async (page, probe) => {
  await page.locator("#falls").hover();
  const handle = await probe.box(page.locator("#falls .e-south-east"));
  await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
  await page.mouse.down();
  await page.mouse.move(handle.x + 200, handle.y + 150, { steps: 10 });
  await page.mouse.up();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-layouts", name: "DashboardLayout", global: "ej.layouts.DashboardLayout" },
  summary: "A dashboard layout: EJ2's DashboardLayout, panels on a grid a person drags to new places and resizes.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: {
    columns: 4,
    cellSpacing: [10, 10],
    allowResizing: true,
    panels: [
      { id: "census", sizeX: 1, sizeY: 1, row: 0, col: 0, header: "Census", content: "42 residents" },
      { id: "falls", sizeX: 1, sizeY: 1, row: 0, col: 1, header: "Falls", content: "2 this week" },
    ],
  },
  gestures: {
    dragStart: drag,
    drag: drag,
    dragStop: drag,
    change: drag,
    resizeStart: resize,
    resize: resize,
    resizeStop: resize,
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
