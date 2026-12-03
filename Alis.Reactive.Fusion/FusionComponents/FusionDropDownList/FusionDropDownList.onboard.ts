import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-dropdowns", name: "DropDownList", global: "ej.dropdowns.DropDownList" },
  summary: "A drop-down list: EJ2's DropDownList, one choice picked from a list that opens below the field.",
  generic: "TValue",
  input: { value: "value", committedBy: "change" },
  arguments: { FieldSettingsModel: "FusionDropDownListFields<TRow>" },
  takesNull: ["noRecordsTemplate"],
  html: "<input id=\"subject\" />",
  options: {
    dataSource: [{ id: "apple", name: "Apple", kind: "Fruit" }, { id: "banana", name: "Banana", kind: "Fruit" }, { id: "cherry", name: "Cherry", kind: "Berry" }],
    fields: { text: "name", value: "id", groupBy: "kind" },
    allowResize: true,
    value: "apple",
    allowFiltering: true,
    popupHeight: "200px",
    debounceDelay: 0,
  },
  gestures: {
    open: (page) => page.locator(".e-ddl.e-input-group").click(),
    select: (page) => page.getByRole("option", { name: "Banana" }).click(),
    filtering: async (page) => {
      await page.locator(".e-ddl.e-input-group").click();
      await page.locator(".e-filter-parent input").pressSequentially("zz");
    },
    blur: (page) => page.mouse.click(600, 400),
    resizeStart: async (page, probe) => {
      await page.locator(".e-ddl.e-input-group").click();
      const handle = await probe.box(page.locator(".e-resizer-right"));
      await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
      await page.mouse.down();
      await page.mouse.move(handle.x + 40, handle.y + 30, { steps: 4 });
      await page.mouse.up();
    },
    change: (_page, probe) => probe.call("clear"),
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    actionFailure: "EJ2 raises it when a DataManager request fails, and the shared DataManager has no door on a component",
    actionFailureTemplate: "EJ2 shows it when a DataManager request fails, and the shared DataManager has no door on a component",
  },
});
