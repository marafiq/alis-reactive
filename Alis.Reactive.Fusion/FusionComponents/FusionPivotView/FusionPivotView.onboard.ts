import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const census = [
  { ward: "North", shift: "Day", residents: 12, beds: 14 },
  { ward: "North", shift: "Night", residents: 10, beds: 14 },
  { ward: "South", shift: "Day", residents: 8, beds: 10 },
  { ward: "South", shift: "Night", residents: 9, beds: 10 },
];

const value: Gesture = (page) => page.locator(".e-valuescontent").first().click();

const selection = { gridSettings: { allowSelection: true, selectionSettings: { mode: "Cell", type: "Multiple" } } };

const fieldList: OwnPage = {
  options: { showFieldList: true },
  inject: ["pivotview.FieldList"],
  act: async (page) => {
    await page.locator(".e-toggle-field-list").click();
    await page.getByRole("dialog").getByRole("treeitem", { name: "Beds" }).locator(".e-frame").click();
    await page.getByRole("dialog").getByRole("button", { name: "Close" }).click();
  },
};

const grouping: OwnPage = {
  options: { showGroupingBar: true },
  inject: ["pivotview.GroupingBar"],
  act: async (page, probe) => {
    const from = await probe.box(page.locator("#subject_shift"));
    const to = await probe.box(page.locator(".e-pivot-grouping-bar .e-group-columns"));
    await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
    await page.mouse.down();
    await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2 + 5, { steps: 4 });
    await page.mouse.move(to.x + 20, to.y + to.height / 2, { steps: 8 });
    await page.mouse.up();
  },
};

const filter: OwnPage = {
  options: { showGroupingBar: true },
  inject: ["pivotview.GroupingBar"],
  act: async (page) => {
    await page.locator("#subject_ward").locator(".e-btn-filter").click();
    await page.getByRole("dialog").getByRole("treeitem", { name: "North" }).locator(".e-frame").click();
    await page.getByRole("button", { name: "OK" }).click();
  },
};

const toolbar: OwnPage = {
  options: {
    showToolbar: true,
    toolbar: ["New", "Save", "SaveAs", "Rename", "Remove", "Load", "Grid", "Chart", "Export", "ConditionalFormatting", "NumberFormatting", "FieldList"],
    allowExcelExport: true,
    allowPdfExport: true,
    allowConditionalFormatting: true,
    allowNumberFormatting: true,
    allowCalculatedField: true,
    showFieldList: true,
    displayOption: { view: "Both" },
  },
  inject: ["pivotview.Toolbar", "pivotview.ExcelExport", "pivotview.PDFExport", "pivotview.ConditionalFormatting", "pivotview.NumberFormatting", "pivotview.FieldList", "pivotview.CalculatedField", "pivotview.PivotChart"],
  act: (page) => page.locator("#subjectgrid").click(),
};

const server: OwnPage = {
  options: { dataSourceSettings: { url: "http://probe.test/", mode: "Server", rows: [{ name: "ward" }], values: [{ name: "residents" }] } },
  act: (_page, probe) => probe.seen("afterServiceInvoke"),
};

const report = (act: Gesture): OwnPage => ({ options: toolbar.options ?? {}, inject: toolbar.inject ?? [], act });

const name = async (page: Parameters<Gesture>[0], text: string): Promise<void> => {
  await page.locator(".e-pivotview-report-input").fill(text);
  await page.getByRole("button", { name: "OK" }).click();
};

const createReport: Gesture = async (page) => {
  await page.locator("#subjectnew").click();
  await name(page, "Morning census");
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-pivotview", name: "PivotView", global: "ej.pivotview.PivotView" },
  summary: "A pivot view: EJ2's PivotView, which summarizes rows of data in a table, a chart or both.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: {
    dataSourceSettings: {
      dataSource: census,
      rows: [{ name: "ward", caption: "Ward" }, { name: "shift", caption: "Shift" }],
      values: [{ name: "residents", caption: "Residents" }, { name: "beds", caption: "Beds" }],
    },
    height: "350px",
    width: "700px",
  },
  gestures: {
    actionBegin: (page) => page.locator(".e-expand").first().click(),
    actionComplete: (page) => page.locator(".e-collapse").first().click(),
    drill: (page) => page.locator(".e-expand").first().click(),
    tooltipTemplate: (page) => page.locator(".e-valuescontent").first().hover(),
    destroyed: (_page, probe) => probe.call("destroy"),
    cellSelecting: { options: selection, act: value },
    cellSelected: {
      options: selection,
      act: async (page, probe) => {
        await value(page, probe);
        await probe.seen("cellSelected");
      },
    },
    hyperlinkCellClick: { options: { hyperlinkSettings: { showHyperlink: true } }, act: (page) => page.locator(".e-hyperlinkcell").first().click() },
    beginDrillThrough: {
      options: { allowDrillThrough: true },
      inject: ["pivotview.DrillThrough"],
      act: (page) => page.locator(".e-valuescontent").first().dblclick(),
    },
    drillThrough: {
      options: { allowDrillThrough: true },
      inject: ["pivotview.DrillThrough"],
      act: (page) => page.locator(".e-valuescontent").first().dblclick(),
    },
    editCompleted: {
      options: { editSettings: { allowEditing: true, allowInlineEditing: true }, dataSourceSettings: { dataSource: census, expandAll: true, rows: [{ name: "ward", caption: "Ward" }, { name: "shift", caption: "Shift" }], values: [{ name: "residents", caption: "Residents" }, { name: "beds", caption: "Beds" }] } },
      inject: ["pivotview.DrillThrough"],
      act: async (page) => {
        await page.locator(".e-valuescontent").nth(2).dblclick();
        await page.keyboard.type("11");
        await page.locator(".e-valuescontent").nth(5).click();
      },
    },
    fieldDragStart: grouping,
    fieldDrop: grouping,
    onFieldDropped: grouping,
    fieldListRefreshed: fieldList,
    fieldRemove: {
      options: { showGroupingBar: true },
      inject: ["pivotview.GroupingBar"],
      act: (page) => page.locator("#subject_shift").locator(".e-remove").click(),
    },
    memberEditorOpen: filter,
    memberFiltering: filter,
    aggregateMenuOpen: {
      options: { showGroupingBar: true },
      inject: ["pivotview.GroupingBar"],
      act: (page) => page.locator("#subject_residents").locator(".e-dropdown-icon").click(),
    },
    toolbarRender: { ...toolbar, act: (_page, probe) => probe.call("setProperties", { toolbar: ["Grid", "Chart", "Export", "FieldList"] }) },
    toolbarClick: toolbar,
    fetchReport: toolbar,
    chartSeriesCreated: toolbar,
    beforeExport: report(async (page) => {
      await page.locator("#subjectexport_menu").click();
      await page.getByRole("menuitem", { name: "Excel" }).click();
    }),
    exportComplete: report(async (page) => {
      await page.locator("#subjectexport_menu").click();
      await page.getByRole("menuitem", { name: "Excel" }).click();
    }),
    onPdfCellRender: report(async (page) => {
      await page.locator("#subjectexport_menu").click();
      await page.getByRole("menuitem", { name: "PDF" }).click();
    }),
    conditionalFormatting: report(async (page) => {
      await page.locator("#subjectformatting").click();
      await page.getByRole("button", { name: "Add condition" }).click();
    }),
    numberFormatting: report(async (page) => {
      await page.locator("#subjectnumberFormatting").click();
      await page.getByRole("button", { name: "Apply" }).click();
    }),
    calculatedFieldCreate: report(async (page) => {
      await page.locator("#subjectfieldlist").click();
      await page.getByRole("button", { name: "Calculated Field" }).click();
      await page.locator(".e-pivot-calc-input").fill("Free beds");
      await page.locator(".e-pivot-formula").fill("\"Sum(beds)\"-\"Sum(residents)\"");
      await page.getByRole("button", { name: "OK" }).click();
    }),
    newReport: report(createReport),
    saveReport: report(createReport),
    renameReport: report(async (page, probe) => {
      await createReport(page, probe);
      await page.locator("#subjectrename").click();
      await name(page, "Evening census");
    }),
    removeReport: report(async (page, probe) => {
      await createReport(page, probe);
      await page.locator("#subjectremove").click();
      await page.getByRole("button", { name: "Yes" }).click();
    }),
    beforeServiceInvoke: server,
    afterServiceInvoke: server,
  },
  unraisable: {
    actionFailure: "EJ2 raises it in actionFailureMethod only from the catch of an action whose engine throws, as PivotUtil.renderOlapEngine catches an OLAP cube's failed XMLA answer; the probe page answers with its own HTML alone, and on that answer OlapEngine.onSuccess throws outside every catch, as the run shows",
    loadReport: "EJ2 raises it in Toolbar.reportLoad and Toolbar.okButtonClick only for a report name the page's fetchReport listener writes into the list, and the probe's listener writes none",
    spinnerTemplate: "initialLoad hands it to ej2-popups' createSpinner, whose replaceContent writes it as markup and never calls it",
    toolbarTemplate: "Toolbar.createToolbar reads it only as a string, the selector of the element the toolbar is appended to, and never calls it",
  },
  unheard: {
    cellClick: "PivotView.cellClicked raises it only while its cellClick property holds a handler (pivotview.js:4536), and a page listens by addEventListener once the pivot is built",
    load: "PivotView.initialLoad raises it as the pivot is built (pivotview.js:1639), and a page listens once the pivot is built",
  },
});
