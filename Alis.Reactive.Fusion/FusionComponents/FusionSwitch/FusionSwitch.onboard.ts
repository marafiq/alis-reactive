import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-buttons", name: "Switch", global: "ej.buttons.Switch" },
  summary: "A switch: EJ2's Switch, an on or off choice a person toggles.",
  generic: null,
  input: { value: "checked", committedBy: "change" },
  html: "<input id=\"subject\" type=\"checkbox\" />",
  options: { checked: false },
  gestures: {
    change: (page) => page.locator(".e-switch-wrapper").click(),
  },
});
