import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-buttons", name: "SpeedDial", global: "ej.buttons.SpeedDial" },
  summary: "A speed dial: EJ2's SpeedDial, a floating button a person presses to open a set of related actions and pick one.",
  generic: null,
  html: "<button id=\"subject\"></button>",
  options: {
    items: [
      { text: "Edit", iconCss: "e-icons e-edit" },
      { text: "Print", iconCss: "e-icons e-print" },
    ],
    content: "Actions",
    openIconCss: "e-icons e-plus",
    closeIconCss: "e-icons e-close",
    position: "BottomRight",
  },
  gestures: {
    beforeOpen: (page) => page.locator("#subject").click(),
    onOpen: (page) => page.locator("#subject").click(),
    clicked: async (page) => {
      await page.locator("#subject").click();
      await page.getByText("Print", { exact: true }).click();
    },
    beforeClose: async (page) => {
      await page.locator("#subject").click();
      await page.locator("#subject").click();
    },
    onClose: async (page) => {
      await page.locator("#subject").click();
      await page.locator("#subject").click();
    },
    beforeItemRender: (_page, probe) => probe.call("setProperties", { items: [{ text: "Share", iconCss: "e-icons e-share" }] }),
  },
});
