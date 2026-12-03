import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-charts", name: "BulletChart", global: "ej.charts.BulletChart" },
  summary: "A bullet chart: EJ2's BulletChart, which draws each item's value against its target.",
  generic: null,
  inject: ["charts.BulletTooltip", "charts.BulletChartLegend"],
  html: "<div id=\"subject\"></div>",
  options: {
    title: "Fluid intake",
    dataSource: [{ ward: "North", taken: 1200, target: 1500 }, { ward: "South", taken: 1700, target: 1500 }],
    valueField: "taken",
    targetField: "target",
    categoryField: "ward",
    minimum: 0,
    maximum: 2000,
    interval: 500,
    height: "300px",
    width: "500px",
    tooltip: { enable: true },
    legendSettings: { visible: true },
    ranges: [{ end: 1000, name: "Low" }, { end: 1500, name: "Fair" }, { end: 2000, name: "Good" }],
  },
  gestures: {
    tooltipRender: (page) => page.locator("#subject_svg_FeatureMeasure_0").hover(),
    bulletChartMouseClick: (page) => page.locator("#subject_svg_FeatureMeasure_1").click(),
    beforePrint: (_page, probe) => probe.call("print"),
  },
});
