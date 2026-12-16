import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-inputs", name: "SmartTextArea", global: "ej.inputs.SmartTextArea" },
  summary: "A smart text area: EJ2's SmartTextArea, a text area that suggests how to go on with the text a person types, as the app's endpoint writes the suggestion.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  html: "<textarea id=\"subject\"></textarea>",
  options: { value: "Slept well", placeholder: "Round note", userRole: "A nurse writing a ward round note", UserPhrases: ["Observations stable"], showSuggestionOnPopup: "Disable", rows: 4 },
  gestures: {
    focus: (page) => page.locator("#subject").click(),
    input: (page) => page.locator("#subject").pressSequentially("x"),
    change: async (page) => {
      await page.locator("#subject").fill("Ate breakfast");
      await page.mouse.click(600, 400);
    },
    blur: async (page) => {
      await page.locator("#subject").click();
      await page.mouse.click(600, 400);
    },
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    beforeSuggestionInsert: "EJ2 raises it in requestSuggestionAsync only once aiSuggestionHandler, a function the page's code sets, answers a suggestion, and the probe page's options carry data alone with every request but the page's own shut",
    afterSuggestionInsert: "EJ2 raises it in InlineSuggestion.accept and ContextSuggestion.accept, once a person takes a suggestion requestSuggestionAsync showed, and none shows while no aiSuggestionHandler answers",
  },
});
