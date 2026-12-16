import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-charts", name: "Sparkline", global: "ej.charts.Sparkline" },
  summary: "A sparkline: EJ2's Sparkline, a small line, area or column trend that a person hovers for its values.",
  generic: null,
  inject: ["charts.SparklineTooltip"],
  html: "<div id=\"subject\"></div>",
  options: {
    width: "300px",
    height: "80px",
    dataSource: [{ ward: "North", taken: 1200 }, { ward: "South", taken: 1700 }, { ward: "East", taken: 900 }],
    xName: "ward",
    yName: "taken",
    valueType: "Category",
    type: "Column",
    tooltipSettings: { visible: true },
    markerSettings: { visible: ["All"] },
    dataLabelSettings: { visible: ["All"] },
    axisSettings: { lineSettings: { visible: true } },
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    tooltipInitialize: (page) => page.locator("#subject_sparkline_column_1").hover(),
    pointRegionMouseClick: (page) => page.locator("#subject_sparkline_column_1").click(),
    resize: (page) => page.setViewportSize({ width: 1000, height: 700 }),
  },
});
