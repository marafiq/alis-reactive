import assert from "node:assert/strict";
import { createRequire } from "node:module";

const require = createRequire(import.meta.url);
const { chromium } = require(process.env.PLAYWRIGHT_PACKAGE);
const version = require("@syncfusion/ej2-grids/package.json").version;
const bundle = require.resolve("@syncfusion/ej2/dist/ej2.min.js");
assert.equal(version, "33.1.47");
const browser = await chromium.launch();

async function openQueue(page, numeric) {
  await page.goto("http://probe.test/");
  await page.addScriptTag({ path: bundle });
  await page.evaluate(async numeric => {
    const key = index => numeric ? index : "R" + index;
    window.grid = new ej.grids.Grid({
      dataSource: [{ key: key(1), owner: "Porter" }, { key: key(2), owner: "Nurse" }],
      editSettings: { allowAdding: true, allowEditing: true, allowDeleting: true },
      columns: [{ field: "key", isPrimaryKey: true }, { field: "owner" }]
    });
    await new Promise((resolve, reject) => {
      const timer = setTimeout(() => reject(new Error("The initial bind did not complete")), 5000);
      grid.dataBound = () => { clearTimeout(timer); resolve(); };
      grid.appendTo("#requests");
    });
  }, numeric);
}

try {
  for (const numeric of [false, true]) {
    const page = await browser.newPage();
    const errors = [];
    page.on("pageerror", error => errors.push(error.message));
    await page.route("http://probe.test/", route => route.fulfill({ contentType: "text/html", body: "<!doctype html><div id='requests'></div>" }));
    await openQueue(page, numeric);
    const observed = await page.evaluate(async numeric => {
      const key = index => numeric ? index : "R" + index;
      const row = (i, owner) => ({ key: key(i), owner });
      const owners = () => grid.getCurrentViewRecords().map(record => record.owner);
      const output = {};
      const change = async (label, call) => {
        const returned = call();
        let timeout;
        const expired = new Promise((_, reject) => {
          timeout = setTimeout(() => reject(new Error(label + " did not settle")), 5000);
        });
        const payload = await Promise.race([returned, expired]).finally(() => clearTimeout(timeout));
        output[label] = [returned instanceof Promise, typeof payload, owners()];
      };
      await change("add", () => grid.addRecordAsync(row(3, "Escort")));
      await change("addAtIndex", () => grid.addRecordAsync(row(4, "Kitchen"), 2));
      await change("deleteRecord", () => grid.deleteRecordAsync("key", row(4, "Kitchen")));
      grid.selectRow(0);
      await change("deleteSelected", () => grid.deleteRecordAsync());
      await change("update", () => grid.updateRowAsync(1, row(2, "Pharmacy")));
      await change("cell", () => grid.setCellValueAsync(key(1), "owner", "Linen", 0));
      await change("row", () => grid.setRowDataAsync(key(2), row(2, "Rota")));
      const rendered = () => Array.from(grid.getContentTable().querySelectorAll("td.e-rowcell"), cell => cell.textContent);
      output.afterRow = rendered();
      await change("delayedRow", () => grid.setRowDataAsync(key(2), row(2, "Runner"), 5));
      output.keyedCells = rendered();
      return output;
    }, numeric);
    const settled = owner => [true, "undefined", owner];
    assert.deepEqual(observed.add, settled(["Escort", "Porter", "Nurse"]));
    assert.deepEqual(observed.addAtIndex, settled(["Escort", "Porter", "Kitchen", "Nurse"]));
    assert.deepEqual(observed.deleteRecord, settled(["Escort", "Porter", "Nurse"]));
    assert.deepEqual(observed.deleteSelected, settled(["Porter", "Nurse"]));
    assert.deepEqual(observed.update, settled(["Porter", "Pharmacy"]));
    assert.deepEqual(observed.cell, settled(["Linen", "Pharmacy"]));
    assert.deepEqual(observed.row, settled(["Linen", "Pharmacy"]));
    assert.deepEqual(observed.delayedRow, settled(["Linen", "Pharmacy"]));
    assert.deepEqual(observed.afterRow, [numeric ? "1" : "R1", "Linen", numeric ? "2" : "R2", "Rota"]);
    assert.deepEqual(observed.keyedCells, [numeric ? "1" : "R1", "Linen", numeric ? "2" : "R2", "Runner"]);
    await openQueue(page, numeric);
    const immediate = await page.evaluate(numeric => {
      const key = index => numeric ? index : "R" + index;
      const returned = grid.batchUpdate({
        addedRecords: [{ key: key(3), owner: "Meals" }],
        changedRecords: [{ key: key(2), owner: "Dispatch" }],
        deletedRecords: [{ key: key(1), owner: "Porter" }]
      });
      return [typeof returned, grid.dataSource.map(row => row.owner)];
    }, numeric);
    assert.deepEqual(immediate, ["undefined", ["Dispatch", "Meals"]]);
    await page.getByText("Meals", { exact: true }).waitFor({ timeout: 5000 });
    const queued = await page.evaluate(numeric => {
      const first = { key: numeric ? 2 : "R2", owner: "Reception" };
      const added = { key: numeric ? 5 : "R5", owner: "Laundry" };
      const deleted = { key: numeric ? 3 : "R3", owner: "Meals" };
      return [typeof grid.batchAsyncUpdate({ addedRecords: [added] }), typeof grid.batchAsyncUpdate({ changedRecords: [first], deletedRecords: [deleted] }), grid.dataSource.map(row => row.owner)];
    }, numeric);
    assert.deepEqual(queued, ["undefined", "undefined", ["Dispatch", "Meals"]]);
    await page.getByText("Laundry", { exact: true }).waitFor({ timeout: 5000 });
    assert.deepEqual(await page.locator("#requests td.e-rowcell").allTextContents(), [numeric ? "2" : "R2", "Reception", numeric ? "5" : "R5", "Laundry"]);
    assert.deepEqual(errors, []);
    console.log(JSON.stringify({ version, key: numeric ? "number" : "string", observed, immediate, queued }));
    await page.close();
  }
} finally {
  await browser.close();
}
