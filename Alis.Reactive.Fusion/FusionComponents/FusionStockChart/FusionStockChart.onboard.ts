import type { Gesture } from "../../Onboarding/facts.ts";
import { slice } from "../../Onboarding/slice.ts";

const readings = [
  { day: new Date(2026, 0, 5), low: 90, high: 140, open: 120, close: 110 },
  { day: new Date(2026, 0, 6), low: 95, high: 150, open: 110, close: 135 },
  { day: new Date(2026, 0, 7), low: 100, high: 160, open: 135, close: 150 },
  { day: new Date(2026, 0, 8), low: 98, high: 155, open: 150, close: 125 },
  { day: new Date(2026, 0, 9), low: 92, high: 145, open: 125, close: 118 },
  { day: new Date(2026, 0, 12), low: 96, high: 150, open: 118, close: 140 },
];

const marker = (index: number) => "#subject_stockChart_chart_Series_0_Point_" + String(index) + "_Symbol";

const point = (index: number): Gesture => (page) => page.locator(marker(index)).hover();

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-charts", name: "StockChart", global: "ej.charts.StockChart" },
  summary: "A stock chart: EJ2's StockChart, a series of readings over days that a person hovers, zooms and narrows to a period.",
  generic: null,
  inject: ["charts.DateTime", "charts.LineSeries", "charts.Tooltip", "charts.Crosshair", "charts.RangeTooltip", "charts.StockLegend", "charts.Export", "charts.Zoom"],
  html: "<div id=\"subject\"></div>",
  options: {
    title: "Blood sugar",
    width: "800px",
    height: "500px",
    primaryXAxis: { valueType: "DateTime", crosshairTooltip: { enable: true } },
    enablePeriodSelector: false,
    series: [{ type: "Line", dataSource: readings, xName: "day", yName: "close", name: "Morning", marker: { visible: true } }],
    tooltip: { enable: true, shared: false },
    crosshair: { enable: true },
    legendSettings: { visible: true },
    zoomSettings: { enableMouseWheelZooming: true },
    stockEvents: [{ date: new Date(2026, 0, 9), text: "I", description: "Insulin given" }],
  },
  unraisable: {
    noDataTemplate: "StockChart calls it with no argument (@syncfusion/ej2-charts/src/stock-chart/stock-chart.js:273) and hands its answer to createTemplate (:301) as the markup getTemplateFunction compiles (src/common/utils/helper.js:1759), and the probe answers a template with HTML, so no probe page sets it",
    stockChartMouseLeave: "EJ2's StockChart raises stockChartMouseLeave from no line: stockChartOnMouseLeaveEvent (@syncfusion/ej2-charts/src/stock-chart/stock-chart.js:854) holds its trigger commented out (:856), and no other line names it",
  },
  gestures: {
    tooltipRender: point(2),
    pointMove: point(3),
    pointClick: async (page, probe) => {
      const box = await probe.box(page.locator(marker(1)));
      await page.mouse.click(box.x + box.width / 2, box.y + box.height / 2);
    },
    onZooming: async (page) => {
      await page.mouse.move(400, 220);
      await page.mouse.wheel(0, -240);
    },
    rangeChange: async (page) => {
      await page.mouse.move(797, 447);
      await page.mouse.down();
      await page.mouse.move(620, 447, { steps: 8 });
      await page.mouse.up();
    },
    load: (_page, probe) => probe.call("refresh"),
    legendClick: (page) => page.locator("#subject_chart_legend_text_0").click(),
    beforeExport: {
      options: { enablePeriodSelector: true, exportType: ["CSV"] },
      act: async (page) => {
        await page.getByText("Export", { exact: true }).click();
        await page.getByText("CSV", { exact: true }).click();
      },
    },
    selectorRender: {
      options: { enablePeriodSelector: true, periods: [{ intervalType: "Days", interval: 3, text: "3D" }, { text: "All", selected: true }] },
      act: (_page, probe) => probe.call("refresh"),
    },
  },
});
