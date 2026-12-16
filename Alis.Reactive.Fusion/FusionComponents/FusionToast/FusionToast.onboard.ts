import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-notifications", name: "Toast", global: "ej.notifications.Toast" },
  summary: "A toast: EJ2's Toast, a short notice that pops up over the page, which a person reads, clicks or closes.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { title: "Medication due", content: "Room 12 at 14:00", timeOut: 0, showCloseButton: true, position: { X: "Right", Y: "Top" } },
  gestures: {
    beforeSanitizeHtml: (_page, probe) => probe.call("show"),
    beforeOpen: (_page, probe) => probe.call("show"),
    open: (_page, probe) => probe.call("show"),
    click: async (page, probe) => {
      await probe.call("show");
      await page.locator(".e-toast").first().click();
    },
    beforeClose: async (page, probe) => {
      await probe.call("show");
      await page.locator(".e-toast-close-icon").first().click();
    },
    close: async (page, probe) => {
      await probe.call("show");
      await page.locator(".e-toast-close-icon").first().click();
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
