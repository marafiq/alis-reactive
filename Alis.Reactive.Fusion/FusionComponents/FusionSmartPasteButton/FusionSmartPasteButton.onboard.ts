import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-buttons", name: "SmartPasteButton", global: "ej.buttons.SmartPasteButton" },
  summary: "A smart paste button: EJ2's SmartPasteButton, which fills its form's fields from the text a person copied, as the app's endpoint reads it.",
  generic: null,
  html: "<form><label for=\"resident\">Resident</label><input id=\"resident\" name=\"resident\" /><button id=\"subject\" type=\"button\">Smart paste</button></form>",
  options: { content: "Smart paste", isPrimary: true },
  gestures: {},
});
