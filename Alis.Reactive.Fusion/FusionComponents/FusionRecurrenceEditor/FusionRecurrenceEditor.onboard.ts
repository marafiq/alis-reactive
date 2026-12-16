import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-schedule", name: "RecurrenceEditor", global: "ej.schedule.RecurrenceEditor" },
  summary: "A recurrence editor: EJ2's RecurrenceEditor, the fields where a person sets how often something repeats, which hold the rule they built.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  html: "<div id=\"subject\"></div>",
  options: { value: "FREQ=DAILY;INTERVAL=1", startDate: new Date(2026, 0, 5) },
  gestures: {
    change: async (page) => {
      await page.locator(".e-repeat-element").locator("..").click();
      await page.getByRole("option", { name: "Weekly" }).click();
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
