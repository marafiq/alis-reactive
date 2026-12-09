import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-calendars", name: "Calendar", global: "ej.calendars.Calendar" },
  summary: "A calendar: EJ2's Calendar, a month on the page where a person picks a day.",
  generic: "TValue",
  input: { value: "value", committedBy: "change" },
  valueTyped: ["min", "max"],
  html: "<div id=\"subject\"></div>",
  options: { value: new Date(2026, 0, 5) },
  gestures: {
    change: (page) => page.locator("td.e-cell:not(.e-other-month)").getByText("6", { exact: true }).click(),
    navigated: (page) => page.locator(".e-next").click(),
    renderDayCell: (page) => page.locator(".e-prev").click(),
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
