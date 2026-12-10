import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-circulargauge", name: "CircularGauge", global: "ej.circulargauge.CircularGauge" },
  summary: "A circular gauge: EJ2's CircularGauge, a value shown by a needle on a round scale that a person hovers and drags.",
  generic: null,
  inject: ["circulargauge.Annotations", "circulargauge.GaugeTooltip", "circulargauge.Legend", "circulargauge.Print"],
  html: "<div id=\"subject\"></div>",
  options: {
    width: "400px",
    height: "400px",
    enablePointerDrag: true,
    allowPrint: true,
    axes: [{ minimum: 0, maximum: 100, pointers: [{ value: 40 }], ranges: [{ start: 0, end: 50 }, { start: 50, end: 100 }], annotations: [{ content: "<div>40</div>", angle: 180, radius: "40%" }] }],
    tooltip: { enable: true },
    legendSettings: { visible: true },
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    tooltipRender: (page) => page.locator("#subject_Axis_0_Pointer_NeedleRect_0").hover(),
    dragEnd: async (page, probe) => {
      const needle = await probe.box(page.locator("#subject_Axis_0_Pointer_NeedleRect_0"));
      await page.mouse.move(needle.x + needle.width / 2, needle.y + needle.height / 2);
      await page.mouse.down();
      await page.mouse.move(needle.x + needle.width / 2 + 60, needle.y + needle.height / 2 - 60, { steps: 8 });
      await page.mouse.up();
    },
    gaugeMouseLeave: (page) => page.mouse.move(1100, 650),
    beforePrint: (_page, probe) => probe.call("print"),
    resized: (page) => page.setViewportSize({ width: 1000, height: 700 }),
  },
});
