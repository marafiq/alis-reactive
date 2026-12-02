export default {
  root: { module: "@syncfusion/ej2-inputs", name: "TextBox", global: "ej.inputs.TextBox" },
  summary: "A text box: EJ2's TextBox, one line or more of text a person types.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  takesNull: ["prependTemplate", "appendTemplate", "width"],
  html: "<input id=\"subject\" />",
  options: { value: "Ada", placeholder: "Name", floatLabelType: "Auto", showClearButton: true },
  gestures: {
    focus: (page) => page.locator("#subject").click(),
    input: (page) => page.locator("#subject").pressSequentially("x"),
    change: async (page) => {
      await page.locator("#subject").fill("Grace");
      await page.mouse.click(600, 400);
    },
    blur: async (page) => {
      await page.locator("#subject").click();
      await page.mouse.click(600, 400);
    },
    destroyed: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].destroy()),
  },
};
