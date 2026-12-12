import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-buttons", name: "CheckBox", global: "ej.buttons.CheckBox" },
  summary: "A check box: EJ2's CheckBox, one choice a person ticks or clears.",
  generic: null,
  input: { value: "checked", committedBy: "change" },
  html: "<input id=\"subject\" type=\"checkbox\" />",
  options: { label: "Consent", checked: false },
  gestures: {
    change: (page) => page.getByText("Consent").click(),
  },
});
