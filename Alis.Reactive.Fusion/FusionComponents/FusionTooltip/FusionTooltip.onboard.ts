import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-popups", name: "Tooltip", global: "ej.popups.Tooltip" },
  summary: "A tooltip: EJ2's Tooltip, a note that appears beside an element a person points at.",
  generic: null,
  html: "<button id=\"subject\" style=\"margin:120px\">Allergy</button>",
  options: { content: "Penicillin" },
  gestures: {
    beforeRender: (page) => page.locator("#subject").hover(),
    beforeOpen: (page) => page.locator("#subject").hover(),
    afterOpen: (page) => page.locator("#subject").hover(),
    beforeClose: async (page) => {
      await page.locator("#subject").hover();
      await page.mouse.move(5, 5);
    },
    afterClose: async (page) => {
      await page.locator("#subject").hover();
      await page.mouse.move(5, 5);
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
