import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-charts", name: "RangeNavigator", global: "ej.charts.RangeNavigator" },
  summary: "A range navigator: EJ2's RangeNavigator, a small series over time whose two thumbs a person drags to pick a range.",
  generic: null,
  inject: ["charts.AreaSeries", "charts.DateTime", "charts.RangeTooltip", "charts.PeriodSelector"],
  html: "<div id=\"subject\"></div>",
  options: {
    width: "600px",
    valueType: "DateTime",
    dataSource: [{ day: new Date(2026, 0, 1), taken: 1200 }, { day: new Date(2026, 0, 10), taken: 1700 }, { day: new Date(2026, 0, 20), taken: 900 }, { day: new Date(2026, 0, 30), taken: 1300 }],
    xName: "day",
    yName: "taken",
    value: [new Date(2026, 0, 5), new Date(2026, 0, 15)],
    tooltip: { enable: true },
    periodSelectorSettings: { periods: [{ text: "1W", interval: 1, intervalType: "Weeks" }, { text: "All" }] },
  },
  gestures: {
    loaded: (_page, probe) => probe.call("refresh"),
    changed: async (page, probe) => {
      const thumb = await probe.box(page.locator("#subject_RightSlider_ThumpSymbol"));
      await page.mouse.move(thumb.x + thumb.width / 2, thumb.y + thumb.height / 2);
      await page.mouse.down();
      await page.mouse.move(thumb.x + thumb.width / 2 + 60, thumb.y + thumb.height / 2, { steps: 8 });
      await page.mouse.up();
    },
    beforePrint: (_page, probe) => probe.call("print"),
    resized: (page) => page.setViewportSize({ width: 1000, height: 700 }),
  },
});
