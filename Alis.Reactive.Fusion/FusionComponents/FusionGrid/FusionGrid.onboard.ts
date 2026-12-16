import { slice } from "../../Onboarding/slice.ts";
import type { Locator } from "playwright-core";

const filterOperator = {
  from: "data.DataUtil.fnOperators",
  values: {
    Equal: "equal", NotEqual: "notequal", LessThan: "lessthan", GreaterThan: "greaterthan", LessThanOrEqual: "lessthanorequal",
    GreaterThanOrEqual: "greaterthanorequal", Contains: "contains", DoesNotContain: "doesnotcontain", StartsWith: "startswith",
    DoesNotStartWith: "doesnotstartwith", EndsWith: "endswith", DoesNotEndWith: "doesnotendwith", Like: "like", Wildcard: "wildcard",
    IsNull: "isnull", IsNotNull: "isnotnull", IsEmpty: "isempty", IsNotEmpty: "isnotempty", In: "in", NotIn: "notin",
  },
};

const focused = (target: Locator) => target.and(target.page().locator(":focus")).waitFor();

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-grids", name: "Grid", global: "ej.grids.Grid" },
  summary: "A grid: EJ2's Grid, rows of data a person sorts, filters, pages, selects and edits.",
  generic: null,
  inject: ["grids.Page", "grids.Sort", "grids.Filter", "grids.Edit", "grids.Toolbar", "grids.Group", "grids.Search", "grids.Reorder", "grids.Resize", "grids.Selection", "grids.Clipboard"],
  returns: { getBatchChanges: "BatchChanges" },
  fixed: { "hideColumns.hideBy": "field", "showColumns.showBy": "field", "hide.hideBy": "field", "show.showBy": "field" },
  literals: { "filterByColumn.filterOperator": filterOperator, "filterByColumnAsync.filterOperator": filterOperator },
  html: "<div id=\"subject\"></div>",
  options: {
    dataSource: [
      { id: 1, name: "Ada", ward: "North", age: 70 },
      { id: 2, name: "Ben", ward: "South", age: 81 },
      { id: 3, name: "Cy", ward: "North", age: 64 },
    ],
    columns: [
      { field: "id", headerText: "Id", isPrimaryKey: true, width: 80 },
      { field: "name", headerText: "Name", width: 120 },
      { field: "ward", headerText: "Ward", width: 120 },
      { field: "age", headerText: "Age", width: 80 },
    ],
    allowPaging: true,
    pageSettings: { pageSize: 2 },
    allowSorting: true,
    allowFiltering: true,
    allowGrouping: true,
    allowReordering: true,
    allowResizing: true,
    editSettings: { allowEditing: true, allowAdding: true, allowDeleting: true, mode: "Normal" },
    toolbar: ["Add", "Edit", "Delete", "Update", "Cancel", "Search"],
  },
  gestures: {
    rowSelected: (page) => page.getByRole("gridcell", { name: "Ada" }).click(),
    actionComplete: (page) => page.getByRole("columnheader", { name: "Name" }).click(),
    recordDoubleClick: async (page) => {
      await page.getByRole("gridcell", { name: "Ada" }).dblclick();
      await page.locator("#subjectname:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    toolbarClick: async (page) => {
      await page.getByRole("button", { name: "Add" }).click();
      await page.locator("#subjectid:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    beforeCopy: async (page) => {
      await page.getByRole("gridcell", { name: "Ada" }).click();
      await focused(page.getByRole("gridcell", { name: "Ada" }));
      await page.keyboard.press("ControlOrMeta+c");
    },
    columnDragStart: async (page, probe) => {
      const from = await probe.box(page.getByRole("columnheader", { name: "Ward" }));
      const to = await probe.box(page.getByRole("columnheader", { name: "Id" }));
      await page.mouse.move(from.x + 20, from.y + from.height / 2);
      await page.mouse.down();
      await page.mouse.move(to.x + 10, to.y + to.height / 2, { steps: 8 });
      await page.mouse.up();
    },
    resizeStart: async (page, probe) => {
      const header = await probe.box(page.getByRole("columnheader", { name: "Name" }));
      await page.mouse.move(header.x + header.width - 1, header.y + header.height / 2);
      await page.mouse.down();
      await page.mouse.move(header.x + header.width + 40, header.y + header.height / 2, { steps: 4 });
      await page.mouse.up();
    },
    beforeBatchSave: {
      options: { editSettings: { allowEditing: true, allowAdding: true, allowDeleting: true, mode: "Batch", showConfirmDialog: false }, toolbar: ["Add", "Delete", "Update", "Cancel"] },
      act: async (page) => {
        await page.getByRole("gridcell", { name: "Ada" }).dblclick();
        await page.locator("#subjectname").fill("Adan");
        await page.locator("#subjectname:focus").waitFor();
        await page.keyboard.press("Enter");
        await page.getByRole("button", { name: "Cancel" }).click();
        await page.getByRole("gridcell", { name: "Ada" }).dblclick();
        await page.locator("#subjectname").fill("Adan");
        await page.locator("#subjectname:focus").waitFor();
        await page.keyboard.press("Enter");
        await page.getByRole("button", { name: "Add" }).click();
        await page.getByRole("gridcell", { name: "Ben" }).click();
        await page.getByRole("button", { name: "Delete" }).click();
        await page.getByRole("button", { name: "Update" }).click();
      },
    },
    beforeAutoFill: {
      options: { editSettings: { allowEditing: true, mode: "Batch", showConfirmDialog: false }, enableAutoFill: true, selectionSettings: { mode: "Cell", cellSelectionMode: "Box", type: "Multiple" } },
      act: async (page, probe) => {
        await page.getByRole("gridcell", { name: "Ada" }).click();
        const handle = await probe.box(page.locator(".e-autofill"));
        const target = await probe.box(page.getByRole("gridcell", { name: "Ben" }));
        await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
        await page.mouse.down();
        await page.mouse.move(target.x + 10, target.y + target.height / 2, { steps: 6 });
        await page.mouse.up();
        await page.getByRole("gridcell", { name: "North" }).first().click();
        await focused(page.getByRole("gridcell", { name: "North" }).first());
        await page.keyboard.press("ControlOrMeta+c");
        await page.getByRole("gridcell", { name: "South" }).click();
        await focused(page.getByRole("gridcell", { name: "South" }));
        await page.keyboard.press("ControlOrMeta+v");
        await page.getByRole("gridcell", { name: "South" }).waitFor({ state: "detached" });
        await page.getByRole("gridcell", { name: "70" }).click();
        await focused(page.getByRole("gridcell", { name: "70" }));
        await page.keyboard.press("ControlOrMeta+c");
        await page.getByRole("gridcell", { name: "81" }).click();
        await focused(page.getByRole("gridcell", { name: "81" }));
        await page.keyboard.press("ControlOrMeta+v");
        await page.getByRole("gridcell", { name: "81" }).waitFor({ state: "detached" });
      },
    },
    cellSelected: {
      options: { selectionSettings: { mode: "Cell", type: "Single" } },
      act: async (page) => {
        await page.getByRole("gridcell", { name: "Ada" }).click();
        await page.getByRole("gridcell", { name: "Ben" }).click();
      },
    },
    columnSelected: {
      options: { allowSorting: false, selectionSettings: { allowColumnSelection: true } },
      act: async (page) => {
        await page.locator(".e-headercell").nth(1).click({ position: { x: 3, y: 3 } });
        await page.locator(".e-headercell").nth(2).click({ position: { x: 3, y: 3 } });
      },
    },
    checkBoxChange: {
      options: { columns: [{ type: "checkbox", width: 50 }, { field: "id", headerText: "Id", isPrimaryKey: true, width: 80 }, { field: "name", headerText: "Name", width: 120 }] },
      act: (page) => page.locator(".e-row .e-checkbox-wrapper").first().click(),
    },
    columnMenuOpen: {
      options: { showColumnMenu: true, allowSorting: false },
      inject: ["grids.ColumnMenu"],
      act: async (page) => {
        await page.getByRole("columnheader", { name: "Name" }).click();
        await focused(page.getByRole("columnheader", { name: "Name" }));
        await page.keyboard.press("Alt+ArrowDown");
        await page.getByRole("menuitem", { name: "Autofit all columns" }).click();
      },
    },
    contextMenuOpen: {
      options: { contextMenuItems: ["SortAscending", "SortDescending", "Copy"] },
      inject: ["grids.ContextMenu"],
      act: async (page) => {
        await page.getByRole("gridcell", { name: "Ada" }).click({ button: "right" });
        await page.getByRole("menuitem", { name: "Copy" }).click();
      },
    },
    commandClick: {
      options: { columns: [{ field: "id", headerText: "Id", isPrimaryKey: true, width: 80 }, { field: "name", headerText: "Name", width: 120 }, { headerText: "Manage", width: 140, commands: [{ type: "Edit", buttonOption: { content: "Change" } }] }] },
      inject: ["grids.CommandColumn"],
      act: (page) => page.getByRole("button", { name: "Change" }).first().click(),
    },
    detailExpand: {
      options: { detailTemplate: "<div>${name}</div>", allowExcelExport: true, allowPdfExport: true, aggregates: [{ columns: [{ field: "age", type: "Sum", footerTemplate: "Sum ${Sum}" }] }], groupSettings: { columns: ["ward"] } },
      inject: ["grids.DetailRow", "grids.ExcelExport", "grids.PdfExport", "grids.Aggregate"],
      act: async (page, probe) => {
        await page.locator(".e-detailrowcollapse").first().click();
        await page.locator(".e-detailrowexpand").first().click();
        await page.locator(".e-detailrowcollapse").first().click();
        await Promise.all([page.waitForEvent("download"), probe.call("excelExport")]);
        await Promise.all([page.waitForEvent("download"), probe.call("pdfExport")]);
        await probe.call("destroy");
      },
    },
    exportDetailDataBound: {
      options: { childGrid: { dataSource: [{ id: 1, visit: "Morning" }, { id: 2, visit: "Evening" }], queryString: "id", columns: [{ field: "visit", headerText: "Visit", width: 120 }] }, allowExcelExport: true },
      inject: ["grids.DetailRow", "grids.ExcelExport"],
      act: async (page, probe) => {
        await page.locator(".e-detailrowcollapse").first().click();
        await page.getByRole("gridcell", { name: "Morning" }).waitFor();
        await Promise.all([page.waitForEvent("download"), probe.call("excelExport")]);
      },
    },
    beforeOpenColumnChooser: {
      options: { showColumnChooser: true, toolbar: ["ColumnChooser"] },
      inject: ["grids.ColumnChooser"],
      act: (page) => page.getByRole("button", { name: "Columns" }).click(),
    },
    beforeCustomFilterOpen: {
      options: { filterSettings: { type: "Excel" }, allowSorting: false },
      act: async (page) => {
        await page.getByRole("columnheader", { name: "Name" }).click();
        await focused(page.getByRole("columnheader", { name: "Name" }));
        await page.getByRole("columnheader", { name: "Name" }).locator(".e-filtermenudiv").click();
        await page.locator(".e-excelfilter li", { hasText: "Text Filters" }).hover();
        await page.locator("li", { hasText: "Custom Filter" }).last().click();
      },
    },
    dataStateChange: {
      options: { dataSource: { result: [{ id: 1, name: "Ada", ward: "North", age: 70 }, { id: 2, name: "Ben", ward: "South", age: 81 }], count: 3 }, allowSorting: false, filterSettings: { type: "Excel" } },
      act: async (page) => {
        await page.getByRole("columnheader", { name: "Ward" }).click();
        await focused(page.getByRole("columnheader", { name: "Ward" }));
        await page.keyboard.press("Alt+ArrowDown");
        await page.locator(".e-numericitem").nth(1).click();
      },
    },
    dataSourceChanged: {
      options: { dataSource: { result: [{ id: 1, name: "Ada", ward: "North", age: 70 }, { id: 2, name: "Ben", ward: "South", age: 81 }], count: 3 }, toolbar: ["Edit", "Update"] },
      act: async (page) => {
        await page.getByRole("gridcell", { name: "Ada" }).click();
        await page.getByRole("button", { name: "Edit" }).click();
        await page.locator("#subjectname").fill("Adan");
        await page.getByRole("button", { name: "Update" }).click();
      },
    },
    columnDataStateChange: {
      options: { columns: [{ field: "id", headerText: "Id", isPrimaryKey: true, width: 80 }, { field: "name", headerText: "Name", width: 120 }, { field: "ward", headerText: "Ward", width: 120, foreignKeyField: "code", foreignKeyValue: "label", dataSource: { result: [{ code: "North", label: "North wing" }, { code: "South", label: "South wing" }], count: 2 } }] },
      inject: ["grids.ForeignKey"],
      act: (page) => page.getByRole("columnheader", { name: "Name" }).click(),
    },
    lazyLoadGroupExpand: {
      options: { groupSettings: { columns: ["ward"], enableLazyLoading: true } },
      inject: ["grids.LazyLoadGroup"],
      act: async (page) => {
        await page.locator(".e-recordpluscollapse").first().click();
        await page.locator(".e-recordplusexpand").first().click();
      },
    },
    rowDragStart: {
      options: { allowRowDragAndDrop: true, selectionSettings: { type: "Multiple" } },
      inject: ["grids.RowDD"],
      act: async (page, probe) => {
        const from = await probe.box(page.locator(".e-rowdragdrop").first());
        const to = await probe.box(page.getByRole("gridcell", { name: "Ben" }));
        await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
        await page.mouse.down();
        await page.mouse.move(to.x + 10, to.y + to.height - 2, { steps: 10 });
        await page.mouse.up();
      },
    },
    beforeOpenAdaptiveDialog: {
      options: { enableAdaptiveUI: true, rowRenderingMode: "Vertical", filterSettings: { type: "Excel" }, toolbar: ["Search"] },
      act: (page) => page.getByRole("button", { name: "Sort" }).click(),
    },
    beforePrint: { inject: ["grids.Print"], act: (_page, probe) => probe.call("print") },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    actionFailure: "EJ2 raises it when a DataManager request fails or the page's code misconfigures the grid, and the shared DataManager has no door on a component",
  },
  unheard: {
    load: "Grid.render raises it as the grid is built (grid.js:943-962), and a page listens once the grid is built",
  },
});
