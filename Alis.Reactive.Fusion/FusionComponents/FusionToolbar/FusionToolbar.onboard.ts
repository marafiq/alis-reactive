import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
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
    destroyed: (_page, probe) => probe.call("destroy"),
  },
  unraisable: {
    beforeCreate: "Toolbar.preRender raises it before the toolbar renders (toolbar.js:233), and a page listens once the toolbar is built",
  },
});
