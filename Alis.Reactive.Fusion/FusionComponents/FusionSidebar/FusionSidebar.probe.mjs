export default {
  root: { module: "@syncfusion/ej2-navigations", name: "Sidebar", global: "ej.navigations.Sidebar" },
  summary: "A sidebar: EJ2's Sidebar, a panel that slides in beside the page and out again.",
  generic: null,
  html: "<aside id=\"subject\">Resident menu</aside>",
  options: { type: "Over", isOpen: false, width: "240px" },
  gestures: {
    open: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].show()),
    change: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].toggle()),
    close: async (page) => {
      await page.evaluate(() => document.getElementById("subject").ej2_instances[0].show());
      await page.evaluate(() => document.getElementById("subject").ej2_instances[0].hide());
    },
    destroyed: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].destroy()),
  },
};
