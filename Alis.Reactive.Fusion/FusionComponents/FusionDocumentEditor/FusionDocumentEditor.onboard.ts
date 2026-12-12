import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

type Page = Parameters<Gesture>[0];

const body = (page: Page) => page.locator("#subject_viewerContainer");

const editorFocused = (page: Page) => page.locator("#subject_viewerContainer iframe.e-de-text-target").contentFrame().locator("[role=textbox]:focus").waitFor({ state: "attached" });

const written: Gesture = async (page) => {
  await body(page).click({ position: { x: 300, y: 120 } });
  await editorFocused(page);
  await page.keyboard.type("Ruth slept well. ");
};

const section = (inlines: readonly object[]) => ({ sectionFormat: { pageWidth: 612, pageHeight: 792, leftMargin: 72, rightMargin: 72, topMargin: 72, bottomMargin: 72 }, blocks: [{ inlines }], headersFooters: {} });

const forms = JSON.stringify({
  sections: [
    section([
      { text: "Fluids: " },
      { fieldType: 0, hasFieldEnd: true, formFieldData: { name: "Fluids", enabled: true, helpText: "", statusText: "", textInput: { type: "Text", maxLength: 0, defaultValue: "", format: "" } } },
      { bookmarkType: 0, name: "Fluids" },
      { text: "FORMTEXT" },
      { fieldType: 2 },
      { text: "     " },
      { fieldType: 1 },
      { bookmarkType: 1, name: "Fluids" },
      { text: " " },
    ]),
  ],
  enforcement: true,
  protectionType: "FormFieldsOnly",
  hashValue: "",
  saltValue: "",
});

const locked = JSON.stringify({
  sections: [
    section([
      { text: "Mood: " },
      {
        inlines: [{ text: "calm" }],
        contentControlProperties: { lockContentControl: true, lockContents: false, color: "#00000000", type: "RichText", hasPlaceHolderText: false, multiline: false, isTemporary: false, characterFormat: {}, contentControlListItems: [] },
      },
      { text: " noted." },
    ]),
  ],
});

const menu = async (page: Page, item: string) => {
  await body(page).click({ position: { x: 140, y: 118 }, button: "right" });
  await page.locator(".e-contextmenu-wrapper").getByText(item, { exact: true }).click();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-documenteditor", name: "DocumentEditor", global: "ej.documenteditor.DocumentEditor" },
  summary: "A document editor: EJ2's DocumentEditor, a Word document a person writes, searches, comments on and reviews.",
  generic: null,
  inject: ["documenteditor.Selection", "documenteditor.Editor", "documenteditor.EditorHistory", "documenteditor.ContextMenu", "documenteditor.Search", "documenteditor.OptionsPane", "documenteditor.SfdtExport", "documenteditor.TextExport", "documenteditor.ImageResizer", "documenteditor.HyperlinkDialog", "documenteditor.TableDialog"],
  html: "<div id=\"subject\" style=\"height:600px\"></div><p id=\"lunch\">Ada ate lunch.</p>",
  options: { height: "600px", isReadOnly: false, enableSelection: true, enableEditor: true, enableEditorHistory: true, enableContextMenu: true, enableSearch: true, enableOptionsPane: true, enableSfdtExport: true, enableTextExport: true, enableImageResizer: true, enableHyperlinkDialog: true, enableTableDialog: true, enableComment: true },
  gestures: {
    contentChange: written,
    requestNavigate: async (page) => {
      await editorFocused(page);
      await page.keyboard.press("Enter");
      await page.keyboard.type("https://example.test ");
      await body(page).click({ position: { x: 370, y: 141 }, modifiers: ["ControlOrMeta"] });
    },
    searchResultsChange: async (page) => {
      await body(page).click({ position: { x: 300, y: 120 } });
      await editorFocused(page);
      await page.keyboard.press("ControlOrMeta+f");
      await page.locator("#subject_option_search_text_box").pressSequentially("Ruth");
      await page.locator("#subject_option_search_text_box:focus").waitFor();
      await page.keyboard.press("Enter");
    },
    beforeCommentAction: async (page) => {
      await menu(page, "New Comment");
      await page.locator("#subject .e-de-cmt-textarea:focus").waitFor();
      await page.keyboard.type("Check her fluids");
      await page.locator("#subject").getByRole("button", { name: "Post", exact: true }).first().click();
    },
    commentDelete: async (page) => {
      await page.locator("#subject .e-de-cp-option").first().click();
      await page.getByRole("menuitem", { name: "Delete", exact: true }).click();
    },
    customContextMenuBeforeOpen: async (page) => {
      await body(page).click({ position: { x: 140, y: 118 }, button: "right" });
      await editorFocused(page);
      await page.keyboard.press("Escape");
    },
    zoomFactorChange: (_page, probe) => probe.call("fitPage", "FitOnePage"),
    documentChange: (_page, probe) => probe.call("openBlank"),
    trackChange: async (page) => {
      await editorFocused(page);
      await page.keyboard.press("ControlOrMeta+Shift+E");
    },
    beforePaste: async (page) => {
      await body(page).click({ position: { x: 300, y: 120 } });
      await editorFocused(page);
      await page.keyboard.type("Ada ate lunch. ");
      await page.keyboard.press("ControlOrMeta+a");
      await page.keyboard.press("ControlOrMeta+c");
      await page.keyboard.press("ArrowRight");
      await page.keyboard.press("ControlOrMeta+v");
    },
    destroyed: (_page, probe) => probe.call("destroy"),
    beforeAcceptRejectChanges: {
      options: { enableTrackChanges: true },
      act: async (page, probe) => {
        await written(page, probe);
        await menu(page, "Accept Changes");
      },
    },
    beforeFormFieldFill: {
      options: { documentEditorSettings: { formFieldSettings: { formFillingMode: "Inline" } } },
      act: async (page, probe) => {
        await probe.call("open", forms);
        await body(page).click({ position: { x: 507, y: 124 } });
        await editorFocused(page);
        await page.keyboard.press("Tab");
      },
    },
    contentControl: {
      act: async (page, probe) => {
        await probe.call("open", locked);
        await body(page).click({ position: { x: 440, y: 120 } });
        await editorFocused(page);
        await page.keyboard.press("ControlOrMeta+a");
        await page.keyboard.type("x");
      },
    },
    unsupportedBorderStyleClick: {
      inject: ["documenteditor.BordersAndShadingDialog"],
      options: { enableBordersAndShadingDialog: true },
      act: async (page, probe) => {
        await written(page, probe);
        await probe.call("showBordersAndShadingDialog");
        await page.locator(".e-dialog .e-ddl").first().click();
        await page.locator(".e-popup-open li[data-value=\"Double\"]").click();
      },
    },
    beforeXmlHttpRequestSend: {
      options: { serviceUrl: "http://probe.test/documenteditor/" },
      act: async (page) => {
        await page.locator("#lunch").click({ clickCount: 3 });
        await page.keyboard.press("ControlOrMeta+c");
        await body(page).click({ position: { x: 300, y: 120 } });
        await editorFocused(page);
        await page.keyboard.press("ControlOrMeta+v");
      },
    },
  },
  unraisable: {
    actionComplete: "DocumentEditor raises it only as collaborative editing saves or locks content through its serviceUrl (collaborative-editing.js:226, :275, :316), and the probe page answers no service request",
    beforeFileOpen: "EJ2 raises it only from DocumentEditorContainer's toolbar Open (tool-bar.js:816), and a DocumentEditor alone has no toolbar",
    documentLoadFailed: "DocumentEditor raises it as its serviceUrl fails to convert a file it opens as a Blob (document-editor.js:3138, :3172) or as open throws before it returns (document-editor.js:2745); a malformed SFDT text throws on the page without raising it, as a run of open with \"{\" shows, and the probe's calls pass no Blob",
    customContextMenuSelect: "DocumentEditor raises it as a person picks a context menu item a page's code added through its contextMenu.addCustomMenu (context-menu.js:677), and the probe calls only the editor's own methods",
    viewChange: "DocumentEditor raises it only 200 ms after its layoutType changes (document-editor.js:1461, :1490), a property a page's code sets, and the probe sets no property once the editor is built",
  },
});
