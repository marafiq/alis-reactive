import { slice } from "../../Onboarding/slice.ts";
import type { Page } from "playwright-core";

const open = async (page: Page): Promise<void> => {
  const arrow = page.locator(".e-split-btn-wrapper .e-dropdown-btn");
  if ((await arrow.getAttribute("aria-expanded")) !== "true") await arrow.click();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-splitbuttons", name: "SplitButton", global: "ej.splitbuttons.SplitButton" },
  summary: "A split button: EJ2's SplitButton, a button for one action beside an arrow that opens a list of others.",
  generic: null,
  html: "<button id=\"subject\">Visit</button>",
  options: { content: "Visit", items: [{ text: "Edit", id: "edit", iconCss: "e-icons e-edit" }, { separator: true }, { text: "Delete", id: "delete" }] },
  gestures: {
    click: (page) => page.locator("#subject").click(),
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
  unraisable: {
    itemTemplate: "createSecondaryButton builds the inner DropDownButton's model without itemTemplate, so EJ2 never renders it for a SplitButton",
  },
});
