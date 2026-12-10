import type { Gesture } from "../../Onboarding/facts.ts";
import { slice } from "../../Onboarding/slice.ts";

const area: Gesture = async (page, probe) => {
  const box = await probe.box(page.locator("#subject_ChartAreaBorder"));
  await page.mouse.move(box.x + 20, box.y + 20);
  await page.mouse.down();
  await page.mouse.move(box.x + box.width / 2, box.y + box.height - 20, { steps: 8 });
  await page.mouse.up();
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-charts", name: "Chart", global: "ej.charts.Chart" },
  summary: "A chart: EJ2's Chart, series of values drawn against axes that a person hovers, selects and zooms.",
  generic: null,
  inject: ["charts.ColumnSeries", "charts.Category", "charts.Tooltip", "charts.Legend", "charts.DataLabel", "charts.Selection", "charts.ChartAnnotation", "charts.MultiLevelLabel", "charts.Export"],
  html: "<div id=\"subject\"></div>",
  options: {
    title: "Fluid intake",
    width: "600px",
    height: "400px",
    dataSource: [{ ward: "North", taken: 1200 }, { ward: "South", taken: 1700 }, { ward: "East", taken: 900 }],
    primaryXAxis: { valueType: "Category", multiLevelLabels: [{ categories: [{ start: -0.5, end: 1.5, text: "Wings" }] }] },
    series: [{ type: "Column", xName: "ward", yName: "taken", name: "Taken", marker: { dataLabel: { visible: true } } }],
    tooltip: { enable: true },
    legendSettings: { visible: true },
    selectionMode: "Point",
    annotations: [{ content: "<div>Goal</div>", x: "East", y: 1500, coordinateUnits: "Point" }],
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    tooltipRender: (page) => page.locator("#subject_Series_0_Point_1").hover(),
    selectionComplete: (page) => page.locator("#subject_Series_0_Point_1").click(),
    chartDoubleClick: (page) => page.locator("#subject_Series_0_Point_2").dblclick(),
    chartMouseLeave: (page) => page.mouse.move(1100, 650),
    multiLevelLabelClick: (page) => page.getByText("Wings").click(),
    legendClick: async (page) => {
      await page.locator("#subject_chart_legend_text_0").click();
      await page.locator("#subject_chart_legend_text_0").click();
    },
    beforeExport: (_page, probe) => probe.call("export", "PNG", "intake"),
    beforePrint: (_page, probe) => probe.call("print"),
    resized: (page) => page.setViewportSize({ width: 1000, height: 700 }),
    sharedTooltipRender: {
      options: { tooltip: { enable: true, shared: true } },
      act: (page) => page.locator("#subject_Series_0_Point_1").hover(),
    },
    crosshairLabelRender: {
      options: { crosshair: { enable: true }, primaryXAxis: { valueType: "Category", crosshairTooltip: { enable: true } } },
      inject: ["charts.Crosshair"],
      act: (page) => page.locator("#subject_Series_0_Point_1").hover(),
    },
    zoomComplete: {
      options: { zoomSettings: { enableSelectionZooming: true } },
      inject: ["charts.Zoom"],
      act: area,
    },
    scrollChanged: {
      options: { zoomSettings: { enableSelectionZooming: true, enableScrollbar: true } },
      inject: ["charts.Zoom", "charts.ScrollBar"],
      act: async (page, probe) => {
        await area(page, probe);
        const thumb = await probe.box(page.locator("[id$='scrollBarThumb_primaryXAxis']"));
        await page.mouse.move(thumb.x + thumb.width / 2, thumb.y + thumb.height / 2);
        await page.mouse.down();
        await page.mouse.move(thumb.x + thumb.width / 2 + 60, thumb.y + thumb.height / 2, { steps: 8 });
        await page.mouse.up();
      },
    },
    dragComplete: {
      options: { selectionMode: "DragXY" },
      act: area,
    },
    dragEnd: {
      options: { selectionMode: "None", series: [{ type: "Column", xName: "ward", yName: "taken", name: "Taken", dragSettings: { enable: true } }] },
      inject: ["charts.DataEditing"],
      act: async (page, probe) => {
        const column = await probe.box(page.locator("#subject_Series_0_Point_1"));
        await page.mouse.move(column.x + column.width / 2, column.y + 3);
        await page.mouse.down();
        await page.mouse.move(column.x + column.width / 2, column.y + 43, { steps: 8 });
        await page.mouse.up();
      },
    },
  },
  unheard: {
    afterExport: "Chart.export raises it only while its afterExport property holds a handler (chart.js:1792), and a page listens by addEventListener once the chart is built",
    axisLabelClick: "Chart.chartOnMouseClick raises it only while its axisLabelClick property holds a handler (chart.js:2377), and a page listens by addEventListener once the chart is built",
    pointClick: "Chart.chartOnMouseClick raises it only while its pointClick property holds a handler (chart.js:2366), and a page listens by addEventListener once the chart is built",
    pointDoubleClick: "Chart.chartOnMouseClick raises it only while its pointDoubleClick property holds a handler (chart.js:2372), and a page listens by addEventListener once the chart is built",
    pointMove: "Chart.chartOnMouseMove raises it only while its pointMove property holds a handler (chart.js:2451), and a page listens by addEventListener once the chart is built",
  },
});
