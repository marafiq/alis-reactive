import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const census = [
  { ward: "North", shift: "Day", residents: 12, beds: 14 },
  { ward: "North", shift: "Night", residents: 10, beds: 14 },
  { ward: "South", shift: "Day", residents: 8, beds: 10 },
];

const handle: Gesture = async (page, probe) => {
  const from = await probe.box(page.locator("#subject_shift .e-drag"));
  const to = await probe.box(page.locator(".e-field-list-rows"));
  await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
  await page.mouse.down();
  await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2 + 5, { steps: 4 });
  await page.mouse.move(to.x + 20, to.y + to.height / 2, { steps: 8 });
  await page.mouse.up();
};

const server: OwnPage = {
  options: { dataSourceSettings: { url: "http://probe.test/", mode: "Server", rows: [{ name: "ward" }], values: [{ name: "residents" }] } },
  act: (_page, probe) => probe.seen("afterServiceInvoke"),
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-pivotview", name: "PivotFieldList", global: "ej.pivotview.PivotFieldList" },
  summary: "A field list: EJ2's PivotFieldList, the fields of a report a person places in rows, columns, values and filters.",
  generic: null,
  inject: ["pivotview.CalculatedField"],
  html: "<div id=\"subject\"></div>",
  options: {
    renderMode: "Fixed",
    allowCalculatedField: true,
    dataSourceSettings: {
      dataSource: census,
      rows: [{ name: "ward", caption: "Ward" }],
      columns: [{ name: "shift", caption: "Shift" }],
      values: [{ name: "residents", caption: "Residents" }],
    },
  },
  gestures: {
    enginePopulating: (page) => page.getByRole("treeitem", { name: "Beds" }).locator(".e-frame").click(),
    fieldDragStart: handle,
    memberEditorOpen: async (page) => {
      await page.locator("#subject_ward .e-btn-filter").click();
      await page.getByRole("dialog").getByRole("treeitem", { name: "North" }).locator(".e-frame").click();
      await page.getByRole("button", { name: "OK" }).click();
    },
    aggregateMenuOpen: {
      act: async (page) => {
        await page.locator("#subject_residents .e-dropdown-icon").click();
      },
    },
    calculatedFieldCreate: {
      act: async (page) => {
        await page.locator("#subject_CalculatedField").click();
        await page.locator(".e-pivot-calc-input").fill("Free beds");
        await page.locator(".e-pivot-formula").fill("\"Sum(beds)\"-\"Sum(residents)\"");
        await page.getByRole("button", { name: "OK" }).click();
      },
    },
    fieldRemove: (page) => page.getByRole("treeitem", { name: "Shift" }).locator(".e-frame").click(),
    afterServiceInvoke: server,
  },
  unraisable: {
    beforeServiceInvoke: "In server mode the field list raises it before each request (field-list.js:421); the first request goes out as the field list is built, before a listener, and the probe page's server answers with HTML, on which the field list renders no field a later gesture could send a request from, as the run shows",
    destroyed: "PivotFieldList.destroy (field-list.js:1446) never calls Component.destroy, the one place EJ2 raises it (ej2-base component.js:118)",
    spinnerTemplate: "PivotFieldList hands it to ej2-popups' createSpinner (field-list.js:995), whose replaceContent writes it as markup and never calls it",
    actionFailure: "EJ2 raises it in actionFailureMethod only from the catch of a pivot button action that throws (pivot-button.js:585, :1022, :1092, :1323), and no gesture on a field list over a well-formed report throws, as the run shows",
  },
  unheard: {
    load: "PivotFieldList.render raises it as the field list is built (field-list.js:588), and a page listens once the field list is built",
    aggregateCellInfo: "PivotFieldList hands getValueCellInfo to the engine only while its aggregateCellInfo property holds a handler (field-list.js:849), and a page listens by addEventListener once the field list is built",
  },
});
