export default {
  root: { module: "@syncfusion/ej2-inputs", name: "NumericTextBox", global: "ej.inputs.NumericTextBox" },
  summary: "A numeric text box: EJ2's NumericTextBox, a number a person types or steps with the spin buttons.",
  generic: "TValue",
  input: { value: "value", committedBy: "change" },
  valueTyped: ["min", "max", "step"],
  takesNull: ["prependTemplate", "appendTemplate", "width"],
  html: "<input id=\"subject\" />",
  options: { value: 4, min: 0, max: 10, step: 1, placeholder: "Count", floatLabelType: "Auto", showClearButton: true },
  gestures: {
    focus: (page) => page.locator("#subject").click(),
    change: (page) => page.locator(".e-spin-up").click(),
    blur: async (page) => {
      await page.locator("#subject").click();
      await page.mouse.click(600, 400);
    },
    destroyed: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].destroy()),
  },
};
