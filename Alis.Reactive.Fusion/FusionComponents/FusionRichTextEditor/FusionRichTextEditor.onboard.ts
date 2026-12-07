import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const chart = "<img alt=\"Chart\" width=\"40\" height=\"40\" src=\"data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='40' height='40'%3E%3Crect width='40' height='40' fill='teal'/%3E%3C/svg%3E\" />";

const picture = { name: "wound.png", mimeType: "image/png", buffer: Buffer.from("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==", "base64") };

const sound = { name: "handover.mp3", mimeType: "audio/mpeg", buffer: Buffer.from("ID3") };

const word = (page: Parameters<Gesture>[0]) => page.locator(".e-content p").first();

const place: Gesture = (page) => word(page).click({ position: { x: 8, y: 8 } });

const pick: Gesture = (page) => word(page).dblclick({ position: { x: 8, y: 8 } });

const leave: Gesture = (page) => page.mouse.click(700, 500);

const bold: Gesture = async (page, probe) => {
  await pick(page, probe);
  await page.locator("#subject_toolbar_Bold").click();
};

const link: Gesture = async (page, probe) => {
  await place(page, probe);
  await page.locator("#subject_toolbar_CreateLink").click();
  await page.getByRole("button", { name: "Cancel" }).click();
};

const quick: OwnPage = {
  act: async (page, probe) => {
    await page.getByAltText("Chart").click();
    await leave(page, probe);
  },
};

const uploadImage = (saveUrl: string): OwnPage => ({
  options: { insertImageSettings: { saveUrl, removeUrl: saveUrl } },
  act: async (page, probe) => {
    await place(page, probe);
    await page.locator("#subject_toolbar_Image").click();
    await page.locator(".e-dialog input.e-uploader").setInputFiles(picture);
    await probe.seen(saveUrl === "http://probe.test/" ? "imageUploadSuccess" : "imageUploadFailed");
    await page.locator(".e-dlg-content").getByTitle("Remove").click();
  },
});

const uploadSound = (saveUrl: string): OwnPage => ({
  options: { toolbarSettings: { items: ["Audio"] }, insertAudioSettings: { saveUrl, removeUrl: saveUrl } },
  inject: ["richtexteditor.Audio"],
  act: async (page, probe) => {
    await place(page, probe);
    await page.locator("#subject_toolbar_Audio").click();
    await page.locator(".e-dialog input.e-uploader").setInputFiles(sound);
    await probe.seen(saveUrl === "http://probe.test/" ? "fileUploadSuccess" : "fileUploadFailed");
    await page.locator(".e-dlg-content").getByTitle("Remove").click();
  },
});

const paste: OwnPage = {
  inject: ["richtexteditor.PasteCleanup"],
  act: async (page, probe) => {
    await pick(page, probe);
    await page.keyboard.press("ControlOrMeta+c");
    await page.keyboard.press("End");
    await page.keyboard.press("ControlOrMeta+v");
  },
};

const resize: OwnPage = {
  options: { enableResize: true },
  inject: ["richtexteditor.Resize"],
  act: async (page, probe) => {
    const handle = await probe.box(page.locator(".e-resize-handle"));
    await page.mouse.move(handle.x + handle.width / 2, handle.y + handle.height / 2);
    await page.mouse.down();
    await page.mouse.move(handle.x + 30, handle.y + 30, { steps: 4 });
    await page.mouse.move(handle.x + 60, handle.y + 60, { steps: 4 });
    await page.mouse.up();
  },
};

const assistant: OwnPage = {
  options: { toolbarSettings: { items: ["AIQuery"] } },
  inject: ["richtexteditor.AIAssistant"],
  act: async (page, probe) => {
    await place(page, probe);
    await page.locator("#subject_toolbar_AIQuery").click();
    await page.locator(".e-assist-textarea").fill("Summarize the round");
    await page.locator(".e-assist-send").click();
    await page.locator(".e-assist-stop").click();
    await page.locator(".e-rte-aiquery-popup .e-close").click();
  },
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-richtexteditor", name: "RichTextEditor", global: "ej.richtexteditor.RichTextEditor" },
  summary: "A rich text editor: EJ2's RichTextEditor, which holds a member's formatted text as HTML.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  inject: ["richtexteditor.Toolbar", "richtexteditor.Link", "richtexteditor.Image", "richtexteditor.HtmlEditor", "richtexteditor.QuickToolbar"],
  html: "<textarea id=\"subject\"></textarea>",
  options: { value: "<p>Slept well after supper</p><p>" + chart + "</p>" },
  gestures: {
    focus: place,
    selectionChanged: pick,
    toolbarClick: bold,
    actionBegin: bold,
    actionComplete: bold,
    updatedToolbarStatus: bold,
    change: async (page, probe) => {
      await place(page, probe);
      await page.keyboard.press("End");
      await page.keyboard.type(" and ate breakfast");
      await leave(page, probe);
    },
    blur: async (page, probe) => {
      await place(page, probe);
      await leave(page, probe);
    },
    beforeDialogOpen: link,
    dialogOpen: link,
    beforeDialogClose: link,
    dialogClose: link,
    beforeQuickToolbarOpen: quick,
    quickToolbarOpen: quick,
    quickToolbarClose: quick,
    beforeImageDrop: { act: (page) => page.getByAltText("Chart").dragTo(word(page)) },
    afterImageDelete: {
      act: async (page) => {
        await page.getByAltText("Chart").click();
        await page.locator(".e-rte-quick-popup.e-popup-open").getByTitle("Remove", { exact: true }).click();
      },
    },
    destroyed: (_page, probe) => probe.call("destroy"),
    imageSelected: uploadImage("http://probe.test/"),
    beforeImageUpload: uploadImage("http://probe.test/"),
    imageUploading: uploadImage("http://probe.test/"),
    imageUploadSuccess: uploadImage("http://probe.test/"),
    imageRemoving: uploadImage("http://probe.test/"),
    imageUploadFailed: uploadImage("http://probe.test/upload"),
    fileSelected: uploadSound("http://probe.test/"),
    beforeFileUpload: uploadSound("http://probe.test/"),
    fileUploading: uploadSound("http://probe.test/"),
    fileUploadSuccess: uploadSound("http://probe.test/"),
    fileRemoving: uploadSound("http://probe.test/"),
    fileUploadFailed: uploadSound("http://probe.test/upload"),
    afterMediaDelete: {
      options: { value: "<p>Evening round <audio controls><source src=\"http://probe.test/round.mp3\" type=\"audio/mp3\" /></audio></p>" },
      inject: ["richtexteditor.Audio"],
      act: async (page, probe) => {
        await place(page, probe);
        await page.keyboard.press("End");
        await page.keyboard.press("Backspace");
      },
    },
    resizeStart: resize,
    resizing: resize,
    resizeStop: resize,
    beforePasteCleanup: paste,
    afterPasteCleanup: paste,
    beforeClipboardWrite: {
      inject: ["richtexteditor.ClipBoardCleanup"],
      act: async (page, probe) => {
        await pick(page, probe);
        await page.keyboard.press("ControlOrMeta+c");
      },
    },
    slashMenuItemSelect: {
      options: { slashMenuSettings: { enable: true } },
      inject: ["richtexteditor.SlashMenu"],
      act: async (page, probe) => {
        await place(page, probe);
        await page.keyboard.press("End");
        await page.keyboard.press("Enter");
        await page.keyboard.type("/");
        await page.getByRole("option").first().click();
      },
    },
    documentExporting: {
      options: { toolbarSettings: { items: ["ExportWord"] }, exportWord: { serviceUrl: "http://probe.test/export" } },
      inject: ["richtexteditor.ImportExport"],
      act: (page) => page.locator("#subject_toolbar_ExportWord").click(),
    },
    wordImporting: {
      options: { toolbarSettings: { items: ["ImportWord"] }, importWord: { serviceUrl: "http://probe.test/" } },
      inject: ["richtexteditor.ImportExport"],
      act: async (page) => {
        const chooser = page.waitForEvent("filechooser");
        await page.locator("#subject_toolbar_ImportWord").click();
        await (await chooser).setFiles({ name: "handover.docx", mimeType: "application/vnd.openxmlformats-officedocument.wordprocessingml.document", buffer: Buffer.from("PK") });
      },
    },
    beforePopupOpen: assistant,
    aiAssistantPromptRequest: assistant,
    aiAssistantStopRespondingClick: assistant,
    aiAssistantToolbarClick: assistant,
    beforePopupClose: assistant,
  },
  unraisable: {
    toolbarStatusUpdate: "EJ2 documents it as deprecated and no longer raised, and no function of ej2-richtexteditor triggers it; updatedToolbarStatus carries the toolbar's status",
    beforeMediaDrop: "EJ2 raises it in Audio.dragDrop and Video.dragDrop only for a drop that carries an audio or video file dragged in from outside the browser, which Chromium's input in the probe page cannot make",
  },
});
