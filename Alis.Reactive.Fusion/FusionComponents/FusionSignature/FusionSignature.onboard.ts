import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "Signature", global: "ej.inputs.Signature" },
  summary: "A signature pad: EJ2's Signature, a canvas a person signs on with a pointer.",
  generic: null,
  html: "<canvas id=\"subject\"></canvas>",
  options: { maxStrokeWidth: 3, strokeColor: "#1f2937" },
  gestures: {
    change: (page) => page.locator("#subject").click(),
    beforeSave: async (page) => {
      await page.locator("#subject").click();
      await page.keyboard.press("Control+s");
    },
  },
});
