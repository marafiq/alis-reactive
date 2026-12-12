import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

type Page = Parameters<Gesture>[0];

const at = async (page: Page, x: number, y: number) => {
  const box = await page.locator("#subject").boundingBox();
  if (box === null) throw new Error("the diagram is not shown");
  return { x: box.x + x, y: box.y + y };
};

const drag = async (page: Page, from: { x: number; y: number }, to: { x: number; y: number }) => {
  await page.mouse.move(from.x, from.y);
  await page.mouse.down();
  await page.mouse.move(from.x + 5, from.y + 5, { steps: 2 });
  await page.mouse.move(to.x, to.y, { steps: 8 });
  await page.mouse.up();
};

const centre = (box: { x: number; y: number; width: number; height: number }) => ({ x: box.x + box.width / 2, y: box.y + box.height / 2 });

const nodes = [
  { id: "admission", offsetX: 150, offsetY: 120, width: 120, height: 50, annotations: [{ content: "Admission" }, { id: "flag", content: "" }], fixedUserHandles: [{ id: "note", width: 16, height: 16, offset: { x: 1, y: 0 }, margin: { left: 12 }, pathData: "M0,0 L10,0 L10,10 L0,10 Z" }, { id: "badge", width: 16, height: 16, offset: { x: 0, y: 0 }, pathData: "" }] },
  { id: "assessment", offsetX: 420, offsetY: 120, width: 120, height: 50, annotations: [{ content: "Assessment" }], expandIcon: { shape: "Minus", width: 14, height: 14 } },
  { id: "review", offsetX: 420, offsetY: 320, width: 120, height: 50, annotations: [{ content: "Review" }] },
  { id: "discharge", offsetX: 600, offsetY: 300, width: 100, height: 50, annotations: [{ content: "Discharge" }] },
  { id: "notes", offsetX: 620, offsetY: 120, width: 100, height: 60, shape: { type: "HTML" } },
];

const connectors = [
  { id: "next", sourceID: "admission", targetID: "assessment" },
  { id: "then", sourceID: "assessment", targetID: "review" },
];

const menu: OwnPage = {
  options: { contextMenuSettings: { show: true } },
  inject: ["diagrams.DiagramContextMenu", "diagrams.UndoRedo"],
  act: async (page) => {
    await drag(page, await at(page, 420, 320), await at(page, 460, 360));
    await page.mouse.click((await at(page, 460, 360)).x, (await at(page, 460, 360)).y, { button: "right" });
    await page.getByRole("menuitem", { name: "Undo" }).click();
    await page.mouse.click((await at(page, 420, 120)).x, (await at(page, 420, 120)).y, { button: "right" });
    await page.getByRole("menuitem", { name: "Order" }).hover();
    await page.getByRole("menuitem", { name: "Bring To Front" }).click();
    await page.mouse.click((await at(page, 420, 120)).x, (await at(page, 420, 120)).y, { button: "right" });
    await page.getByRole("menuitem", { name: "Cut" }).click();
  },
};

const segments: OwnPage = {
  inject: ["diagrams.ConnectorEditing"],
  options: { connectors: [{ id: "route", type: "Orthogonal", sourcePoint: { x: 100, y: 360 }, targetPoint: { x: 300, y: 440 }, segments: [{ type: "Orthogonal", direction: "Right", length: 100 }], constraints: 2043518 }] },
  act: async (page) => {
    const joint = await at(page, 150, 360);
    await page.mouse.click(joint.x, joint.y);
    const thumb = page.locator("[id^='orthoThumb'], [id^='segementThumb']").first();
    const box = await thumb.boundingBox();
    if (box === null) throw new Error("no segment thumb");
    await drag(page, centre(box), { x: centre(box).x, y: centre(box).y + 30 });
  },
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-diagrams", name: "Diagram", global: "ej.diagrams.Diagram" },
  summary: "A diagram: EJ2's Diagram, shapes joined by connectors that a person selects, moves, resizes, links and labels.",
  generic: null,
  inject: ["diagrams.UndoRedo"],
  html: "<div id=\"subject\"></div>",
  options: { width: "700px", height: "450px", nodes, connectors, selectedItems: { userHandles: [{ name: "clone", pathData: "M0,0 L10,10 M10,0 L0,10", side: "Right", offset: 0.5, margin: { left: 10 } }] } },
  gestures: {
    mouseEnter: async (page) => {
      const node = await at(page, 150, 120);
      await page.mouse.move(node.x, node.y, { steps: 4 });
      const empty = await at(page, 640, 420);
      await page.mouse.move(empty.x, empty.y, { steps: 4 });
    },
    click: async (page) => {
      const node = await at(page, 150, 120);
      await page.mouse.click(node.x, node.y);
    },
    targetPointChange: async (page) => {
      const middle = await at(page, 285, 120);
      await page.mouse.click(middle.x, middle.y);
      const end = await page.locator("#connectorTargetThumb").boundingBox();
      if (end === null) throw new Error("no connector end");
      await drag(page, centre(end), await at(page, 600, 300));
      const node = await at(page, 150, 120);
      await page.mouse.click(node.x, node.y);
    },
    onUserHandleMouseDown: async (page) => {
      const node = await at(page, 150, 120);
      await page.mouse.click(node.x, node.y);
      const handle = await page.locator("#clone_userhandle").boundingBox();
      if (handle === null) throw new Error("no user handle");
      await page.mouse.move(centre(handle).x, centre(handle).y, { steps: 3 });
      await page.mouse.down();
      await page.mouse.up();
      const empty = await at(page, 640, 420);
      await page.mouse.move(empty.x, empty.y, { steps: 3 });
    },
    fixedUserHandleClick: async (page) => {
      const handle = await page.locator("#admission_note_groupElement").boundingBox();
      if (handle === null) throw new Error("no fixed user handle");
      await page.mouse.move(centre(handle).x, centre(handle).y, { steps: 3 });
      await page.mouse.down();
      await page.mouse.up();
      const empty = await at(page, 640, 420);
      await page.mouse.move(empty.x, empty.y, { steps: 3 });
    },
    positionChange: async (page) => {
      const node = await at(page, 150, 120);
      await page.mouse.click(node.x, node.y);
      await drag(page, await at(page, 150, 120), await at(page, 180, 200));
    },
    sizeChange: async (page) => {
      const node = await at(page, 180, 200);
      await page.mouse.click(node.x, node.y);
      const handle = await page.locator("#resizeSouthEast").boundingBox();
      if (handle === null) throw new Error("no resize handle");
      await drag(page, centre(handle), { x: centre(handle).x + 30, y: centre(handle).y + 20 });
    },
    rotateChange: async (page) => {
      const node = await at(page, 180, 200);
      await page.mouse.click(node.x, node.y);
      const handle = await page.locator("#rotateThumb").boundingBox();
      if (handle === null) throw new Error("no rotate handle");
      await drag(page, centre(handle), { x: centre(handle).x + 60, y: centre(handle).y + 30 });
    },
    textEdit: async (page) => {
      const node = await at(page, 420, 320);
      await page.mouse.dblclick(node.x, node.y);
      await page.locator("#subject_editBox:focus").waitFor();
      await page.keyboard.type(" done");
      const empty = await at(page, 640, 420);
      await page.mouse.click(empty.x, empty.y);
    },
    expandStateChange: async (page) => {
      const icon = await page.locator("#assessment_icon_content_rect").boundingBox();
      if (icon === null) throw new Error("no expand icon");
      await page.mouse.click(centre(icon).x, centre(icon).y);
    },
    mouseWheel: async (page) => {
      const node = await at(page, 300, 250);
      await page.mouse.move(node.x, node.y);
      await page.keyboard.down("Control");
      await page.mouse.wheel(0, -200);
      await page.keyboard.up("Control");
    },
    contextMenuClick: menu,
    elementDraw: {
      options: { drawingObject: { shape: { type: "Basic", shape: "Rectangle" } }, tool: 8 },
      act: async (page) => drag(page, await at(page, 560, 360), await at(page, 640, 420)),
    },
    segmentChange: segments,
    onImageLoad: {
      options: { nodes: [{ id: "photo", offsetX: 150, offsetY: 120, shape: { type: "Image", source: "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==" } }] },
      act: async (page) => {
        const node = await at(page, 150, 120);
        await page.mouse.click(node.x, node.y);
      },
    },
    loaded: (_page, probe) => probe.call("loadDiagram", "{}"),
    layoutUpdated: {
      options: { layout: { type: "HierarchicalTree", enableAnimation: false }, nodes: [{ id: "admission", width: 120, height: 50, expandIcon: { shape: "Minus", width: 14, height: 14 } }, { id: "assessment", width: 120, height: 50 }, { id: "review", width: 120, height: 50 }], connectors: [{ id: "next", sourceID: "admission", targetID: "assessment" }, { id: "then", sourceID: "admission", targetID: "review" }], selectedItems: {} },
      inject: ["diagrams.HierarchicalTree"],
      act: (_page, probe) => probe.call("doLayout"),
    },
    diagramExporting: {
      inject: ["diagrams.ImportAndExportVisio"],
      act: async (page, probe) => {
        await Promise.all([page.waitForEvent("download"), probe.call("exportToVisio")]);
      },
    },
  },
  unraisable: {
    getConnectorDefaults: "Diagram merges its answer into each connector as the connector's defaults (diagram.js:7537), an object, and the probe answers a template with HTML, so no probe page sets it",
    getNodeDefaults: "Diagram merges its answer into each node as the node's defaults (diagram.js:7519), an object, and the probe answers a template with HTML, so no probe page sets it",
    getCustomCursor: "Diagram takes its answer as a CSS cursor name (diagram.js:2422), and the probe answers a template with HTML, so no probe page sets it",
    getCustomProperty: "Diagram takes its answer as the names of the properties it serializes (diagram-util.js:1242), and the probe answers a template with HTML, so no probe page sets it",
    getCustomTool: "Diagram takes its answer as the tool whose mouseDown it calls (diagram.js:2404), and the probe answers a template with HTML, so no probe page sets it",
    getDescription: "Diagram takes its answer as an annotation's accessible description (diagram.js:7888), text, and the probe answers a template with HTML, so no probe page sets it",
    setNodeTemplate: "Diagram measures its answer as a diagram element (diagram.js:7877), and the probe answers a template with HTML, so no probe page sets it",
    updateSelection: "Diagram calls it with the object an undo or redo restores (undo-redo.js:407) and uses no answer of it, and the probe answers a template with HTML, so no probe page sets it",
    animationComplete: "Diagram raises it once a layout's expand or collapse animation ends (layout-animation.js:69), and in EJ2 33.1.47 a pointer over a laid-out node whose layout animates throws reading setOffsetWithRespectToBounds before the animation starts",
    commandExecute: "Diagram declares it (diagram.js:14771) and no code in @syncfusion/ej2-diagrams raises it",
    dataLoaded: "Diagram raises it as it binds dataSourceSettings while it is built (data-binding.js:63) or once a remote DataManager answers (data-binding.js:90), and the shared DataManager has no door on a component",
    diagramImporting: "Diagram raises it while importFromVisio reads a Visio file a page's code hands it (visio-import-export.js:402), and a probe gesture hands a method no file",
    dragEnter: "Diagram raises it as a symbol a person drags from a SymbolPalette enters it (diagram.js:13263), and the probe page builds the diagram alone",
    dragOver: "Diagram raises it as a symbol a person drags from a SymbolPalette moves over it (command-manager.js:456), and the probe page builds the diagram alone",
    dragLeave: "Diagram raises it as a symbol a person drags from a SymbolPalette leaves it (diagram.js:13793), and the probe page builds the diagram alone",
    drop: "Diagram raises it as a person drops a symbol dragged from a SymbolPalette on it (diagram.js:13626), and the probe page builds the diagram alone",
    historyStateChange: "Diagram raises it only as undo or redo meets an entry a page's code added with addHistoryEntry, handing it to its historyManager's undo or redo functions (undo-redo.js:221-227), which a probe page's options cannot hold",
  },
});
