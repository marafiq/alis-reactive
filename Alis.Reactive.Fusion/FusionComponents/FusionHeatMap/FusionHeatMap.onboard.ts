import type { Gesture } from "../../Onboarding/facts.ts";
import { slice } from "../../Onboarding/slice.ts";

const cell =
  (index: number, act: "move" | "click" | "dblclick"): Gesture =>
  async (page, probe) => {
    const box = await probe.box(page.locator("#subject_HeatMapRect_" + String(index)));
    await page.mouse[act](box.x + box.width * 0.15, box.y + box.height * 0.15);
  };

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-heatmap", name: "HeatMap", global: "ej.heatmap.HeatMap" },
  summary: "A heat map: EJ2's HeatMap, a grid of cells colored by their values that a person clicks and selects.",
  generic: null,
  inject: ["heatmap.Legend", "heatmap.Tooltip"],
  html: "<div id=\"subject\"></div>",
  options: {
    width: "500px",
    height: "300px",
    titleSettings: { text: "Visits" },
    dataSource: [[1, 4, 2], [3, 5, 6]],
    xAxis: { labels: ["North", "South"] },
    yAxis: { labels: ["Mon", "Tue", "Wed"] },
    legendSettings: { visible: true },
    allowSelection: true,
    showTooltip: true,
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    cellClick: cell(1, "click"),
    cellDoubleClick: {
      options: { allowSelection: false },
      act: cell(2, "dblclick"),
    },
    resized: (page) => page.setViewportSize({ width: 1000, height: 700 }),
  },
  unheard: {
    cellRender: "Series.renderRectSeries raises it only while its cellRender property holds a handler (series.js:154), and a page listens by addEventListener once the heat map is built",
    tooltipRender: "Tooltip.renderTooltip raises it only while its tooltipRender property holds a handler (tooltip.js:274), and a page listens by addEventListener once the heat map is built",
  },
});
