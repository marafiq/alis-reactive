import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "Breadcrumb", global: "ej.navigations.Breadcrumb" },
  summary: "A breadcrumb: EJ2's Breadcrumb, the trail of places above the current one, each a link back.",
  generic: null,
  html: "<nav id=\"subject\"></nav>",
  options: { items: [{ text: "Home", url: "#home" }, { text: "Wards", url: "#wards" }, { text: "Ward 3" }], enableNavigation: false },
  gestures: {
    itemClick: (page) => page.getByText("Wards", { exact: true }).click(),
  },
});
