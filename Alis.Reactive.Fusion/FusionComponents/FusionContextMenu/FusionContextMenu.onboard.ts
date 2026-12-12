import { slice } from "../../Onboarding/slice.ts";
import type { Page } from "playwright-core";

const open = (page: Page): Promise<void> => page.locator("#target").click({ button: "right" });

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "ContextMenu", global: "ej.navigations.ContextMenu" },
  summary: "A context menu: EJ2's ContextMenu, commands that open where a person right-clicks.",
  generic: null,
  html: "<div id=\"target\" style=\"width:300px;height:200px\">Bed 4</div><ul id=\"subject\"></ul>",
  options: { target: "#target", items: [{ text: "Move" }, { text: "Clean", items: [{ text: "Now" }, { text: "Later" }] }] },
  gestures: {
    beforeOpen: open,
    onOpen: open,
    select: async (page) => {
      await open(page);
      await page.getByRole("menuitem", { name: "Move" }).click();
    },
    beforeClose: async (page) => {
      await open(page);
      await page.locator("#subject:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    onClose: async (page) => {
      await open(page);
      await page.locator("#subject:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    beforeItemRender: async (page, probe) => {
      await open(page);
      await page.getByRole("menuitem", { name: "Clean" }).hover();
      await page.getByRole("menuitem", { name: "Later" }).hover();
      await probe.call("close");
    },
  },
});
