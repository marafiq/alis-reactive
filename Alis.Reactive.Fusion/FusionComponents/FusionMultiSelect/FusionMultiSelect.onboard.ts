import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-dropdowns", name: "MultiSelect", global: "ej.dropdowns.MultiSelect" },
  summary: "A multi-select box: EJ2's MultiSelect, which holds the list of values a person chose from its items.",
  generic: "TValue",
  input: { value: "value", committedBy: "change" },
  html: "<input id=\"subject\" />",
  options: {
    dataSource: [{ code: "penicillin", name: "Penicillin", kind: "Drug" }, { code: "latex", name: "Latex", kind: "Material" }, { code: "peanuts", name: "Peanuts", kind: "Food" }],
    fields: { text: "name", value: "code", groupBy: "kind" },
    value: ["penicillin"],
    allowFiltering: true,
    allowCustomValue: true,
    allowResize: true,
    popupHeight: "200px",
    debounceDelay: 0,
  },
  gestures: {
    open: (page) => page.locator(".e-multi-select-wrapper").click(),
    tagging: (page) => page.getByRole("option", { name: "Latex" }).click(),
    blur: (page) => page.mouse.click(600, 400),
    chipSelection: async (page) => {
      await page.locator(".e-multi-select-wrapper").click();
      await page.locator(".e-multi-select-wrapper input:focus").waitFor();
      await page.keyboard.press("Escape");
      await page.locator(".e-chips").first().click();
    },
    removing: async (page) => {
      await page.locator(".e-chips-close").first().click();
      await page.mouse.click(600, 400);
    },
    filtering: async (page) => {
      await page.locator(".e-multi-select-wrapper").click();
      await page.locator(".e-multi-select-wrapper input:focus").waitFor();
      await page.keyboard.type("zz");
      await page.mouse.click(600, 400);
    },
    customValueSelection: async (page) => {
      await page.locator(".e-multi-select-wrapper").click();
      await page.locator(".e-multi-select-wrapper input:focus").waitFor();
      await page.keyboard.type("Sesame");
      await page.keyboard.press("Enter");
      await page.mouse.click(600, 400);
    },
    resizeStart: async (page, probe) => {
      await page.locator(".e-multi-select-wrapper").click();
      const handle = await probe.box(page.locator(".e-resizer-right"));
      await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
      await page.mouse.down();
      await page.mouse.move(handle.x + 40, handle.y + 30, { steps: 4 });
      await page.mouse.up();
      await page.mouse.click(600, 400);
    },
    selectedAll: {
      options: { mode: "CheckBox", showSelectAll: true },
      inject: ["dropdowns.CheckBoxSelection"],
      act: async (page, probe) => {
        await page.locator(".e-multi-select-wrapper").click();
        await page.locator(".e-selectall-parent").click();
        await page.mouse.click(600, 400);
        await probe.call("selectAll", false);
      },
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    actionFailure: "DropDownBase.onActionFailure raises it from setListData when a DataManager's query fails, and a DataManager has no door on a component",
    actionFailureTemplate: "DropDownBase.l10nUpdate shows it from onActionFailure when a DataManager's query fails, and a DataManager has no door on a component",
  },
});
