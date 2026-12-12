import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "Sidebar", global: "ej.navigations.Sidebar" },
  summary: "A sidebar: EJ2's Sidebar, a panel that slides in beside the page and out again.",
  generic: null,
  html: "<aside id=\"subject\">Resident menu</aside>",
  options: { type: "Over", isOpen: false, width: "240px" },
  gestures: {
    open: (_page, probe) => probe.call("show"),
    change: (_page, probe) => probe.call("toggle"),
    close: async (_page, probe) => {
      await probe.call("show");
      await probe.call("hide");
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
