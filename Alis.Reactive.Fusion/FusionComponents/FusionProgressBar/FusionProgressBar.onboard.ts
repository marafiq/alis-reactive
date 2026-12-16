import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-progressbar", name: "ProgressBar", global: "ej.progressbar.ProgressBar" },
  summary: "A progress bar: EJ2's ProgressBar, a bar that fills as a task moves toward its end.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { type: "Linear", value: 40, height: "60", showProgressValue: true, animation: { enable: true, duration: 200, delay: 0 }, tooltip: { enable: true } },
  animated: true,
  gestures: {
    valueChanged: (_page, probe) => probe.call("setProperties", { value: 60 }),
    progressCompleted: (_page, probe) => probe.call("setProperties", { value: 100 }),
    animationComplete: (_page, probe) => probe.call("setProperties", { value: 70 }),
    textRender: (_page, probe) => probe.call("refresh"),
    load: (_page, probe) => probe.call("refresh"),
    loaded: (_page, probe) => probe.call("refresh"),
    mouseMove: (page) => page.locator("#subjectSVG").hover(),
    mouseClick: (page) => page.locator("#subjectSVG").click(),
    mouseDown: (page) => page.locator("#subjectSVG").click(),
    mouseUp: (page) => page.locator("#subjectSVG").click(),
    tooltipRender: (page) => page.locator("#subjectSVG").hover(),
    mouseLeave: async (page) => {
      await page.locator("#subjectSVG").hover();
      await page.mouse.move(0, 0);
    },
  },
});
