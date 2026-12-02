export default {
  root: { module: "@syncfusion/ej2-inputs", name: "TextArea", global: "ej.inputs.TextArea" },
  summary: "A text area: EJ2's TextArea, several lines of text a person types.",
  generic: null,
  input: { value: "value", committedBy: "change" },
  html: "<textarea id=\"subject\"></textarea>",
  options: { value: "Ada", placeholder: "Note", floatLabelType: "Auto", showClearButton: true },
  gestures: {
    focus: (page) => page.locator("#subject").click(),
    input: (page) => page.locator("#subject").pressSequentially("x"),
    change: async (page) => {
      await page.locator("#subject").fill("Grace");
      await page.mouse.click(600, 400);
    },
    blur: async (page) => { await page.locator("#subject").click(); await page.mouse.click(600, 400); },
    destroyed: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].destroy()),
  },
};
