import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "Accordion", global: "ej.navigations.Accordion" },
  summary: "An accordion: EJ2's Accordion, stacked sections a person opens and closes by their headers.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { items: [{ header: "Medication", content: "Morning doses" }, { header: "Allergies", content: "Penicillin" }] },
  gestures: {
    clicked: (page) => page.locator(".e-acrdn-header").nth(0).click(),
    expanding: (page) => page.locator(".e-acrdn-header").nth(1).click(),
    expanded: (page) => page.locator(".e-acrdn-header").nth(1).click(),
    destroyed: (_page, probe) => probe.call("destroy"),
    itemTemplate: {
      options: { items: [], dataSource: [{ header: "Diet", content: "Soft food" }], headerTemplate: "${header}" },
      act: (page) => page.locator(".e-acrdn-header").first().click(),
    },
  },
});
