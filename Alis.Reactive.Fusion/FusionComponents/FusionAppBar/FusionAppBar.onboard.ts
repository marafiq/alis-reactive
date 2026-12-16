import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "AppBar", global: "ej.navigations.AppBar" },
  summary: "An app bar: EJ2's AppBar, the bar across the top of a page that holds its title and main commands.",
  generic: null,
  html: "<header id=\"subject\"><span>Resident records</span></header>",
  options: { colorMode: "Primary", position: "Top" },
  gestures: {
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
