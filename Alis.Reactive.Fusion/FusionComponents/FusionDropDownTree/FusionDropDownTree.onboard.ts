import { slice } from "../../Onboarding/slice.ts";

const wings = [
  { code: "east", name: "East wing", wards: [{ code: "north", name: "North ward" }, { code: "south", name: "South ward" }] },
  { code: "west", name: "West wing", wards: [{ code: "garden", name: "Garden ward" }] },
];

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-dropdowns", name: "DropDownTree", global: "ej.dropdowns.DropDownTree" },
  summary: "A drop-down tree: EJ2's DropDownTree, a box whose popup lists nodes in a tree, which holds the values of the chosen nodes.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  html: "<input id=\"subject\" />",
  options: {
    fields: { dataSource: wings, value: "code", text: "name", child: "wards" },
    value: ["north"],
    allowFiltering: true,
    popupHeight: "200px",
  },
  gestures: {
    open: (page) => page.locator(".e-ddt-icon").click(),
    keyPress: async (page) => {
      await page.locator("#subject_filter:focus").waitFor();
      await page.keyboard.press("ArrowDown");
    },
    select: async (page, probe) => {
      const node = await probe.box(page.getByText("West wing", { exact: true }));
      await page.mouse.click(node.x + node.width / 2, node.y + node.height / 2);
    },
    filtering: async (page) => {
      await page.locator(".e-ddt-icon").click();
      await page.locator(".e-filter-wrap input").pressSequentially("zz");
      await page.locator(".e-popup-content.e-no-data").waitFor();
    },
    blur: (page) => page.mouse.click(600, 400),
    customTemplate: {
      options: { mode: "Custom", showCheckBox: true },
      act: async (page) => {
        await page.locator(".e-ddt-icon").click();
        await page.locator(".e-list-item .e-frame").first().click();
        await page.mouse.click(600, 400);
      },
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    actionFailure: "DropDownTree.onActionFailure raises it when its tree's DataManager query fails, and a DataManager has no door on a component",
    actionFailureTemplate: "DropDownTree.l10nUpdate shows it from onActionFailure when its tree's DataManager query fails, and a DataManager has no door on a component",
  },
});
