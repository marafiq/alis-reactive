import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const ask: Gesture = async (page) => {
  await page.locator(".e-assist-textarea").fill("When is the next dose?");
  await page.getByTitle("Send").click();
};

const attach = (saveUrl: string): OwnPage => ({
  options: { enableAttachments: true, attachmentSettings: { saveUrl, removeUrl: saveUrl } },
  act: async (page, probe) => {
    const chooser = page.waitForEvent("filechooser");
    await page.locator(".e-assist-attachment-icon").click();
    await (await chooser).setFiles({ name: "dose-chart.txt", mimeType: "text/plain", buffer: Buffer.from("Dose chart") });
    await probe.seen(saveUrl === "http://probe.test/" ? "attachmentUploadSuccess" : "attachmentUploadFailure");
    await page.getByRole("button", { name: "Clear file" }).click();
  },
});

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-interactive-chat", name: "AIAssistView", global: "ej.interactivechat.AIAssistView" },
  summary: "An AI assist view: EJ2's AIAssistView, a conversation of prompts and the responses the app gives them.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { promptPlaceholder: "Ask about a dose", promptSuggestions: ["When is the next dose?", "Which ward holds the chart?"] },
  gestures: {
    promptChanged: (page) => page.locator(".e-assist-textarea").pressSequentially("Dose"),
    promptRequest: ask,
    stopRespondingClick: (page) => page.locator(".e-assist-stop").click(),
    promptItemTemplate: ask,
    responseItemTemplate: (_page, probe) => probe.call("addPromptResponse", "Give 5 mg at noon."),
    beforeAttachmentUpload: attach("http://probe.test/"),
    attachmentUploadSuccess: attach("http://probe.test/"),
    attachmentRemoved: attach("http://probe.test/"),
    attachmentUploadFailure: attach("http://probe.test/upload"),
  },
});
