import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";
import type { Locator } from "playwright-core";

const round = (page: Parameters<Gesture>[0]) => page.locator(".e-appointment", { hasText: "Morning round" });

const emptyCell = (page: Parameters<Gesture>[0]) => page.locator(".e-work-cells").nth(18 * 7 + 1);

const focused = (target: Locator) => target.and(target.page().locator(":focus")).waitFor();

const editor: Gesture = async (page) => {
  await emptyCell(page).dblclick();
  await page.getByRole("button", { name: "Cancel" }).click();
};

const quickPopup: Gesture = async (page) => {
  await emptyCell(page).click();
  await page.locator(".e-quick-popup-wrapper .e-subject:focus").waitFor();
  await page.keyboard.press("Escape");
};

const drag: Gesture = async (page, probe) => {
  const from = await probe.box(round(page));
  const to = await probe.box(page.locator(".e-work-cells").nth(22 * 7 + 4));
  await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
  await page.mouse.down();
  await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2 + 10, { steps: 4 });
  await page.mouse.move(to.x + to.width / 2, to.y + to.height / 2, { steps: 8 });
  await page.mouse.up();
};

const resize: Gesture = async (page, probe) => {
  const handle = await probe.box(round(page).locator(".e-bottom-handler"));
  await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
  await page.mouse.down();
  await page.mouse.move(handle.x + handle.width / 2, handle.y + 20, { steps: 4 });
  await page.mouse.move(handle.x + handle.width / 2, handle.y + 60, { steps: 4 });
  await page.mouse.up();
};

const grouped: OwnPage = {
  options: {
    resources: [{ field: "WardId", title: "Ward", name: "Wards", dataSource: [{ Id: 1, Text: "North" }, { Id: 2, Text: "South" }], textField: "Text", idField: "Id" }],
    group: { resources: ["Wards"] },
  },
  act: (page) => page.locator(".e-work-cells").nth(18 * 14 + 1).click(),
};

const year: OwnPage = { options: { currentView: "Year" }, act: (page) => page.getByRole("button", { name: "Next", exact: true }).click() };

const scrolled: OwnPage = {
  options: {
    currentView: "TimelineWeek",
    views: [{ option: "TimelineWeek", allowVirtualScrolling: true }],
    height: "300px",
    resources: [{ field: "WardId", title: "Ward", name: "Wards", dataSource: Array.from({ length: 60 }, (_, index) => ({ Id: index + 1, Text: "Bed " + String(index + 1) })), textField: "Text", idField: "Id" }],
    group: { resources: ["Wards"] },
  },
  act: async (page, probe) => {
    await page.locator(".e-content-wrap").hover();
    await page.mouse.wheel(0, 800);
    await probe.seen("virtualScrollStop");
  },
};

const month: OwnPage ={ options: { currentView: "Month" }, act: (page) => page.getByRole("button", { name: "Next", exact: true }).click() };

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-schedule", name: "Schedule", global: "ej.schedule.Schedule" },
  summary: "A schedule: EJ2's Schedule, a calendar of events in day, week, month and other views.",
  generic: null,
  inject: ["schedule.Day", "schedule.Week", "schedule.Month", "schedule.Year", "schedule.Agenda", "schedule.TimelineViews", "schedule.DragAndDrop", "schedule.Resize"],
  html: "<div id=\"subject\"></div>",
  options: {
    currentView: "Week",
    views: ["Day", "Week", "Month", "Year", "Agenda", "TimelineWeek"],
    selectedDate: new Date(2026, 2, 4),
    height: "600px",
    eventSettings: {
      dataSource: [
        { Id: 1, Subject: "Morning round", StartTime: new Date(2026, 2, 4, 9, 0), EndTime: new Date(2026, 2, 4, 10, 0), WardId: 1 },
        { Id: 2, Subject: "Ward meeting", StartTime: new Date(2026, 2, 5, 11, 0), EndTime: new Date(2026, 2, 5, 12, 0), WardId: 2 },
      ],
      enableTooltip: true,
    },
  },
  gestures: {
    hover: (page) => emptyCell(page).hover(),
    cellClick: quickPopup,
    select: quickPopup,
    popupOpen: quickPopup,
    popupClose: quickPopup,
    eventClick: async (page) => {
      await round(page).click();
      await page.locator(".e-quick-popup-wrapper .e-edit:focus").waitFor();
      await page.keyboard.press("Escape");
    },
    tooltipOpen: (page) => round(page).hover(),
    cellDoubleClick: editor,
    editorTemplate: editor,
    editorHeaderTemplate: editor,
    editorFooterTemplate: editor,
    eventDoubleClick: async (page) => {
      await round(page).dblclick();
      await page.getByRole("button", { name: "Cancel" }).click();
    },
    dragStart: drag,
    drag: drag,
    dragStop: drag,
    actionBegin: drag,
    actionComplete: drag,
    resizeStart: resize,
    resizing: resize,
    resizeStop: resize,
    navigating: (page) => page.getByRole("button", { name: "Next", exact: true }).click(),
    destroyed: (_page, probe) => probe.call("destroy"),
    resourceHeaderTemplate: grouped,
    headerIndentTemplate: grouped,
    monthHeaderTemplate: year,
    dayHeaderTemplate: year,
    cellHeaderTemplate: month,
    moreEventsClick: {
      options: {
        currentView: "Month",
        height: "500px",
        eventSettings: {
          dataSource: [
            { Id: 1, Subject: "Morning round", StartTime: new Date(2026, 2, 4, 9, 0), EndTime: new Date(2026, 2, 4, 10, 0) },
            { Id: 2, Subject: "Ward meeting", StartTime: new Date(2026, 2, 4, 11, 0), EndTime: new Date(2026, 2, 4, 12, 0) },
            { Id: 3, Subject: "Pharmacy visit", StartTime: new Date(2026, 2, 4, 13, 0), EndTime: new Date(2026, 2, 4, 14, 0) },
            { Id: 4, Subject: "Family call", StartTime: new Date(2026, 2, 4, 15, 0), EndTime: new Date(2026, 2, 4, 16, 0) },
            { Id: 5, Subject: "Evening round", StartTime: new Date(2026, 2, 4, 18, 0), EndTime: new Date(2026, 2, 4, 19, 0) },
          ],
        },
      },
      act: (page) => page.locator(".e-more-indicator").first().click(),
    },
    beforePaste: {
      options: { allowClipboard: true, showQuickInfo: false },
      act: async (page) => {
        await round(page).click();
        await focused(round(page));
        await page.keyboard.press("ControlOrMeta+c");
        await emptyCell(page).click();
        await focused(emptyCell(page));
        await page.keyboard.press("ControlOrMeta+v");
      },
    },
    excelExport: {
      inject: ["schedule.ExcelExport"],
      act: (page, probe) => Promise.all([page.waitForEvent("download"), probe.call("exportToExcel")]),
    },
    beforePrint: {
      inject: ["schedule.Print"],
      act: (_page, probe) => probe.call("print"),
    },
    virtualScrollStart: scrolled,
    virtualScrollStop: scrolled,
  },
  unraisable: {
    actionFailure: "EJ2 raises it in Crud.dataManagerFailure and in the catch of Crud.refreshData, addEvent, saveEvent and deleteEvent, only when a DataManager request rejects, and the shared DataManager has no door on a component",
  },
});
