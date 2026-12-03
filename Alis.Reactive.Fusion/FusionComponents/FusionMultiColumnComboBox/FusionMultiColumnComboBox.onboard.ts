import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-multicolumn-combobox", name: "MultiColumnComboBox", global: "ej.multicolumncombobox.MultiColumnComboBox" },
  summary: "A multi-column combo box: EJ2's MultiColumnComboBox, a list of rows shown in columns that a person chooses one row from, which holds the text of the row's value.",
  generic: "TValue",
  input: { value: "value", committedBy: "change" },
  html: "<input id=\"subject\" />",
  options: {
    dataSource: [{ code: "N1", label: "North 1", ward: "North" }, { code: "N2", label: "North 2", ward: "North" }, { code: "S1", label: "South 1", ward: "South" }],
    fields: { text: "label", value: "code", groupBy: "ward" },
    columns: [{ field: "label", header: "Bed", width: 120 }, { field: "ward", header: "Ward", width: 120 }],
    value: "N1",
    popupHeight: "200px",
  },
  gestures: {
    open: (page) => page.locator(".e-multicolumn-list-icon").click(),
    select: (page) => page.getByRole("gridcell", { name: "South 1" }).click(),
    filtering: async (page) => {
      await page.locator("#subject").click();
      await page.keyboard.press("ControlOrMeta+a");
      await page.keyboard.type("zz");
    },
    close: (page) => page.mouse.click(600, 400),
  },
  unraisable: {
    actionFailure: "MultiColumnComboBox raises it from setGridData when a DataManager's query fails, and from onActionFailure when its grid's request fails, and a DataManager has no door on a component",
    actionFailureTemplate: "MultiColumnComboBox.l10nUpdate shows it from onActionFailure when its grid's request fails, and a DataManager has no door on a component",
  },
});
