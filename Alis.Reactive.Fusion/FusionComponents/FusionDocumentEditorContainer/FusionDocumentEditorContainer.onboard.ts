import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

type Page = Parameters<Gesture>[0];

const body = (page: Page) => page.locator("#subject_editor_viewerContainer");

const editorFocused = (page: Page) => page.locator("#subject_editor_viewerContainer iframe.e-de-text-target").contentFrame().locator("[role=textbox]:focus").waitFor({ state: "attached" });

const tool = (page: Page, id: string) => page.locator("#subject_toolbar_" + id).click();

const written: Gesture = async (page) => {
  await body(page).click({ position: { x: 300, y: 120 } });
  await editorFocused(page);
  await page.keyboard.type("Ruth slept well. ");
  await body(page).dblclick({ position: { x: 120, y: 118 } });
};

const pasted = (select: (page: Page) => Promise<void>): Gesture => async (page) => {
  await select(page);
  await page.keyboard.press("ControlOrMeta+c");
  await body(page).click({ position: { x: 300, y: 120 } });
  await editorFocused(page);
  await page.keyboard.press("ControlOrMeta+v");
};

const accepted: OwnPage = {
  act: async (page, probe) => {
    await tool(page, "track");
    await written(page, probe);
    await editorFocused(page);
    await page.keyboard.type("Ada ");
    await page.locator("#subject .e-tab-header").getByText("Changes", { exact: true }).click();
    await page.locator("#subject").getByRole("button", { name: "Accept", exact: true }).first().click();
  },
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-documenteditor", name: "DocumentEditorContainer", global: "ej.documenteditor.DocumentEditorContainer" },
  summary: "A document editor with its toolbar: EJ2's DocumentEditorContainer, a Word document a person writes, comments on and reviews.",
  generic: null,
  html: "<div id=\"subject\" style=\"height:600px\"></div><textarea id=\"note\">Ada ate lunch.</textarea><p id=\"lunch\">Ada ate lunch.</p>",
  options: { height: "600px", enableToolbar: true, showPropertiesPane: false },
  gestures: {
    contentChange: written,
    beforeCommentAction: async (page) => {
      await tool(page, "comment");
      await page.locator("#subject .e-de-cmt-textarea:focus").waitFor();
      await page.keyboard.type("Check her fluids");
      await page.locator("#subject").getByRole("button", { name: "Post", exact: true }).first().click();
    },
    commentDelete: async (page) => {
      await page.locator("#subject .e-de-cp-option").first().click();
      await page.getByRole("menuitem", { name: "Delete", exact: true }).click();
    },
    toolbarClick: async (page) => {
      await tool(page, "content_control");
      await body(page).click({ position: { x: 300, y: 300 } });
    },
    customContextMenuBeforeOpen: async (page) => {
      await body(page).click({ position: { x: 120, y: 118 }, button: "right" });
      await body(page).click({ position: { x: 300, y: 300 } });
    },
    beforePaste: pasted(async (page) => {
      await page.locator("#note").click();
      await page.keyboard.press("ControlOrMeta+a");
    }),
    trackChange: async (page) => {
      await body(page).click({ position: { x: 300, y: 120 } });
      await editorFocused(page);
      await page.keyboard.press("ControlOrMeta+Shift+E");
    },
    destroyed: (_page, probe) => probe.call("destroy"),
    beforeAcceptRejectChanges: accepted,
    beforeXmlHttpRequestSend: {
      options: { serviceUrl: "http://probe.test/documenteditor/" },
      act: async (page) => {
        const chooser = page.waitForEvent("filechooser");
        await tool(page, "open");
        await (await chooser).setFiles({ name: "care.docx", mimeType: "application/vnd.openxmlformats-officedocument.wordprocessingml.document", buffer: Buffer.from("PK") });
      },
    },
    serviceFailure: {
      options: { serviceUrl: "http://probe.test/documenteditor/" },
      act: pasted((page) => page.locator("#lunch").click({ clickCount: 3 })),
    },
    documentChange: { act: (page) => tool(page, "new") },
    fileMenuItemClick: {
      options: { toolbarMode: "Ribbon", fileMenuItems: ["New", { text: "Print summary", id: "summary" }] },
      act: async (page) => {
        await page.getByText("File", { exact: true }).first().click();
        await page.getByRole("menuitem", { name: "Print summary" }).click();
      },
    },
  },
  unraisable: {
    contentControl: "DocumentEditorContainer raises it nowhere: its documentEditor raises its own contentControl (selection.js:13277), and the container passes on the events of its documentEditor it wires (document-editor-container.js:623-639), which hold no contentControl",
    customContextMenuSelect: "DocumentEditorContainer raises it as a person picks a context menu item a page's code added through its documentEditor's contextMenu.addCustomMenu (document-editor-container.js:963), and the probe calls only the container's own methods",
  },
});
