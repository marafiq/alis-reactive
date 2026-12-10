import type { Gesture } from "../../Onboarding/facts.ts";
import { slice } from "../../Onboarding/slice.ts";

const shapes = {
  type: "FeatureCollection",
  features: [
    { type: "Feature", properties: { name: "North" }, geometry: { type: "Polygon", coordinates: [[[0, 10], [20, 10], [20, 30], [0, 30], [0, 10]]] } },
    { type: "Feature", properties: { name: "South" }, geometry: { type: "Polygon", coordinates: [[[0, -30], [20, -30], [20, -10], [0, -10], [0, -30]]] } },
  ],
};

const wards = [{ ward: "North", taken: 1200 }, { ward: "South", taken: 1700 }];

const at =
  (selector: string, act: "move" | "click" | "dblclick" | "right", x: number, y: number): Gesture =>
  async (page, probe) => {
    const box = await probe.box(page.locator(selector).first());
    const left = box.x + box.width * x;
    const top = box.y + box.height * y;
    if (act === "right") await page.mouse.click(left, top, { button: "right" });
    else await page.mouse[act](left, top);
  };

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-maps", name: "Maps", global: "ej.maps.Maps" },
  summary: "A map: EJ2's Maps, shapes, markers and bubbles drawn from geographic data that a person hovers, selects, zooms and pans.",
  generic: null,
  inject: ["maps.Marker", "maps.Bubble", "maps.MapsTooltip", "maps.Legend", "maps.Selection", "maps.Highlight", "maps.Zoom", "maps.DataLabel", "maps.Annotations", "maps.Print"],
  html: "<div id=\"subject\"></div>",
  options: {
    width: "500px",
    height: "400px",
    allowPrint: true,
    titleSettings: { text: "Wards" },
    annotations: [{ content: "<div>Wards</div>", x: "10%", y: "10%" }],
    layers: [{
      shapeData: shapes,
      shapePropertyPath: "name",
      shapeDataPath: "ward",
      dataSource: wards,
      shapeSettings: { colorValuePath: "taken", colorMapping: [{ from: 0, to: 1500, color: "#77AADD" }, { from: 1501, to: 3000, color: "#336699" }] },
      tooltipSettings: { visible: true, valuePath: "ward" },
      selectionSettings: { enable: true },
      highlightSettings: { enable: true },
      dataLabelSettings: { visible: true, labelPath: "name" },
      bubbleSettings: [{ visible: true, valuePath: "taken", dataSource: wards, minRadius: 10, maxRadius: 20 }],
      markerSettings: [{ visible: true, dataSource: [{ latitude: 28, longitude: 3, name: "Clinic" }], height: 20, width: 20, shape: "Circle" }],
    }],
    zoomSettings: { enable: true },
    legendSettings: { visible: true },
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    tooltipRender: at("[id*='_shapeIndex_1_']", "move", 0.2, 0.8),
    shapeSelected: at("[id*='_shapeIndex_1_']", "click", 0.2, 0.8),
    doubleClick: at("[id*='_shapeIndex_1_']", "dblclick", 0.2, 0.8),
    rightClick: at("[id*='_shapeIndex_1_']", "right", 0.2, 0.8),
    markerMouseMove: at("[id*='_MarkerIndex_0_dataIndex_0']", "move", 0.5, 0.5),
    markerClick: at("[id*='_MarkerIndex_0_dataIndex_0']", "click", 0.5, 0.5),
    bubbleMouseMove: at("[id*='_BubbleIndex_0_']", "move", 0.5, 0.5),
    bubbleClick: at("[id*='_BubbleIndex_0_']", "click", 0.5, 0.5),
    zoomComplete: async (page, probe) => {
      const map = await probe.box(page.locator("#subject_MapAreaBorder"));
      await page.mouse.move(map.x + map.width / 2, map.y + map.height / 2);
      await page.mouse.wheel(0, -300);
    },
    panComplete: async (page, probe) => {
      const map = await probe.box(page.locator("#subject_MapAreaBorder"));
      await page.mouse.move(map.x + map.width / 2, map.y + map.height / 2);
      await page.mouse.down();
      await page.mouse.move(map.x + map.width / 2 + 60, map.y + map.height / 2 + 30, { steps: 8 });
      await page.mouse.up();
    },
    beforePrint: (_page, probe) => probe.call("print"),
    resize: (page) => page.setViewportSize({ width: 1000, height: 700 }),
    markerDragEnd: {
      options: { layers: [{ shapeData: shapes, markerSettings: [{ visible: true, enableDrag: true, dataSource: [{ latitude: 20, longitude: 10, name: "Clinic" }], height: 20, width: 20, shape: "Circle" }] }] },
      act: async (page, probe) => {
        const marker = await probe.box(page.locator("[id*='_MarkerIndex_0_dataIndex_0']").first());
        await page.mouse.move(marker.x + marker.width / 2, marker.y + marker.height / 2);
        await page.mouse.down();
        await page.mouse.move(marker.x + marker.width / 2 + 40, marker.y + marker.height / 2 + 40, { steps: 8 });
        await page.mouse.up();
      },
    },
    markerClusterClick: {
      options: { layers: [{ shapeData: shapes, markerClusterSettings: { allowClustering: true, shape: "Circle", height: 30, width: 30 }, markerSettings: [{ visible: true, dataSource: [{ latitude: 20, longitude: 10, name: "Clinic" }, { latitude: 20.1, longitude: 10.1, name: "Lab" }], height: 20, width: 20, shape: "Circle" }] }] },
      act: async (page, probe) => {
        await probe.call("refresh");
        const cluster = await probe.box(page.locator("circle[id*='_cluster_']").first());
        await page.mouse.move(cluster.x + cluster.width / 2, cluster.y + cluster.height / 2);
        await page.mouse.click(cluster.x + cluster.width / 2, cluster.y + cluster.height / 2);
      },
    },
  },
  unheard: {
    onclick: "Maps.mapsOnClick raises it only while its onclick property holds a handler (maps.js:1131), and a page listens by addEventListener once the map is built",
  },
});
