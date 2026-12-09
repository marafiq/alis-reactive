import { slice } from "../../Onboarding/slice.ts";
import type { Page } from "playwright-core";

const open = async (page: Page): Promise<void> => {
  if ((await page.locator("#subject").getAttribute("aria-expanded")) !== "true") await page.locator("#subject").click();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-splitbuttons", name: "DropDownButton", global: "ej.splitbuttons.DropDownButton" },
  summary: "A drop-down button: EJ2's DropDownButton, a button that opens a list of actions below it.",
  generic: null,
  html: "<button id=\"subject\">Actions</button>",
  options: { content: "Actions", items: [{ text: "Edit", id: "edit", iconCss: "e-icons e-edit" }, { separator: true }, { text: "Delete", id: "delete" }] },
  gestures: {
    beforeOpen: open,
    open,
    beforeItemRender: open,
    select: async (page) => {
      await open(page);
      await page.getByRole("menuitem", { name: "Edit" }).click();
    },
    beforeClose: async (page) => {
      await open(page);
      await page.mouse.click(600, 400);
    },
    close: async (page, probe) => {
      await open(page);
      await page.mouse.click(600, 400);
      await probe.call("toggle");
      await probe.call("toggle");
    },
  },
});
