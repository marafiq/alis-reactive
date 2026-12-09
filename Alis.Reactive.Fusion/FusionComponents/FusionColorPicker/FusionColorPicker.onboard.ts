import { slice } from "../../Onboarding/slice.ts";
import type { Page } from "playwright-core";

const open = async (page: Page): Promise<void> => {
  const button = page.locator(".e-colorpicker-wrapper .e-dropdown-btn").first();
  if ((await button.getAttribute("aria-expanded")) !== "true") await button.click();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "ColorPicker", global: "ej.inputs.ColorPicker" },
  summary: "A color picker: EJ2's ColorPicker, a color a person picks from a palette or a picker that opens below a button.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  html: "<input id=\"subject\" type=\"color\" />",
  options: { value: "#008000ff", mode: "Palette" },
  gestures: {
    beforeOpen: open,
    select: async (page) => {
      await open(page);
      await page.locator(".e-colorpicker-popup .e-tile").nth(3).click();
    },
    change: async (page) => {
      await open(page);
      await page.locator(".e-colorpicker-popup .e-tile").nth(5).click();
      await page.locator(".e-colorpicker-popup .e-apply").click();
    },
    beforeClose: async (page) => {
      await open(page);
      await page.locator(".e-colorpicker-popup .e-cancel").click();
    },
    beforeModeSwitch: async (page) => {
      await open(page);
      await page.locator(".e-colorpicker-popup .e-mode-switch-btn").click();
    },
    onModeSwitch: async (page, probe) => {
      await open(page);
      await page.locator(".e-colorpicker-popup .e-mode-switch-btn").click();
      await probe.call("toggle");
      await probe.call("toggle");
    },
  },
});
