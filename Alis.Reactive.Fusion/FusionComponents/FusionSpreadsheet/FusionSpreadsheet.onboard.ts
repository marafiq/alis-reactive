import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

type Page = Parameters<Gesture>[0];

const cell = (page: Page, row: number, column: number) => page.locator("#subject .e-sheet-content tr.e-row").nth(row).locator("td.e-cell").nth(column);

const tab = (page: Page, name: string) => page.locator("#subject .e-ribbon .e-tab-header").getByText(name, { exact: true }).click();

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-spreadsheet", name: "Spreadsheet", global: "ej.spreadsheet.Spreadsheet" },
  summary: "A spreadsheet: EJ2's Spreadsheet, sheets of cells a person edits, sorts, formats and links.",
  generic: null,
  html: "<div id=\"subject\" style=\"height:500px\"></div>",
  options: {
    height: "500px",
    sheets: [
      {
        name: "Ward",
        ranges: [{ dataSource: [{ Resident: "Ruth", Room: 12, Visits: 3 }, { Resident: "Ada", Room: 4, Visits: 7 }, { Resident: "Lena", Room: 9, Visits: 1 }] }],
        columns: [{ width: 120 }, { width: 80 }, { width: 80 }],
      },
    ],
  },
  gestures: {
    select: (page) => cell(page, 1, 0).click(),
    cellSave: async (page) => {
      await cell(page, 1, 0).dblclick();
      await page.locator("#subject_edit:focus").waitFor();
      await page.keyboard.type("Rose");
      await page.keyboard.press("Enter");
    },
    contextMenuItemSelect: async (page) => {
      await cell(page, 2, 1).click({ button: "right" });
      await page.getByRole("menuitem", { name: "Copy" }).click();
    },
    beforeSort: async (page) => {
      await cell(page, 1, 1).click();
      await page.locator("#subject_sorting").click();
      await page.getByRole("menuitem", { name: "Ascending", exact: true }).click();
    },
    beforeCellFormat: async (page) => {
      await cell(page, 1, 0).click();
      await page.locator("#subject_bold").click();
    },
    beforeHyperlinkCreate: async (page) => {
      await cell(page, 2, 3).click();
      await tab(page, "Insert");
      await page.locator("#subject_hyperlink").click();
      await page.locator(".e-link-dialog .e-webpage input.e-text").nth(1).pressSequentially("https://example.test");
      await page.getByRole("button", { name: "Insert", exact: true }).click();
    },
    beforeHyperlinkClick: (page) => cell(page, 2, 3).locator("a").click(),
    beforeConditionalFormat: (_page, probe) => probe.call("conditionalFormat", { type: "GreaterThan", cFColor: "RedFT", value: "5", range: "C2:C4" }),
    beforeCellRender: (_page, probe) => probe.call("refresh"),
    fileMenuItemSelect: async (page) => {
      await tab(page, "File");
      await page.getByRole("menuitem", { name: "New" }).click();
    },
    beforeOpen: {
      options: { openUrl: "http://probe.test/open" },
      act: async (page) => {
        const chooser = page.waitForEvent("filechooser");
        await tab(page, "File");
        await page.getByRole("menuitem", { name: "Open" }).click();
        await (await chooser).setFiles({ name: "ward.xlsx", mimeType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", buffer: Buffer.from("PK") });
      },
    },
  },
  unraisable: {
    beforeSave: "Workbook.save raises it with isFullPost true (workbook.js:821) and then submits a form through the page (save.js:270, :353), which navigates the probe page away and loses the record of the call, as a run of File, Save As, Microsoft Excel, Save shows",
    saveComplete: "EJ2 raises it only on a save that posts no form (save.js:270, :320), which needs a beforeSave handler that sets isFullPost false, and the probe's listener changes no argument",
    openComplete: "EJ2 raises it when the server at openUrl answers a workbook as JSON (workbook open.js:102, spreadsheet open.js:176), and the probe page refuses the request to the address the beforeOpen gesture's openUrl names, so the fetch fails and EJ2 raises openFailure instead (workbook open.js:127, :135), as the beforeOpen gesture shows",
  },
});
