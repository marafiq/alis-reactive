import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "MaskedTextBox", global: "ej.inputs.MaskedTextBox" },
  summary: "A masked text box: EJ2's MaskedTextBox, text a person types into a fixed pattern such as a phone number.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  html: "<input id=\"subject\" />",
  options: { mask: "000-000-0000", value: "5551234567", placeholder: "Phone", floatLabelType: "Auto" },
  gestures: {
    focus: (page) => page.locator("#subject").click(),
    change: async (page) => {
      await page.locator("#subject").click();
      await page.keyboard.press("End");
      await page.keyboard.press("Backspace");
      await page.keyboard.type("9");
      await page.mouse.click(600, 400);
    },
    blur: async (page) => { await page.locator("#subject").click(); await page.mouse.click(600, 400); },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
