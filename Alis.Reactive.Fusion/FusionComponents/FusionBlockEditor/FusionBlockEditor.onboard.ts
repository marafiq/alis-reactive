import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const picture = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAKAAAAB4CAIAAAD6wG44AAABHUlEQVR42u3RgRAAQAgAsHCCCOwRI4kjj293M1jk61Om65QQLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYME/W4YdikXIKYRBAAAAAElFTkSuQmCC";

const first = (page: Parameters<Gesture>[0]) => page.getByText("Ruth ate breakfast.");

const selected: Gesture = async (page, probe) => {
  const text = await probe.box(first(page));
  await page.mouse.move(text.x + 2, text.y + text.height / 2);
  await page.mouse.down();
  await page.mouse.move(text.x + text.width - 2, text.y + text.height / 2, { steps: 6 });
  await page.mouse.up();
};

const dragged: Gesture = async (page, probe) => {
  await first(page).hover();
  const handle = await probe.box(page.locator(".e-block-drag-icon"));
  const to = await probe.box(page.getByText("She walked to the garden."));
  await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
  await page.mouse.down();
  await page.mouse.move(handle.x + 5, handle.y + 10, { steps: 3 });
  await page.mouse.move(to.x + 20, to.y + to.height - 2, { steps: 10 });
  await page.mouse.up();
};

const uploaded = (saveUrl: string): OwnPage => ({
  options: { imageBlockSettings: { saveUrl, path: "http://probe.test/images/" } },
  act: async (page) => {
    await page.getByText("She walked to the garden.").hover();
    await page.locator(".e-block-add-icon").click();
    await page.getByText("Image", { exact: true }).click();
    const chooser = page.waitForEvent("filechooser");
    await page.getByText("Browse...").click();
    await (await chooser).setFiles({ name: "ward.png", mimeType: "image/png", buffer: Buffer.from(picture.split(",")[1] ?? "", "base64") });
  },
});

const sent = uploaded("http://probe.test/");

const failed = uploaded("http://probe.test/upload");

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-blockeditor", name: "BlockEditor", global: "ej.blockeditor.BlockEditor" },
  summary: "A block editor: EJ2's BlockEditor, a document of blocks a person writes, selects, moves and fills with images.",
  generic: null,
  html: "<div id=\"subject\"></div><button id=\"away\">Away</button>",
  options: {
    blocks: [
      { blockType: "Paragraph", content: [{ contentType: "Text", content: "Ruth ate breakfast." }] },
      { blockType: "Paragraph", content: [{ contentType: "Text", content: "She walked to the garden." }] },
    ],
  },
  gestures: {
    focus: (page) => first(page).click(),
    blockChanged: async (page) => {
      await first(page).click();
      await page.keyboard.type(" Tea too.");
    },
    blur: (page) => page.getByRole("button", { name: "Away" }).click(),
    selectionChanged: selected,
    blockDragStart: dragged,
    beforeFileUpload: sent,
    fileUploading: sent,
    fileUploadSuccess: sent,
    fileUploadFailed: failed,
  },
  unraisable: {
    beforePasteCleanup: "BlockEditor declares it (blockeditor.js:735) and no code in @syncfusion/ej2-blockeditor raises it",
    afterPasteCleanup: "BlockEditor declares it (blockeditor.js:738) and no code in @syncfusion/ej2-blockeditor raises it",
  },
});
