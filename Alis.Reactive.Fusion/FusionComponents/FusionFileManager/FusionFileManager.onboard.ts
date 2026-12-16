import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const picture = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAKAAAAB4CAIAAAD6wG44AAABHUlEQVR42u3RgRAAQAgAsHCCCOwRI4kjj293M1jk61Om65QQLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYMGCBQsWLFiwYME/W4YdikXIKYRBAAAAAElFTkSuQmCC";

const day = "2026-03-04T09:00:00";

const records = [
  { id: "0", name: "Records", isFile: false, hasChild: true, parentId: null, filterPath: "", type: "", size: 0, dateModified: day, dateCreated: day },
  { id: "1", name: "Care plans", isFile: false, hasChild: false, parentId: "0", filterPath: "\\", type: "", size: 0, dateModified: day, dateCreated: day },
  { id: "2", name: "Ruth.txt", isFile: true, hasChild: false, parentId: "0", filterPath: "\\", type: ".txt", size: 120, dateModified: day, dateCreated: day },
  { id: "3", name: "Ward.png", isFile: true, hasChild: false, parentId: "1", filterPath: "\\Care plans\\", type: ".png", size: 478, dateModified: day, dateCreated: day, imageUrl: picture },
];

const icons = (page: Parameters<Gesture>[0]) => page.locator("#subject_largeicons");

const note: Gesture = (page) => icons(page).getByText("Ruth.txt").click();

const own = (act: Gesture, options: Readonly<Record<string, unknown>> = {}): OwnPage => ({ options, act });

const opened = own((page) => icons(page).getByText("Care plans").dblclick());

const folder = own(async (page) => {
  await page.getByRole("button", { name: "New folder" }).click();
  await page.getByRole("dialog").locator("input").fill("Visits");
  await page.getByRole("button", { name: "Create" }).click();
});

const renamed = own(async (page, probe) => {
  await note(page, probe);
  await page.getByRole("button", { name: "Rename" }).click();
  await page.getByRole("dialog").locator("input").fill("Ruth notes.txt");
  await page.getByRole("button", { name: "Save" }).click();
});

const deleted = own(async (page, probe) => {
  await note(page, probe);
  await page.getByRole("button", { name: "Delete" }).click();
  await page.getByRole("button", { name: "Yes" }).click();
});

const menu = own(async (page) => {
  await icons(page).getByText("Ruth.txt").click({ button: "right" });
  await page.getByRole("menuitem", { name: "Open" }).click();
});

const moved = own(async (page, probe) => {
  await note(page, probe);
  await page.getByRole("button", { name: "Cut" }).click();
  await icons(page).getByText("Care plans").dblclick();
  await page.getByRole("button", { name: "Paste" }).click();
});

const dragged = own(async (page, probe) => {
  const from = await probe.box(icons(page).getByText("Ruth.txt"));
  const to = await probe.box(icons(page).getByText("Care plans"));
  await page.mouse.move(from.x + 10, from.y + 5);
  await page.mouse.down();
  await page.mouse.move(from.x + 20, from.y + 15, { steps: 3 });
  await page.mouse.move(to.x + 10, to.y + 5, { steps: 10 });
  await page.mouse.up();
}, { allowDragAndDrop: true });

const popup = folder;

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-filemanager", name: "FileManager", global: "ej.filemanager.FileManager" },
  summary: "A file manager: EJ2's FileManager, folders and files a person opens, uploads, renames, moves and deletes.",
  generic: null,
  inject: ["filemanager.DetailsView", "filemanager.NavigationPane", "filemanager.Toolbar"],
  html: "<div id=\"subject\"></div>",
  options: { height: "420px", fileSystemData: records },
  gestures: {
    fileSelect: note,
    fileSelection: note,
    fileOpen: opened,
    beforeImageLoad: opened,
    beforeSend: opened,
    success: opened,
    fileLoad: opened,
    toolbarClick: popup,
    beforePopupOpen: popup,
    popupOpen: popup,
    beforePopupClose: popup,
    popupClose: popup,
    beforeFolderCreate: folder,
    folderCreate: folder,
    beforeRename: renamed,
    rename: renamed,
    beforeDelete: deleted,
    delete: deleted,
    search: own((page) => page.getByPlaceholder("Search Records").pressSequentially("Ruth")),
    menuOpen: menu,
    menuClick: menu,
    menuClose: menu,
    beforeMove: moved,
    move: moved,
    fileDragStart: dragged,
    fileDragging: dragged,
    fileDragStop: dragged,
    fileDropped: dragged,
    uploadListCreate: own(async (page) => {
      const chooser = page.waitForEvent("filechooser");
      await page.getByRole("button", { name: "Upload" }).click();
      await (await chooser).setFiles({ name: "visit.txt", mimeType: "text/plain", buffer: Buffer.from("Visit") });
    }, { ajaxSettings: { uploadUrl: "http://probe.test/" } }),
    failure: own(async (page, probe) => {
    await note(page, probe);
    await page.getByRole("button", { name: "Rename" }).click();
    await page.getByRole("dialog").locator("input").fill("Care plans");
    await page.getByRole("button", { name: "Save" }).click();
    await page.getByRole("button", { name: "Yes" }).click();
  }),
    toolbarCreate: (_page, probe) => probe.call("setProperties", { toolbarSettings: { items: ["NewFolder", "Upload", "Delete", "Download", "Rename"] } }),
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    beforeDownload: "FileManager raises it and then submits a form through the page (operations.js:1248, :1261), which navigates the probe page away and loses the record of the call, as a run of the Download button shows",
  },
});
