import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

const drag: Gesture = async (page, probe) => {
  const bar = await probe.box(page.locator(".e-split-bar"));
  await page.mouse.move(bar.x + bar.width / 2, bar.y + bar.height / 2 + 30);
  await page.mouse.down();
  await page.mouse.move(bar.x + 40, bar.y + bar.height / 2 + 30, { steps: 5 });
  await page.mouse.up();
};

const collapseAndExpand: Gesture = async (page) => {
  await page.locator(".e-navigate-arrow.e-arrow-left").click();
  await page.locator(".e-navigate-arrow.e-arrow-right").click();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-layouts", name: "Splitter", global: "ej.layouts.Splitter" },
  summary: "A splitter: EJ2's Splitter, panes side by side a person resizes by dragging the bar between them, or collapses and expands.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { height: "200px", width: "600px", paneSettings: [{ size: "50%", collapsible: true, content: "Census" }, { collapsible: true, content: "Falls" }] },
  gestures: {
    resizeStart: drag,
    resizing: drag,
    resizeStop: drag,
    beforeCollapse: collapseAndExpand,
    collapsed: collapseAndExpand,
    beforeExpand: collapseAndExpand,
    expanded: collapseAndExpand,
    beforeSanitizeHtml: (_page, probe) => probe.call("setProperties", { paneSettings: [{ size: "40%", collapsible: true, content: "Census" }, { collapsible: true, content: "Falls" }] }),
  },
});
