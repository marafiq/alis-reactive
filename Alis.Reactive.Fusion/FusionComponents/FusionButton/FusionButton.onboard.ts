import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-buttons", name: "Button", global: "ej.buttons.Button" },
  summary: "A button: EJ2's Button, a press that starts an action, with text, an icon or both.",
  generic: null,
  html: "<button id=\"subject\">Save</button>",
  options: { content: "Save", iconCss: "e-icons e-save", isPrimary: true },
  gestures: {},
});
