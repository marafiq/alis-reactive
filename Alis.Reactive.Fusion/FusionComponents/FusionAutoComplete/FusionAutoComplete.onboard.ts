import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-dropdowns", name: "AutoComplete", global: "ej.dropdowns.AutoComplete" },
  summary: "An autocomplete box: EJ2's AutoComplete, which suggests items as a person types and holds the value of the one chosen.",
  generic: "TValue",
  input: { value: "value", committedBy: "change" },
  html: "<input id=\"subject\" />",
  options: {
    dataSource: [{ code: "penicillin", name: "Penicillin", kind: "Drug" }, { code: "latex", name: "Latex", kind: "Material" }, { code: "peanuts", name: "Peanuts", kind: "Food" }],
    fields: { value: "name", groupBy: "kind" },
    value: "Penicillin",
    allowResize: true,
    popupHeight: "200px",
    debounceDelay: 0,
  },
  gestures: {
    filtering: async (page) => {
      await page.locator("#subject").click();
      await page.keyboard.press("ControlOrMeta+a");
      await page.keyboard.type("La");
    },
    select: (page) => page.getByRole("option", { name: "Latex" }).click(),
    blur: (page) => page.mouse.click(600, 400),
    customValueSpecifier: async (page) => {
      await page.locator("#subject").click();
      await page.keyboard.press("ControlOrMeta+a");
      await page.keyboard.type("Sesame");
      await page.mouse.click(600, 400);
    },
    resizeStart: async (page, probe) => {
      await page.locator("#subject").click();
      await page.keyboard.press("ControlOrMeta+a");
      await page.keyboard.type("P");
      const handle = await probe.box(page.locator(".e-resizer-right"));
      await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
      await page.mouse.down();
      await page.mouse.move(handle.x + 40, handle.y + 30, { steps: 4 });
      await page.mouse.up();
    },
    noRecordsTemplate: async (page) => {
      await page.locator("#subject").click();
      await page.keyboard.press("ControlOrMeta+a");
      await page.keyboard.type("zz");
    },
    change: (_page, probe) => probe.call("clear"),
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    actionFailure: "DropDownBase.onActionFailure raises it from setListData when a DataManager's query fails, and a DataManager has no door on a component",
    actionFailureTemplate: "DropDownBase.l10nUpdate shows it from onActionFailure when a DataManager's query fails, and a DataManager has no door on a component",
  },
});
