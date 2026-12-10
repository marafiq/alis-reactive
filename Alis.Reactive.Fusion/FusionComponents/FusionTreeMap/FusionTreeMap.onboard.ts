import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-treemap", name: "TreeMap", global: "ej.treemap.TreeMap" },
  summary: "A tree map: EJ2's TreeMap, nested rectangles sized by their values that a person hovers, selects and drills into.",
  generic: null,
  inject: ["treemap.TreeMapTooltip", "treemap.TreeMapLegend", "treemap.TreeMapSelection", "treemap.TreeMapHighlight", "treemap.Print"],
  html: "<div id=\"subject\"></div>",
  options: {
    width: "500px",
    height: "300px",
    allowPrint: true,
    dataSource: [{ ward: "North", bed: "A", count: 5 }, { ward: "North", bed: "B", count: 3 }, { ward: "South", bed: "C", count: 4 }],
    weightValuePath: "count",
    rangeColorValuePath: "count",
    levels: [{ groupPath: "ward" }],
    leafItemSettings: { labelPath: "bed", colorMapping: [{ from: 0, to: 3, color: "#77AADD" }, { from: 4, to: 10, color: "#336699" }] },
    tooltipSettings: { visible: true },
    legendSettings: { visible: true },
    selectionSettings: { enable: true },
    highlightSettings: { enable: true },
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    tooltipRendering: (page) => page.locator("[id$='_RectPath']").last().hover(),
    itemClick: (page) => page.locator("[id$='_RectPath']").last().click(),
    doubleClick: (page) => page.locator("[id$='_RectPath']").last().dblclick(),
    rightClick: (page) => page.locator("[id$='_RectPath']").last().click({ button: "right" }),
    beforePrint: (_page, probe) => probe.call("print"),
    resize: (page) => page.setViewportSize({ width: 1000, height: 700 }),
    drillEnd: {
      options: { enableDrillDown: true },
      act: async (page, probe) => {
        const group = await probe.box(page.locator("[id$='_RectPath']").first());
        await page.mouse.click(group.x + group.width / 2, group.y + group.height * 0.1);
      },
    },
  },
});
