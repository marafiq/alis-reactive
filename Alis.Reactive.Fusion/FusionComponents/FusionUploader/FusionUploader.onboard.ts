import { slice } from "../../Onboarding/slice.ts";
import { heldUpload, type Gesture, type OwnPage } from "../../Onboarding/facts.ts";

const choose: Gesture = (page) => page.locator("#subject").setInputFiles({ name: "care-plan.txt", mimeType: "text/plain", buffer: Buffer.from("Care plan for the morning round") });

const remove: Gesture = async (page, probe) => {
  await choose(page, probe);
  await page.getByTitle("Remove").first().click();
};

const upload: OwnPage = {
  options: { asyncSettings: { saveUrl: "http://probe.test/", removeUrl: "http://probe.test/" } },
  act: async (page, probe) => {
    await choose(page, probe);
    await page.getByRole("button", { name: "Upload", exact: true }).click();
    await probe.seen("actionComplete");
    await page.getByTitle("Remove").first().click();
    await page.locator(".e-upload-file-list").waitFor({ state: "detached" });
  },
};

const chunked: OwnPage = {
  options: { asyncSettings: { saveUrl: "http://probe.test/", chunkSize: 64 } },
  act: async (page, probe) => {
    await page.locator("#subject").setInputFiles({ name: "chart.txt", mimeType: "text/plain", buffer: Buffer.alloc(640, "a") });
    await page.getByRole("button", { name: "Upload", exact: true }).click();
    await probe.seen("actionComplete");
  },
};

const failed: OwnPage = {
  options: { asyncSettings: { saveUrl: "http://probe.test/upload" } },
  act: async (page, probe) => {
    await choose(page, probe);
    await page.getByRole("button", { name: "Upload", exact: true }).click();
    await probe.seen("failure");
  },
};

const paused: OwnPage = {
  options: { asyncSettings: { saveUrl: heldUpload, chunkSize: 64 } },
  act: async (page, probe) => {
    await page.locator("#subject").setInputFiles({ name: "chart.txt", mimeType: "text/plain", buffer: Buffer.alloc(128, "a") });
    await page.getByRole("button", { name: "Upload", exact: true }).click();
    await page.getByTitle("Pause").waitFor();
    await probe.call("pause");
    await probe.seen("pausing");
    await probe.seen("chunkSuccess");
    await probe.call("resume");
    await probe.seen("resuming");
    await probe.seen("success");
  },
};

const unanswered = "and Chromium fires no upload progress for a request the probe page answers itself, as the run shows: success arrives with no progress";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "Uploader", global: "ej.inputs.Uploader" },
  summary: "A file uploader: EJ2's Uploader, which lists the files a person chose, sent with its request container and not uploaded on its own.",
  generic: null,
  html: "<input id=\"subject\" type=\"file\" name=\"documents\" />",
  options: { autoUpload: false, multiple: true },
  handPart: "FusionUploader.Input.cs",
  files: ["rawFile"],
  gestures: {
    selected: choose,
    rendering: choose,
    fileListRendering: choose,
    beforeRemove: remove,
    removing: remove,
    clearing: async (page, probe) => {
      await choose(page, probe);
      await page.getByRole("button", { name: "Clear" }).click();
    },
    beforeUpload: upload,
    uploading: upload,
    success: upload,
    change: upload,
    actionComplete: upload,
    failure: failed,
    chunkUploading: chunked,
    chunkSuccess: chunked,
    chunkFailure: {
      options: { asyncSettings: { saveUrl: "http://probe.test/upload", chunkSize: 64 } },
      act: async (page, probe) => {
        await page.locator("#subject").setInputFiles({ name: "chart.txt", mimeType: "text/plain", buffer: Buffer.alloc(640, "a") });
        await page.getByRole("button", { name: "Upload", exact: true }).click();
        await probe.seen("chunkFailure");
      },
    },
    pausing: paused,
    resuming: paused,
  },
  hand: { filesChanged: "FusionUploader.Input.cs declares FilesChanged, the event the slice's own code raises once EJ2's list holds the files chosen or removed" },
  unraisable: {
    filesChanged: "the slice's own code, fusion-uploader.ts, gives the uploader this property on alis:mount and raises it once EJ2's list holds the files chosen or removed, and the probe page builds the uploader without that code",
    progress: "EJ2 raises it in uploadInProgress, the handler of the upload request's progress event, " + unanswered,
    canceling: "EJ2 raises it in cancelUploadingFile and chunkUploadComplete for a file the abort icon or cancel() marked canceled, and both reach only a file uploadInProgress or chunkUploadInProgress marked in progress, " + unanswered,
  },
});
