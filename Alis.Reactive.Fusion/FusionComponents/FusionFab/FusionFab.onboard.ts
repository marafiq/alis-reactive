import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-buttons", name: "Fab", global: "ej.buttons.Fab" },
  summary: "A floating action button: EJ2's Fab, a button that floats over the page for its main action, which a person presses.",
  generic: null,
  html: "<button id=\"subject\"></button>",
  options: { iconCss: "e-icons e-edit", content: "Edit", position: "BottomRight", isPrimary: true },
  gestures: {},
});
