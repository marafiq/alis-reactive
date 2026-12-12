import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-notifications", name: "Message", global: "ej.notifications.Message" },
  summary: "A message: EJ2's Message, a line on the page that tells a person how something went, which they can close.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { content: "Discharge saved", severity: "Success", showCloseIcon: true },
  gestures: {
    closed: (page) => page.locator(".e-msg-close-icon").click(),
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
