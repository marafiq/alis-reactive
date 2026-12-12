import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-charts", name: "Sankey", global: "ej.charts.Sankey" },
  summary: "A Sankey diagram: EJ2's Sankey, nodes joined by links whose width is the flow between them, that a person hovers and clicks.",
  generic: null,
  inject: ["charts.SankeyTooltip", "charts.SankeyLegend", "charts.SankeyExport"],
  html: "<div id=\"subject\"></div>",
  options: {
    title: "Admissions by ward",
    width: "700px",
    height: "420px",
    animation: { enable: false },
    nodes: [{ id: "Admitted" }, { id: "Ward A" }, { id: "Ward B" }],
    links: [{ sourceId: "Admitted", targetId: "Ward A", value: 6 }, { sourceId: "Admitted", targetId: "Ward B", value: 4 }],
    tooltip: { enable: true },
    legendSettings: { visible: true },
    enableExport: true,
  },
  unraisable: {
    exportCompleted: "Sankey declares exportCompleted (@syncfusion/ej2-charts/src/sankey/sankey.d.ts:209) and no line of ej2-charts raises it: its one other mention is its property decorator (src/sankey/sankey.js:1627), and SankeyExport raises beforeExport and afterExport (src/sankey/print-export/export.js:29, :32)",
  },
  gestures: {
    nodeEnter: (page) => page.locator("#subject_node_level_0_0").hover(),
    tooltipRendering: (page) => page.locator("#subject_node_level_1_0").hover(),
    nodeLeave: (page) => page.mouse.move(690, 20),
    nodeClick: (page) => page.locator("#subject_node_level_0_0").click(),
    linkEnter: (page) => page.locator("#subject_link_level_0_0").hover(),
    linkLeave: (page) => page.mouse.move(690, 20),
    linkClick: (page) => page.locator("#subject_link_level_0_1").click(),
    legendItemHover: (page) => page.getByText("Ward B", { exact: true }).last().hover(),
    beforeExport: (_page, probe) => probe.call("export", "PNG", "admissions"),
    beforePrint: (_page, probe) => probe.call("print"),
    sizeChanged: (page) => page.setViewportSize({ width: 1100, height: 760 }),
    load: (_page, probe) => probe.call("refresh"),
  },
});
