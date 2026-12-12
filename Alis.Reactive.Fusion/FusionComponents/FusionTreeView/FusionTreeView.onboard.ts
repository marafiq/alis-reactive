import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

const wings = [
  { code: "east", name: "East wing", wards: [{ code: "north", name: "North ward" }, { code: "south", name: "South ward" }] },
  { code: "west", name: "West wing", wards: [{ code: "garden", name: "Garden ward" }] },
];

const select: Gesture = async (page, probe) => {
  const node = await probe.box(page.getByText("West wing", { exact: true }));
  await page.mouse.click(node.x + node.width / 2, node.y + node.height / 2);
};

const edit: Gesture = async (page, probe) => {
  const node = await probe.box(page.getByText("West wing", { exact: true }));
  await page.mouse.dblclick(node.x + node.width / 2, node.y + node.height / 2);
  await page.locator(".e-tree-input").fill("West annex");
  await page.locator(".e-tree-input:focus").waitFor();
  await page.keyboard.press("Enter");
};

const drag: Gesture = async (page, probe) => {
  const from = await probe.box(page.getByText("West wing", { exact: true }));
  const to = await probe.box(page.getByText("East wing", { exact: true }));
  await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
  await page.mouse.down();
  await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2 - 5, { steps: 4 });
  await page.mouse.move(to.x + to.width / 2, to.y + to.height / 2, { steps: 8 });
  await page.mouse.up();
};

const expandAndCollapse: Gesture = async (page) => {
  await page.locator(".e-icon-expandable").first().click();
  await page.locator(".e-icon-collapsible").first().click();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "TreeView", global: "ej.navigations.TreeView" },
  summary: "A tree view: EJ2's TreeView, nodes in a tree a person expands, selects, checks, renames or drags.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { fields: { dataSource: wings, id: "code", text: "name", child: "wards" }, showCheckBox: true, allowDragAndDrop: true, allowEditing: true },
  gestures: {
    nodeSelecting: select,
    nodeSelected: select,
    nodeClicked: select,
    nodeExpanding: expandAndCollapse,
    nodeExpanded: expandAndCollapse,
    drawNode: expandAndCollapse,
    nodeCollapsing: expandAndCollapse,
    nodeCollapsed: expandAndCollapse,
    nodeChecking: (page) => page.locator(".e-frame").first().click(),
    nodeChecked: (page) => page.locator(".e-frame").first().click(),
    keyPress: async (page, probe) => {
      const node = await probe.box(page.getByText("East wing", { exact: true }));
      await page.mouse.click(node.x + node.width / 2, node.y + node.height / 2);
      await page.keyboard.press("ArrowDown");
    },
    nodeEditing: { act: edit },
    nodeEdited: { act: edit },
    dataSourceChanged: { act: edit },
    nodeDragStart: { act: drag },
    nodeDragging: { act: drag },
    nodeDragStop: { act: drag },
    nodeDropped: { act: drag },
    dataBound: (_page, probe) => probe.call("setProperties", { fields: { dataSource: wings.slice(0, 1), id: "code", text: "name", child: "wards" } }),
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    actionFailure: "TreeView raises it when its DataManager query fails (treeview.js:432, 450, 2088 and 5126), and the shared DataManager has no door on a component",
  },
});
