import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";
import type { Locator } from "playwright-core";

const stay = [
  {
    TaskID: 1, TaskName: "Admission", StartDate: "2026-03-02", Duration: 4,
    subtasks: [
      { TaskID: 2, TaskName: "Assessment", StartDate: "2026-03-02", Duration: 2 },
      { TaskID: 3, TaskName: "Care plan", StartDate: "2026-03-04", Duration: 2 },
    ],
  },
  { TaskID: 4, TaskName: "Review", StartDate: "2026-03-09", Duration: 1 },
];

const cell = (page: Parameters<Gesture>[0], name: string) => page.getByRole("gridcell", { name, exact: true });

const header = (page: Parameters<Gesture>[0], name: string) => page.locator(".e-gantt-tree-grid-pane").getByRole("columnheader", { name });

const focused = (target: Locator) => target.and(target.page().locator(":focus")).waitFor();

const drag = async (page: Parameters<Gesture>[0], from: { x: number; y: number }, to: { x: number; y: number }) => {
  await page.mouse.move(from.x, from.y);
  await page.waitForTimeout(100);
  await page.mouse.down();
  await page.mouse.move(from.x + 10, from.y, { steps: 5 });
  await page.mouse.move(to.x, to.y, { steps: 10 });
  await page.mouse.up();
};

const exported: OwnPage = {
  options: { allowExcelExport: true, allowPdfExport: true },
  inject: ["gantt.ExcelExport", "gantt.PdfExport"],
  act: async (page, probe) => {
    await Promise.all([page.waitForEvent("download"), probe.call("excelExport")]);
    await Promise.all([page.waitForEvent("download"), probe.call("pdfExport")]);
  },
};

const cells: OwnPage = {
  options: { selectionSettings: { mode: "Cell", type: "Single" } },
  act: async (page) => {
    await cell(page, "Assessment").click();
    await cell(page, "Review").click();
  },
};

const rows: OwnPage = {
  options: { allowRowDragAndDrop: true, selectionSettings: { type: "Multiple" } },
  inject: ["gantt.RowDD"],
  act: async (page, probe) => {
    const from = await probe.box(page.locator(".e-rowdragdrop").nth(2));
    const to = await probe.box(cell(page, "Review"));
    await drag(page, { x: from.x + from.width / 2, y: from.y + from.height / 2 }, { x: to.x + 10, y: to.y + to.height / 2 });
  },
};

const edited: OwnPage = {
  act: async (page) => {
    await cell(page, "Review").dblclick();
    await page.locator("#treeGridsubject_gridcontrolTaskName").fill("Weekly review");
    await page.locator("#treeGridsubject_gridcontrolTaskName:focus").waitFor();
    await page.keyboard.press("Enter");
  },
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-gantt", name: "Gantt", global: "ej.gantt.Gantt" },
  summary: "A Gantt chart: EJ2's Gantt, tasks on a timeline a person schedules, moves, stretches and edits.",
  generic: null,
  inject: ["gantt.Edit", "gantt.Selection", "gantt.Toolbar", "gantt.Sort", "gantt.Reorder", "gantt.Resize"],
  html: "<div id=\"subject\"></div>",
  options: {
    dataSource: stay,
    taskFields: { id: "TaskID", name: "TaskName", startDate: "StartDate", duration: "Duration", child: "subtasks" },
    columns: [
      { field: "TaskID", headerText: "Id", width: 70 },
      { field: "TaskName", headerText: "Task", width: 160 },
      { field: "Duration", headerText: "Days", width: 80 },
    ],
    projectStartDate: "2026-03-01",
    projectEndDate: "2026-03-21",
    height: "420px",
    allowSorting: true,
    allowReordering: true,
    allowResizing: true,
    editSettings: { allowEditing: true, allowAdding: true, allowDeleting: true, allowTaskbarEditing: true, mode: "Auto" },
    toolbar: ["Add", "Edit", "Delete", "Update", "Cancel", "ExpandAll", "CollapseAll"],
  },
  gestures: {
    milestoneTemplate: {
      options: { dataSource: [...stay, { TaskID: 5, TaskName: "Discharge", StartDate: "2026-03-10", Duration: 0 }] },
      act: (page) => cell(page, "Discharge").click(),
    },
    rowSelected: (page) => cell(page, "Assessment").click(),
    rowDeselected: (page) => cell(page, "Review").click(),
    beforeTooltipRender: (page) => page.locator(".e-gantt-child-taskbar").first().hover(),
    collapsed: (page) => page.locator(".e-treegridexpand").first().click(),
    expanded: (page) => page.locator(".e-treegridcollapse").first().click(),
    actionComplete: (page) => header(page, "Task").click(),
    toolbarClick: (page) => page.getByRole("button", { name: "Collapse all" }).click(),
    columnDragStart: async (page, probe) => {
      const from = await probe.box(header(page, "Id"));
      const to = await probe.box(header(page, "Task"));
      await drag(page, { x: from.x + 20, y: from.y + from.height / 2 }, { x: to.x + to.width - 10, y: to.y + to.height / 2 });
    },
    resizeStart: async (page, probe) => {
      const task = await probe.box(header(page, "Task"));
      await drag(page, { x: task.x + task.width - 2, y: task.y + task.height / 2 }, { x: task.x + task.width + 60, y: task.y + task.height / 2 });
    },
    splitterResizeStart: async (page, probe) => {
      const bar = await probe.box(page.locator(".e-split-bar").first());
      await drag(page, { x: bar.x + bar.width / 2, y: bar.y + bar.height / 2 }, { x: bar.x + 80, y: bar.y + bar.height / 2 });
    },
    taskbarEditing: async (page, probe) => {
      await page.getByRole("button", { name: "Expand all" }).click();
      const bar = await probe.box(page.locator(".e-gantt-child-taskbar").last());
      await drag(page, { x: bar.x + bar.width / 2, y: bar.y + bar.height / 2 }, { x: bar.x + bar.width / 2 + 70, y: bar.y + bar.height / 2 });
    },
    recordDoubleClick: async (page) => {
      await cell(page, "Assessment").dblclick();
      await cell(page, "Review").click();
    },
    cellSave: edited,
    endEdit: edited,
    cellSelected: cells,
    cellDeselected: cells,
    columnMenuOpen: {
      options: { showColumnMenu: true, allowSorting: false },
      inject: ["gantt.ColumnMenu"],
      act: async (page) => {
        await header(page, "Task").click();
        await focused(header(page, "Task"));
        await page.keyboard.press("Alt+ArrowDown");
        await page.getByRole("menuitem", { name: "Autofit all columns" }).click();
      },
    },
    contextMenuOpen: {
      options: { enableContextMenu: true },
      inject: ["gantt.ContextMenu"],
      act: async (page) => {
        await cell(page, "Review").click({ button: "right" });
        await page.getByRole("menuitem", { name: "Task Information" }).click();
      },
    },
    beforeExcelExport: exported,
    beforePdfExport: exported,
    pdfQueryCellInfo: exported,
    pdfQueryTaskbarInfo: exported,
    pdfQueryTimelineCellInfo: exported,
    pdfColumnHeaderQueryCellInfo: exported,
    onTaskbarClick: (page) => page.locator(".e-gantt-child-taskbar").first().click(),
    onMouseMove: (page) => cell(page, "Review").hover(),
    rowDragStart: rows,
    rowDrop: rows,
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    actionFailure: "EJ2 raises it when a DataManager request fails or the page's code misconfigures the Gantt chart, and the shared DataManager has no door on a component",
  },
  unheard: {
    load: "Gantt.render raises it as the Gantt chart is built (gantt.js:676), and a page listens once the Gantt chart is built",
    queryCellInfo: "Gantt hands its tree grid a queryCellInfo handler only if its queryCellInfo property holds one as the tree grid is built (tree-grid.js:246, bindEvents from renderTreeGrid at gantt.js:1386 and :1524), and a page listens once the Gantt chart is built",
  },
});
