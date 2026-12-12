import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-calendars", name: "DatePicker", global: "ej.calendars.DatePicker" },
  summary: "A date picker: EJ2's DatePicker, which holds the day a person chose.",
  generic: "TValue",
  input: { value: "value", committedBy: "change" },
  valueTyped: ["min", "max"],
  takesNull: ["format", "inputFormats", "keyConfigs", "width", "placeholder", "firstDayOfWeek"],
  html: "<input id=\"subject\" />",
  options: { value: new Date(2026, 0, 5), format: "yyyy-MM-dd", showClearButton: true },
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
      await page.locator(".e-date-icon").click();
      await page.locator("#subject:focus").waitFor();
      await page.keyboard.press("Escape");
      await page.locator("#subject").press("Alt+ArrowDown");
      await page.locator("#subject:focus").waitFor();
      await page.keyboard.press("Escape");
      await probe.call("show");
    },
    navigated: async (page, probe) => {
      await probe.call("show");
      await page.locator(".e-popup-open .e-next").click();
      await probe.call("navigateTo", "Year", new Date(2026, 5, 1));
    },
    close: async (page, probe) => {
      await probe.call("show");
      await probe.call("hide");
      await page.locator(".e-date-icon").click();
      await page.locator("#subject:focus").waitFor();
      await page.keyboard.press("Escape");
      await page.locator(".e-date-icon").click();
      await page.locator(".e-date-icon").click();
    },
    change: async (page) => {
      await page.locator("#subject").fill("2026-01-06");
      await page.mouse.click(900, 650);
    },
    blur: async (page) => {
      await page.locator("#subject").click();
      await page.mouse.click(900, 650);
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
