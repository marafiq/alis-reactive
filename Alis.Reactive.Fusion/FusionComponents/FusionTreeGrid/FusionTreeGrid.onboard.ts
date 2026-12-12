import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";
import type { Locator } from "playwright-core";

const wards = [
  { id: 1, name: "North", age: 0, subtasks: [{ id: 2, name: "Ada", age: 70 }, { id: 3, name: "Ben", age: 81 }] },
  { id: 4, name: "South", age: 0, subtasks: [{ id: 5, name: "Cy", age: 64 }] },
];

const flat = [
  { id: 1, name: "North", age: 0, parent: null, isParent: true },
  { id: 2, name: "Ada", age: 70, parent: 1, isParent: false },
  { id: 3, name: "Ben", age: 81, parent: 1, isParent: false },
];

const cell = (page: Parameters<Gesture>[0], name: string) => page.getByRole("gridcell", { name, exact: true });

const header = (page: Parameters<Gesture>[0], name: string) => page.getByRole("columnheader", { name });

const focused = (target: Locator) => target.and(target.page().locator(":focus")).waitFor();

const edited = async (page: Parameters<Gesture>[0]) => {
  await cell(page, "Ada").dblclick();
  await page.locator("#subject_gridcontrolname").fill("Adan");
  await page.locator("#subject_gridcontrolname:focus").waitFor();
  await page.keyboard.press("Enter");
};

const exported: OwnPage = {
  options: { allowExcelExport: true, allowPdfExport: true, aggregates: [{ showChildSummary: false, columns: [{ field: "age", type: "Sum", footerTemplate: "Sum ${Sum}" }] }] },
  inject: ["treegrid.ExcelExport", "treegrid.PdfExport", "treegrid.Aggregate"],
  act: async (page, probe) => {
    await Promise.all([page.waitForEvent("download"), probe.call("excelExport")]);
    await Promise.all([page.waitForEvent("download"), probe.call("pdfExport")]);
  },
};

const batch: OwnPage = {
  options: { editSettings: { allowEditing: true, allowAdding: true, allowDeleting: true, mode: "Batch", showConfirmDialog: false }, toolbar: ["Add", "Delete", "Update", "Cancel"] },
  act: async (page) => {
    await edited(page);
    await page.getByRole("button", { name: "Cancel" }).click();
    await edited(page);
    await page.getByRole("button", { name: "Add" }).click();
    await cell(page, "Ben").click();
    await page.getByRole("button", { name: "Delete" }).click();
    await page.getByRole("button", { name: "Update" }).click();
  },
};

const cells: OwnPage = {
  options: { selectionSettings: { mode: "Cell", type: "Single" } },
  act: async (page) => {
    await cell(page, "Ada").click();
    await cell(page, "Ben").click();
  },
};

const pasted: OwnPage = {
  options: { editSettings: { allowEditing: true, mode: "Batch", showConfirmDialog: false }, selectionSettings: { mode: "Cell", type: "Multiple", cellSelectionMode: "Box" } },
  act: async (page) => {
    await cell(page, "70").click();
    await focused(cell(page, "70"));
    await page.keyboard.press("ControlOrMeta+c");
    await cell(page, "81").click();
    await focused(cell(page, "81"));
    await page.keyboard.press("ControlOrMeta+v");
  },
};

const dragged: OwnPage = {
  options: { allowRowDragAndDrop: true, selectionSettings: { type: "Multiple" } },
  inject: ["treegrid.RowDD"],
  act: async (page, probe) => {
    const from = await probe.box(page.locator(".e-rowdragdrop").nth(1));
    const to = await probe.box(cell(page, "Cy"));
    await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
    await page.mouse.down();
    await page.mouse.move(to.x + 10, to.y + to.height / 2, { steps: 10 });
    await page.mouse.up();
  },
};

const paged = { dataSource: { result: flat, count: 3 }, childMapping: null, idMapping: "id", parentIdMapping: "parent", hasChildMapping: "isParent", allowPaging: true, pageSettings: { pageSize: 2 }, toolbar: ["Edit", "Update"] };

const bound: OwnPage = {
  options: paged,
  act: (page) => page.locator(".e-numericitem").nth(1).click(),
};

const changed: OwnPage = {
  options: paged,
  act: async (page) => {
    await cell(page, "Ada").click();
    await page.getByRole("button", { name: "Edit" }).click();
    await page.locator("#subject_gridcontrolname").fill("Adan");
    await page.getByRole("button", { name: "Update" }).click();
  },
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-treegrid", name: "TreeGrid", global: "ej.treegrid.TreeGrid" },
  summary: "A tree grid: EJ2's TreeGrid, rows of data in a hierarchy a person expands, sorts, selects and edits.",
  generic: null,
  inject: ["treegrid.Sort", "treegrid.Filter", "treegrid.Edit", "treegrid.Toolbar", "treegrid.Reorder", "treegrid.Resize", "treegrid.Page"],
  html: "<div id=\"subject\"></div>",
  options: {
    dataSource: wards,
    childMapping: "subtasks",
    treeColumnIndex: 1,
    columns: [
      { field: "id", headerText: "Id", isPrimaryKey: true, width: 80 },
      { field: "name", headerText: "Name", width: 140 },
      { field: "age", headerText: "Age", width: 80 },
    ],
    allowSorting: true,
    allowReordering: true,
    allowResizing: true,
    editSettings: { allowEditing: true, allowAdding: true, allowDeleting: true, mode: "Row" },
    toolbar: ["Add", "Edit", "Delete", "Update", "Cancel"],
  },
  gestures: {
    rowSelected: (page) => cell(page, "Ada").click(),
    rowDeselected: (page) => cell(page, "Ben").click(),
    collapsed: (page) => page.locator(".e-treegridexpand").first().click(),
    expanded: (page) => page.locator(".e-treegridcollapse").first().click(),
    actionComplete: (page) => header(page, "Name").click(),
    recordDoubleClick: async (page) => {
      await cell(page, "Ada").dblclick();
      await page.locator("#subject_gridcontrolname:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    toolbarClick: async (page) => {
      await page.getByRole("button", { name: "Add" }).click();
      await page.locator("#subject_gridcontrolid:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    beforeCopy: async (page) => {
      await cell(page, "Ada").click();
      await focused(cell(page, "Ada"));
      await page.keyboard.press("ControlOrMeta+c");
    },
    columnDragStart: async (page, probe) => {
      const from = await probe.box(header(page, "Age"));
      const to = await probe.box(header(page, "Id"));
      await page.mouse.move(from.x + 20, from.y + from.height / 2);
      await page.mouse.down();
      await page.mouse.move(to.x + 10, to.y + to.height / 2, { steps: 8 });
      await page.mouse.up();
    },
    resizeStart: async (page, probe) => {
      const name = await probe.box(header(page, "Name"));
      await page.mouse.move(name.x + name.width - 2, name.y + name.height / 2);
      await page.mouse.down();
      await page.mouse.move(name.x + name.width + 10, name.y + name.height / 2, { steps: 5 });
      await page.mouse.move(name.x + name.width + 60, name.y + name.height / 2, { steps: 10 });
      await page.mouse.up();
    },
    beforeBatchSave: batch,
    batchCancel: batch,
    batchAdd: batch,
    batchDelete: batch,
    cellSaved: batch,
    beforePaste: pasted,
    cellSelected: cells,
    cellDeselected: cells,
    checkboxChange: {
      options: { autoCheckHierarchy: true, columns: [{ field: "id", headerText: "Id", isPrimaryKey: true, width: 80 }, { field: "name", headerText: "Name", width: 140, showCheckbox: true }] },
      act: (page) => page.locator(".e-row .e-checkbox-wrapper").first().click(),
    },
    columnMenuOpen: {
      options: { showColumnMenu: true, allowSorting: false },
      inject: ["treegrid.ColumnMenu"],
      act: async (page) => {
        await header(page, "Name").click();
        await focused(header(page, "Name"));
        await page.keyboard.press("Alt+ArrowDown");
        await page.getByRole("menuitem", { name: "Autofit all columns" }).click();
      },
    },
    contextMenuOpen: {
      options: { contextMenuItems: ["Edit", "Delete"] },
      inject: ["treegrid.ContextMenu"],
      act: async (page) => {
        await cell(page, "Ada").click({ button: "right" });
        await page.getByRole("menuitem", { name: "Edit Record" }).click();
        await page.locator("#subject_gridcontrolname:focus").waitFor();
        await page.keyboard.press("Escape");
      },
    },
    beforeExcelExport: exported,
    excelQueryCellInfo: exported,
    beforePdfExport: exported,
    pdfQueryCellInfo: exported,
    detailDataBound: {
      options: { detailTemplate: "<div>${name}</div>" },
      inject: ["treegrid.DetailRow"],
      act: (page) => header(page, "Name").click(),
    },
    rowDragStart: dragged,
    rowDrop: dragged,
    dataStateChange: bound,
    dataSourceChanged: changed,
    beforePrint: (_page, probe) => probe.call("print"),
  },
  unraisable: {
    actionFailure: "EJ2 raises it when a DataManager request fails or the page's code misconfigures the tree grid, and the shared DataManager has no door on a component",
  },
  unheard: {
    load: "TreeGrid.render raises it as the tree grid is built (treegrid.js:837-842), and a page listens once the tree grid is built",
  },
});
