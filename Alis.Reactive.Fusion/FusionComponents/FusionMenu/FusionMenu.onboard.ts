import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "Menu", global: "ej.navigations.Menu" },
  summary: "A menu: EJ2's Menu, a bar of commands whose items open lists of further commands.",
  generic: null,
  html: "<ul id=\"subject\"></ul>",
  options: { items: [{ text: "Residents", items: [{ text: "Admit" }, { text: "Discharge" }] }, { text: "Wards" }], showItemOnClick: true },
  gestures: {
    beforeOpen: (page) => page.getByRole("menuitem", { name: "Residents" }).click(),
    onOpen: (page) => page.getByRole("menuitem", { name: "Residents" }).click(),
    select: async (page) => {
      await page.getByRole("menuitem", { name: "Residents" }).click();
      await page.getByRole("menuitem", { name: "Admit" }).click();
    },
    beforeClose: async (page) => {
      await page.getByRole("menuitem", { name: "Residents" }).click();
      await page.locator(".e-menu-popup .e-ul:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    onClose: async (page, probe) => {
      await page.getByRole("menuitem", { name: "Residents" }).click();
      await page.locator(".e-menu-popup .e-ul:focus").waitFor();
      await page.keyboard.press("Escape");
      await probe.call("close");
    },
  },
});
