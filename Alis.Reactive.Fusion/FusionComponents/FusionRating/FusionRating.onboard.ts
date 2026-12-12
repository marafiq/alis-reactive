import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "Rating", global: "ej.inputs.Rating" },
  summary: "A rating: EJ2's Rating, a row of symbols a person clicks to give a score.",
  generic: null,
  input: { value: "value", committedBy: "valueChanged" },
  html: "<input id=\"subject\" />",
  options: { value: 2, showLabel: true, showTooltip: true },
  gestures: {
    valueChanged: async (page, probe) => {
      await page.locator(".e-rating-item-container").nth(3).click();
      await probe.call("reset");
    },
    onItemHover: (page) => page.locator(".e-rating-item-container").nth(1).hover(),
    beforeItemRender: (_page, probe) => probe.call("setProperties", { itemsCount: 6 }),
  },
});
