export default {
  root: { module: "@syncfusion/ej2-navigations", name: "Toolbar", global: "ej.navigations.Toolbar" },
  summary: "A toolbar: EJ2's Toolbar, a row of commands a person presses.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { items: [{ text: "Save", id: "save" }, { type: "Separator" }, { text: "Print", id: "print" }] },
  gestures: {
    clicked: (page) => page.getByRole("button", { name: "Save" }).click(),
    keyDown: async (page) => {
      await page.getByRole("button", { name: "Save" }).focus();
      await page.keyboard.press("ArrowRight");
    },
    destroyed: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].destroy()),
  },
};
