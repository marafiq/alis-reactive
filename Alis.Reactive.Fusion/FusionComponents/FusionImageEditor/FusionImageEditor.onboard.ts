import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const picture = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAKAAAAB4CAIAAAD6wG44AAABHUlEQVR42u3RgRAAQAgAsHCCCOwRI4kjj293M1jk61Om65QQLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYME/W4YdikXIKYRBAAAAAElFTkSuQmCC";

const tool = (page: Parameters<Gesture>[0], title: string) => page.locator(`#subject .e-toolbar-item[title="${title}"]`).first().click();

const opened = (act: Gesture, options: Readonly<Record<string, unknown>> = {}): OwnPage => ({
  options,
  act: async (page, probe) => {
    await probe.call("open", picture);
    await probe.seen("fileOpened");
    await act(page, probe);
  },
});

const cropped = opened(async (_page, probe) => {
  await probe.call("select", "Square");
  await probe.call("crop");
});

const zoomed = opened(async (page, probe) => {
  await tool(page, "Zoom In");
  await tool(page, "Zoom In");
  const canvas = await probe.box(page.locator("#subject_lowerCanvas"));
  await page.mouse.move(canvas.x + canvas.width / 2, canvas.y + canvas.height / 2);
  await page.mouse.down();
  await page.mouse.move(canvas.x + canvas.width / 2 + 60, canvas.y + canvas.height / 2 + 30, { steps: 6 });
  await page.mouse.up();
  await page.mouse.click(canvas.x + 30, canvas.y + 30);
});

const drawn: Gesture = async (page, probe) => {
  await tool(page, "Annotation");
  await page.getByText("Rectangle", { exact: true }).click();
  const canvas = await probe.box(page.locator("#subject_lowerCanvas"));
  await page.mouse.move(canvas.x + 200, canvas.y + 150);
  await page.mouse.down();
  await page.mouse.move(canvas.x + 320, canvas.y + 260, { steps: 6 });
  await page.mouse.up();
};

const shape = opened(drawn);

const duplicated = opened(async (page, probe) => {
  await drawn(page, probe);
  await page.locator("#subject_quickAccessToolbar #subject_duplicate").click();
});

const filtered = opened(async (page) => {
  await tool(page, "Filter");
  await page.getByText("Sepia", { exact: true }).click();
});

const tuned = opened(async (page, probe) => {
  await tool(page, "Finetune");
  await page.getByRole("button", { name: "Brightness" }).click();
  const handle = await probe.box(page.locator("#subject .e-slider .e-handle").first());
  await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
  await page.mouse.down();
  await page.mouse.move(handle.x + 40, handle.y + handle.height / 2, { steps: 5 });
  await page.mouse.up();
});

const saved = opened(async (page, probe) => {
  await Promise.all([page.waitForEvent("download"), probe.call("export", "PNG", "ward")]);
});

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-image-editor", name: "ImageEditor", global: "ej.imageeditor.ImageEditor" },
  summary: "An image editor: EJ2's ImageEditor, a picture a person crops, turns, annotates, filters and saves.",
  generic: null,
  html: "<div id=\"subject\" style=\"width:800px;height:500px\"></div>",
  options: { width: "800px", height: "500px" },
  gestures: {
    fileOpened: (_page, probe) => probe.call("open", picture),
    zooming: zoomed,
    panning: zoomed,
    click: zoomed,
    rotating: opened((_page, probe) => probe.call("rotate", 90)),
    flipping: opened((_page, probe) => probe.call("flip", "Horizontal")),
    cropping: cropped,
    selectionChanging: cropped,
    frameChange: opened((page) => tool(page, "Frame")),
    resizing: opened((_page, probe) => probe.call("resize", 100, 75)),
    shapeChanging: shape,
    shapeChange: shape,
    quickAccessToolbarOpen: shape,
    quickAccessToolbarItemClick: duplicated,
    imageFiltering: filtered,
    finetuneValueChanging: tuned,
    beforeSave: saved,
    saved,
    destroyed: (_page, probe) => probe.call("destroy"),
  },
});
