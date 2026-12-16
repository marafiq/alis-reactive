import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-calendars", name: "DateRangePicker", global: "ej.calendars.DateRangePicker" },
  summary: "A date range picker: EJ2's DateRangePicker, which holds the first and the last day of the range a person chose.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  html: "<input id=\"subject\" />",
  options: { value: [new Date(2026, 0, 5), new Date(2026, 0, 9)], format: "yyyy-MM-dd", showClearButton: true },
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
      await page.locator(".e-range-icon").click();
      await page.locator(".e-calendar-content-table:focus").waitFor();
      await page.keyboard.press("Escape");
      await page.locator("#subject").press("Alt+ArrowDown");
      await page.locator(".e-calendar-content-table:focus").waitFor();
      await page.keyboard.press("Escape");
      await probe.call("show");
    },
    navigated: (page) => page.locator(".e-left-calendar .e-prev").click(),
    close: async (page, probe) => {
      await probe.call("show");
      await probe.call("hide");
      await page.locator(".e-range-icon").click();
      await page.locator(".e-calendar-content-table:focus").waitFor();
      await page.keyboard.press("Escape");
      await page.locator(".e-range-icon").click();
      await page.locator(".e-range-icon").click();
    },
    select: async (page) => {
      await page.locator(".e-range-icon").click();
      await page.locator(".e-left-calendar .e-day").nth(10).click();
      await page.locator(".e-left-calendar .e-day").nth(14).click();
    },
    change: (page) => page.mouse.click(900, 650),
    blur: async (page) => {
      await page.locator("#subject").click();
      await page.mouse.click(900, 650);
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
