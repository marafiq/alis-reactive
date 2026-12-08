import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "Slider", global: "ej.inputs.Slider" },
  summary: "A slider: EJ2's Slider, a value or a range a person picks by dragging a handle along a track.",
  generic: "TValue",
  input: { value: "value", committedBy: "changed" },
  html: "<div id=\"subject\"></div>",
  options: { min: 0, max: 10, step: 1, value: 3, ticks: { placement: "After", largeStep: 5, smallStep: 1, showSmallTicks: true }, tooltip: { isVisible: true, placement: "Before", showOn: "Always" } },
  gestures: {
    change: async (page) => {
      await page.locator(".e-handle").first().click();
      await page.keyboard.press("ArrowRight");
    },
    changed: async (page) => {
      await page.locator(".e-handle").first().click();
      await page.keyboard.press("ArrowRight");
      await page.mouse.click(600, 400);
    },
    renderingTicks: (_page, probe) => probe.call("setProperties", { ticks: { placement: "Before", largeStep: 5, smallStep: 1, showSmallTicks: true } }),
  },
});
