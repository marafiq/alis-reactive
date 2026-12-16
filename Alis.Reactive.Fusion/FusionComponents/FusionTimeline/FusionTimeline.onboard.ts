import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-layouts", name: "Timeline", global: "ej.layouts.Timeline" },
  summary: "A timeline: EJ2's Timeline, events in the order they happened, each with its time beside it.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { items: [{ content: "Admitted", oppositeContent: "09:00" }, { content: "Assessed", oppositeContent: "10:30" }] },
  gestures: {
    beforeItemRender: (_page, probe) => probe.call("setProperties", { items: [{ content: "Admitted", oppositeContent: "09:00" }, { content: "Discharged", oppositeContent: "16:00" }] }),
  },
});
