import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-calendars", name: "TimePicker", global: "ej.calendars.TimePicker" },
  summary: "A time picker: EJ2's TimePicker, which holds the time of day a person chose.",
  generic: "TValue",
  input: { value: "value", committedBy: "change" },
  valueTyped: ["min", "max"],
  html: "<input id=\"subject\" />",
  options: { value: new Date(2026, 0, 5, 9, 30), format: "HH:mm", step: 30, showClearButton: true },
  gestures: {
    focus: (page) => page.locator("#subject").click(),
    cleared: {
      act: async (page) => {
        await page.locator("#subject").click();
        await page.locator(".e-clear-icon").click();
      },
    },
    open: async (page, probe) => {
      await probe.call("hide");
      await page.locator(".e-time-icon").click();
      await page.locator("#subject:focus").waitFor();
      await page.keyboard.press("Escape");
      await page.locator("#subject").press("Alt+ArrowDown");
      await page.locator("#subject:focus").waitFor();
      await page.keyboard.press("Escape");
      await probe.call("show");
    },
    close: async (page, probe) => {
      await probe.call("show");
      await probe.call("hide");
      await page.locator(".e-time-icon").click();
      await page.locator("#subject:focus").waitFor();
      await page.keyboard.press("Escape");
      await page.locator(".e-time-icon").click();
      await page.locator(".e-time-icon").click();
    },
    change: async (page) => {
      await page.locator(".e-time-icon").click();
      await page.getByRole("option", { name: "10:30" }).click();
    },
    blur: async (page) => {
      await page.locator("#subject").click();
      await page.mouse.click(900, 650);
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
