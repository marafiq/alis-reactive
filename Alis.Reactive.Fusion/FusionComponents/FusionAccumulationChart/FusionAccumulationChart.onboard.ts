import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-charts", name: "AccumulationChart", global: "ej.charts.AccumulationChart" },
  summary: "An accumulation chart: EJ2's AccumulationChart, a pie of shares that a person hovers, clicks and selects.",
  generic: null,
  inject: ["charts.PieSeries", "charts.AccumulationLegend", "charts.AccumulationDataLabel", "charts.AccumulationTooltip", "charts.AccumulationSelection", "charts.AccumulationAnnotation", "charts.Export"],
  html: "<div id=\"subject\"></div>",
  options: {
    title: "Meals eaten",
    width: "600px",
    height: "400px",
    series: [{ type: "Pie", dataSource: [{ meal: "Breakfast", share: 40 }, { meal: "Lunch", share: 35 }, { meal: "Supper", share: 25 }], xName: "meal", yName: "share", name: "Meals", dataLabel: { visible: true, name: "meal", position: "Outside" } }],
    tooltip: { enable: true },
    legendSettings: { visible: true },
    selectionMode: "Point",
    annotations: [{ content: "<div>Week</div>", x: "Lunch", y: 35, coordinateUnits: "Point" }],
  },
  unraisable: {
    noDataTemplate: "AccumulationChart calls it with no argument (@syncfusion/ej2-charts/src/accumulation-chart/accumulation.js:1147) and hands its answer to createTemplate (:1189) as the markup getTemplateFunction compiles (src/common/utils/helper.js:1759), and the probe answers a template with HTML, so no probe page sets it",
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    tooltipRender: (page) => page.locator("#subject_Series_0_Point_1").hover(),
    pointMove: (page) => page.locator("#subject_Series_0_Point_2").hover(),
    selectionComplete: (page) => page.locator("#subject_Series_0_Point_1").click(),
    pointClick: (page) => page.locator("#subject_Series_0_Point_0").click(),
    chartDoubleClick: (page) => page.locator("#subject_Series_0_Point_2").dblclick(),
    chartMouseLeave: (page) => page.mouse.move(1100, 650),
    legendClick: async (page) => {
      await page.locator("#subject_chart_legend_text_0").click();
      await page.locator("#subject_chart_legend_text_0").click();
    },
    beforeExport: (_page, probe) => probe.call("export", "PNG", "meals"),
    afterExport: (_page, probe) => probe.call("export", "PNG", "meals"),
    beforePrint: (_page, probe) => probe.call("print"),
    resized: (page) => page.setViewportSize({ width: 1000, height: 700 }),
  },
});
