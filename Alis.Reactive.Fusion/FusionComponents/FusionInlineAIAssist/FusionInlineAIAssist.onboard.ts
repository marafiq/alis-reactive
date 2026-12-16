import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

const open: Gesture = (_page, probe) => probe.call("showPopup");

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-interactive-chat", name: "InlineAIAssist", global: "ej.interactivechat.InlineAIAssist" },
  summary: "An inline AI assist: EJ2's InlineAIAssist, a popup beside a passage of text a person asks an AI to rewrite.",
  generic: null,
  html: "<p id=\"note\">Ruth ate her breakfast.</p><div id=\"subject\"></div>",
  options: { relateTo: "#note", placeholder: "Ask to rewrite the note" },
  gestures: {
    open,
    promptRequest: async (page, probe) => {
      await open(page, probe);
      await page.locator(".e-assist-textarea").pressSequentially("Make it formal");
      await page.keyboard.press("Enter");
    },
    close: async (page, probe) => {
      await open(page, probe);
      await page.mouse.click(600, 500);
    },
    editorTemplate: open,
    responseTemplate: async (page, probe) => {
      await open(page, probe);
      await probe.call("executePrompt", "Make it formal");
      await probe.call("addResponse", "Ruth ate all of her breakfast.");
    },
  },
});
