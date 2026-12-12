import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-charts", name: "Smithchart", global: "ej.charts.Smithchart" },
  summary: "A Smith chart: EJ2's Smithchart, impedance points drawn on resistance and reactance circles that a person hovers.",
  generic: null,
  inject: ["charts.SmithchartLegend", "charts.TooltipRender"],
  html: "<div id=\"subject\"></div>",
  options: {
    width: "600px",
    height: "400px",
    title: { text: "Impedance", subtitle: { text: "Load" } },
    series: [{ points: [{ resistance: 0, reactance: 0.05 }, { resistance: 0.3, reactance: 0.1 }, { resistance: 0.5, reactance: 0.2 }, { resistance: 1, reactance: 0.4 }], name: "Transmission", marker: { visible: true, dataLabel: { visible: true } }, tooltip: { visible: true } }],
    legendSettings: { visible: true },
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    tooltipRender: (page) => page.locator("#subject_Series0_Points1_Marker1").hover(),
    beforePrint: (_page, probe) => probe.call("print"),
  },
  unraisable: {
    animationComplete: "SeriesRender.draw raises it only when a series animates, which it does only while EJ2's global animation mode is not Disable (seriesrender.js:184), and the probe page sets that mode to Disable",
  },
});
