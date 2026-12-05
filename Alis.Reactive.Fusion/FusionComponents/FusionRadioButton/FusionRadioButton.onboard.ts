import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-buttons", name: "RadioButton", global: "ej.buttons.RadioButton" },
  summary: "A radio button: EJ2's RadioButton, one choice of a group whose buttons share a name.",
  generic: null,
  html: "<input id=\"subject\" type=\"radio\" />",
  options: { label: "Morning round", name: "round", value: "morning", checked: false },
  gestures: {
    change: (page) => page.getByText("Morning round").click(),
  },
});
