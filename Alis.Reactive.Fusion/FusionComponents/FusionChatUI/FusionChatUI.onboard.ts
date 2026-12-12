import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const write: Gesture = (page) => page.locator(".e-chat-textarea").pressSequentially("She ate well");

const send: Gesture = async (page, probe) => {
  await write(page, probe);
  await page.locator(".e-chat-send").click();
};

const rendered = (name: string): Gesture => (_page, probe) => probe.seen(name);

const upload = async (page: Parameters<Gesture>[0]): Promise<void> => {
  const chooser = page.waitForEvent("filechooser");
  await page.locator(".e-chat-attachment-icon").click();
  await (await chooser).setFiles({ name: "care-plan.txt", mimeType: "text/plain", buffer: Buffer.from("Care plan") });
};

const attach = (saveUrl: string, act: Gesture): OwnPage => ({
  options: { enableAttachments: true, attachmentSettings: { saveUrl, removeUrl: saveUrl } },
  act,
});

const uploaded = attach("http://probe.test/", async (page, probe) => {
  await upload(page);
  await probe.seen("attachmentUploadSuccess");
  await page.getByRole("button", { name: "Clear file" }).click();
});

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-interactive-chat", name: "ChatUI", global: "ej.interactivechat.ChatUI" },
  summary: "A chat: EJ2's ChatUI, a conversation of messages a person reads and sends.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: {
    user: { id: "nurse", user: "Nurse Ada" },
    headerText: "Family messages",
    showTimeBreak: true,
    suggestions: ["She slept well", "Call me back"],
    typingUsers: [{ id: "family", user: "Ruth Ellis" }],
    mentionUsers: [{ id: "family", user: "Ruth Ellis" }],
    messages: [{ author: { id: "family", user: "Ruth Ellis" }, text: "How is Mum today?", timeStamp: "2026-03-04T09:00:00" }],
  },
  gestures: {
    userTyping: write,
    messageSend: send,
    mentionSelect: async (page) => {
      await page.locator(".e-chat-textarea").pressSequentially("@Ru");
      await page.getByRole("option", { name: "Ruth Ellis" }).click();
    },
    suggestionTemplate: rendered("suggestionTemplate"),
    footerTemplate: rendered("footerTemplate"),
    messageTemplate: rendered("messageTemplate"),
    timeBreakTemplate: rendered("timeBreakTemplate"),
    typingUsersTemplate: rendered("typingUsersTemplate"),
    emptyChatTemplate: { options: { messages: [] }, act: rendered("emptyChatTemplate") },
    beforeAttachmentUpload: uploaded,
    attachmentUploadSuccess: uploaded,
    attachmentRemoved: uploaded,
    attachmentUploadFailure: attach("http://probe.test/upload", async (page, probe) => {
      await upload(page);
      await probe.seen("attachmentUploadFailure");
    }),
  },
});
