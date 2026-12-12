import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

type Page = Parameters<Gesture>[0];

const carePlan = "data:application/pdf;base64,JVBERi0xLjQKMSAwIG9iago8PCAvVHlwZSAvQ2F0YWxvZyAvUGFnZXMgMiAwIFIgL091dGxpbmVzIDEwIDAgUiAvQWNyb0Zvcm0gPDwgL0ZpZWxkcyBbOCAwIFJdIC9EQSAoL0hlbHYgMCBUZiAwIGcpIC9EUiA8PCAvRm9udCA8PCAvSGVsdiA1IDAgUiA+PiA+PiA+PiA+PgplbmRvYmoKMiAwIG9iago8PCAvVHlwZSAvUGFnZXMgL0tpZHMgWzMgMCBSIDYgMCBSXSAvQ291bnQgMiA+PgplbmRvYmoKMyAwIG9iago8PCAvVHlwZSAvUGFnZSAvUGFyZW50IDIgMCBSIC9NZWRpYUJveCBbMCAwIDYxMiA3OTJdIC9SZXNvdXJjZXMgPDwgL0ZvbnQgPDwgL0YxIDUgMCBSID4+ID4+IC9Db250ZW50cyA0IDAgUiAvQW5ub3RzIFs3IDAgUiA4IDAgUl0gPj4KZW5kb2JqCjQgMCBvYmoKPDwgL0xlbmd0aCA4MCA+PgpzdHJlYW0KQlQgL0YxIDE4IFRmIDcyIDcyMCBUZCAoUnV0aCBzbGVwdCB3ZWxsLikgVGogMCAtNDAgVGQgKFJlYWQgdGhlIGNhcmUgcGxhbikgVGogRVQKZW5kc3RyZWFtCmVuZG9iago1IDAgb2JqCjw8IC9UeXBlIC9Gb250IC9TdWJ0eXBlIC9UeXBlMSAvQmFzZUZvbnQgL0hlbHZldGljYSA+PgplbmRvYmoKNiAwIG9iago8PCAvVHlwZSAvUGFnZSAvUGFyZW50IDIgMCBSIC9NZWRpYUJveCBbMCAwIDYxMiA3OTJdIC9SZXNvdXJjZXMgPDwgL0ZvbnQgPDwgL0YxIDUgMCBSID4+ID4+IC9Db250ZW50cyA5IDAgUiA+PgplbmRvYmoKNyAwIG9iago8PCAvVHlwZSAvQW5ub3QgL1N1YnR5cGUgL0xpbmsgL1JlY3QgWzcyIDY3MiAyNjAgNjk2XSAvQm9yZGVyIFswIDAgMF0gL0EgPDwgL1MgL1VSSSAvVVJJIChodHRwczovL2V4YW1wbGUudGVzdC8pID4+ID4+CmVuZG9iago4IDAgb2JqCjw8IC9UeXBlIC9Bbm5vdCAvU3VidHlwZSAvV2lkZ2V0IC9GVCAvVHggL0ZmIDIgL1QgKEZsdWlkcykgL1JlY3QgWzcyIDYwMCAzMDAgNjI0XSAvUCAzIDAgUiAvRiA0IC9EQSAoL0hlbHYgMTIgVGYgMCBnKSAvViAoKSAvTUsgPDwgL0JDIFswIDAgMF0gPj4gPj4KZW5kb2JqCjkgMCBvYmoKPDwgL0xlbmd0aCA1NiA+PgpzdHJlYW0KQlQgL0YxIDE4IFRmIDcyIDcyMCBUZCAoU2hlIHdhbGtlZCB0byB0aGUgZ2FyZGVuLikgVGogRVQKZW5kc3RyZWFtCmVuZG9iagoxMCAwIG9iago8PCAvVHlwZSAvT3V0bGluZXMgL0ZpcnN0IDExIDAgUiAvTGFzdCAxMSAwIFIgL0NvdW50IDEgPj4KZW5kb2JqCjExIDAgb2JqCjw8IC9UaXRsZSAoR2FyZGVuKSAvUGFyZW50IDEwIDAgUiAvRGVzdCBbNiAwIFIgL1hZWiAwIDc5MiAwXSA+PgplbmRvYmoKeHJlZgowIDEyCjAwMDAwMDAwMDAgNjU1MzUgZiAKMDAwMDAwMDAwOSAwMDAwMCBuIAowMDAwMDAwMTYyIDAwMDAwIG4gCjAwMDAwMDAyMjUgMDAwMDAgbiAKMDAwMDAwMDM3MyAwMDAwMCBuIAowMDAwMDAwNTAzIDAwMDAwIG4gCjAwMDAwMDA1NzMgMDAwMDAgbiAKMDAwMDAwMDY5OSAwMDAwMCBuIAowMDAwMDAwODMzIDAwMDAwIG4gCjAwMDAwMDA5OTcgMDAwMDAgbiAKMDAwMDAwMTEwMyAwMDAwMCBuIAowMDAwMDAxMTc3IDAwMDAwIG4gCnRyYWlsZXIKPDwgL1NpemUgMTIgL1Jvb3QgMSAwIFIgPj4Kc3RhcnR4cmVmCjEyNTcKJSVFT0YK";

const tool = (page: Page, id: string) => page.locator("#subject_" + id).click();

const commentMenu = async (page: Page, text: string) => {
  await page.getByText(text, { exact: true }).hover();
  await page.locator("#subject_commantPanel .e-pv-more-options-button:visible").first().click({ button: "right" });
};

const drag = async (page: Page, from: { x: number; y: number }, to: { x: number; y: number }) => {
  await page.mouse.move(from.x, from.y);
  await page.mouse.down();
  await page.mouse.move(to.x, to.y, { steps: 6 });
  await page.mouse.up();
};

const selected: Gesture = async (page) => {
  await page.mouse.move(352, 156);
  await page.mouse.down();
  await page.mouse.move(520, 156, { steps: 6 });
  await page.mouse.up();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-pdfviewer", name: "PdfViewer", global: "ej.pdfviewer.PdfViewer" },
  summary: "A PDF viewer: EJ2's PdfViewer, a PDF document a person reads, searches, fills in and marks up.",
  generic: null,
  html: "<div id=\"subject\" style=\"height:640px\"></div>",
  resources: { url: "http://probe.test/pdfium", folder: "@syncfusion/ej2-pdfviewer/dist/ej2-pdfviewer-lib" },
  inject: ["pdfviewer.Toolbar", "pdfviewer.Magnification", "pdfviewer.Navigation", "pdfviewer.LinkAnnotation", "pdfviewer.ThumbnailView", "pdfviewer.BookmarkView", "pdfviewer.TextSelection", "pdfviewer.TextSearch", "pdfviewer.Print", "pdfviewer.Annotation", "pdfviewer.FormFields", "pdfviewer.FormDesigner", "pdfviewer.PageOrganizer"],
  options: { documentPath: carePlan, resourceUrl: "http://probe.test/pdfium", height: "640px", hyperlinkOpenState: "NewTab", pageOrganizerSettings: { showImageZoomingSlider: true }, commandManager: { keyboardCommand: [{ name: "markReviewed", gesture: { pdfKeys: 77, modifierKeys: 5 } }] } },
  unraisable: {
    exportFailed: "EJ2 raises exportFailed when the exported annotations come back empty or unparsable (pdfviewer-base.js:12709, :12744, :12773, :12787) or a serviceUrl request fails (:12535, :12538); a standalone viewer's pdfium exports every annotation updateExportItem (:14168) finds, and with none exportAnnotations (:12455) exports nothing",
  },
  gestures: {
    pageMouseover: (page) => page.mouse.move(700, 420),
    pageClick: (page) => page.mouse.click(700, 420),
    textSelectionStart: selected,
    hyperlinkMouseOver: (page) => page.mouse.move(476, 210),
    hyperlinkClick: (page) => page.mouse.click(476, 210),
    formFieldMouseover: (page) => page.mouse.move(500, 306),
    formFieldMouseLeave: (page) => page.mouse.move(700, 450),
    formFieldClick: async (page) => {
      await page.mouse.click(500, 306);
      await page.keyboard.type("500 ml");
    },
    formFieldFocusOut: (page) => page.mouse.click(700, 450),
    customContextMenuBeforeOpen: async (page, probe) => {
      await probe.call("addCustomMenu", [{ text: "Mark reviewed", id: "reviewed" }], false, false);
      await selected(page, probe);
      await page.mouse.click(430, 156, { button: "right" });
    },
    customContextMenuSelect: (page) => page.getByText("Mark reviewed", { exact: true }).click(),
    annotationAdd: async (page) => {
      await tool(page, "annotation");
      await tool(page, "annotation_shapes");
      await tool(page, "shape_rectangle");
      await page.mouse.move(420, 400);
      await page.mouse.down();
      await page.mouse.move(560, 480, { steps: 6 });
      await page.mouse.up();
    },
    annotationMoving: async (page) => {
      await page.mouse.move(490, 440);
      await page.mouse.down();
      await page.mouse.move(520, 470, { steps: 6 });
      await page.mouse.up();
    },
    annotationResize: async (page) => {
      await page.mouse.move(590, 510);
      await page.mouse.down();
      await page.mouse.move(630, 540, { steps: 6 });
      await page.mouse.up();
    },
    annotationPropertiesChange: async (page) => {
      await tool(page, "annotation_stroke");
      await page.locator(".e-popup-open .e-tile").nth(3).click();
    },
    annotationUnSelect: (page) => page.mouse.click(820, 600),
    annotationMouseover: (page) => page.mouse.move(520, 470, { steps: 4 }),
    annotationMouseLeave: (page) => page.mouse.move(820, 600, { steps: 4 }),
    annotationDoubleClick: (page) => page.mouse.dblclick(520, 470),
    exportStart: (_page, probe) => probe.call("exportAnnotation"),
    importStart: (_page, probe) => probe.call("importAnnotation", { pdfAnnotation: {} }),
    commentAdd: async (page) => {
      await page.getByPlaceholder("Add a comment..").first().click();
      await page.keyboard.type("Check her fluids");
      await page.getByRole("button", { name: "Post" }).first().click();
    },
    commentEdit: async (page) => {
      await commentMenu(page, "Check her fluids");
      await page.getByRole("menuitem", { name: "Edit", exact: true }).click();
      await page.keyboard.type(" twice");
      await page.getByRole("button", { name: "Post" }).first().click();
    },
    commentStatusChanged: async (page) => {
      await commentMenu(page, "Check her fluids twice");
      await page.getByText("Set Status", { exact: true }).hover();
      await page.getByText("Accepted", { exact: true }).click();
    },
    commentDelete: async (page) => {
      await commentMenu(page, "Check her fluids twice");
      await page.getByRole("menuitem", { name: "Delete", exact: true }).click();
    },
    beforeAddFreeText: async (page) => {
      await tool(page, "annotation_freeTextEdit");
      await page.mouse.click(700, 330);
      await page.keyboard.type("Fluids checked");
      await page.mouse.click(820, 600);
    },
    addSignature: async (page, probe) => {
      await tool(page, "annotation_signature");
      await page.getByRole("button", { name: "Add Signature", exact: true }).click();
      const pad = await probe.box(page.locator("[id^='subject_signatureCanvas_']").first());
      await page.mouse.move(pad.x + 40, pad.y + 40);
      await page.mouse.down();
      await page.mouse.move(pad.x + 200, pad.y + 220, { steps: 10 });
      await page.mouse.move(pad.x + 360, pad.y + 40, { steps: 10 });
      await page.mouse.move(pad.x + 520, pad.y + 220, { steps: 10 });
      await page.mouse.up();
      await page.getByRole("button", { name: "Create" }).click();
      await page.mouse.move(700, 540, { steps: 4 });
      await page.mouse.click(700, 540);
    },
    signatureUnselect: (page) => page.mouse.click(820, 620),
    signatureSelect: (page) => page.mouse.click(718, 512),
    moveSignature: (page) => drag(page, { x: 701, y: 540 }, { x: 731, y: 560 }),
    resizeSignature: (page) => drag(page, { x: 782, y: 593 }, { x: 812, y: 613 }),
    signaturePropertiesChange: async (page) => {
      await tool(page, "annotation_stroke");
      await page.locator(".e-popup-open .e-tile").nth(3).click();
    },
    removeSignature: (page) => page.keyboard.press("Delete"),
    importFailed: async (page) => {
      await page.locator("#subject_annotations_btn").click({ button: "right" });
      const [chooser] = await Promise.all([page.waitForEvent("filechooser"), page.getByText("Import annotations from JSON file", { exact: true }).click()]);
      await chooser.setFiles({ name: "notes.txt", mimeType: "text/plain", buffer: Buffer.from("Ruth slept well.") });
      await page.getByRole("button", { name: "OK", exact: true }).click();
    },
    formFieldAdd: async (page) => {
      await tool(page, "formdesigner");
      await tool(page, "formdesigner_textbox");
      await page.mouse.click(700, 260);
    },
    formFieldMove: (page) => drag(page, { x: 800, y: 272 }, { x: 800, y: 460 }),
    formFieldResize: (page) => drag(page, { x: 900, y: 460 }, { x: 960, y: 460 }),
    formFieldDoubleClick: async (page) => {
      await page.mouse.dblclick(830, 460);
      await page.getByRole("button", { name: "Cancel" }).click();
    },
    formFieldUnselect: (page) => page.mouse.click(1000, 600),
    formFieldRemove: async (page) => {
      await page.mouse.click(830, 460);
      await page.keyboard.press("Delete");
    },
    keyboardCustomCommands: async (page) => {
      await page.mouse.click(820, 600);
      await page.keyboard.press("Control+Shift+M");
    },
    textSearchStart: async (page) => {
      await tool(page, "search");
      await page.locator("#subject_search_input").fill("Ruth");
      await page.keyboard.press("Enter");
    },
    textSearchComplete: async (page) => {
      await page.keyboard.press("Enter");
      await page.getByRole("button", { name: "OK", exact: true }).click();
    },
    thumbnailClick: async (page) => {
      await tool(page, "thumbnail-view");
      await page.locator("#subject_thumbnail_image_1").click();
    },
    bookmarkClick: async (page) => {
      await tool(page, "bookmark");
      await page.getByText("Garden", { exact: true }).click();
    },
    pageChange: (page) => tool(page, "previousPage"),
    zoomChange: (page) => tool(page, "zoomIn"),
    pageOrganizerZoomChanged: async (page) => {
      await tool(page, "organize-view");
      await tool(page, "page_zoom");
      await page.getByRole("slider").last().press("ArrowRight");
      await page.locator("#subject_organize_window_title").click();
      await page.locator("#subject_page_zoom:focus").waitFor();
    },
    pageOrganizerSaveAs: async (page) => {
      await page.getByRole("button", { name: "Save As" }).click();
      await page.keyboard.press("Escape");
    },
    downloadStart: (page) => tool(page, "download"),
    printStart: (page) => tool(page, "print"),
    toolbarClick: {
      options: { toolbarSettings: { toolbarItems: ["PageNavigationTool", "MagnificationTool", { id: "reviewed", text: "Reviewed", align: "Left" }] } },
      act: (page) => page.getByText("Reviewed", { exact: true }).click(),
    },
    validateFormFields: {
      options: { enableFormFieldsValidation: true },
      act: (page) => page.getByText("Submit Form", { exact: true }).click(),
    },
    ajaxRequestInitiate: {
      options: { serviceUrl: "http://probe.test/pdfservice", documentPath: "care-plan.pdf" },
      act: (_page, probe) => probe.call("load", "care-plan.pdf", null),
    },
    documentUnload: (_page, probe) => probe.call("unload"),
    documentLoadFailed: (_page, probe) => probe.call("load", "data:application/pdf;base64,QUJD", null),
  },
});
