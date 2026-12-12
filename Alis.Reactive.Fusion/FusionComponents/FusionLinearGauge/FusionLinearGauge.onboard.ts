import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-lineargauge", name: "LinearGauge", global: "ej.lineargauge.LinearGauge" },
  summary: "A linear gauge: EJ2's LinearGauge, a value shown by a pointer along a straight scale that a person hovers and drags.",
  generic: null,
  inject: ["lineargauge.Annotations", "lineargauge.GaugeTooltip", "lineargauge.Print"],
  html: "<div id=\"subject\"></div>",
  options: {
    width: "400px",
    height: "300px",
    orientation: "Horizontal",
    allowPrint: true,
    axes: [{ minimum: 0, maximum: 100, pointers: [{ value: 40, enableDrag: true, animationDuration: 500 }] }],
    annotations: [{ content: "<div>40</div>", axisValue: 40, y: -30, zIndex: "1" }],
    tooltip: { enable: true },
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    tooltipRender: (page) => page.locator("#subject_AxisIndex_0_MarkerPointer_0").hover(),
    valueChange: async (page, probe) => {
      const pointer = await probe.box(page.locator("#subject_AxisIndex_0_MarkerPointer_0"));
      await page.mouse.move(pointer.x + pointer.width / 2, pointer.y + pointer.height / 2);
      await page.mouse.down();
      await page.mouse.move(pointer.x + pointer.width / 2 + 60, pointer.y + pointer.height / 2, { steps: 8 });
      await page.mouse.up();
    },
    gaugeMouseLeave: (page) => page.mouse.move(1100, 650),
    beforePrint: (_page, probe) => probe.call("print"),
    resized: (page) => page.setViewportSize({ width: 1000, height: 700 }),
  },
});
