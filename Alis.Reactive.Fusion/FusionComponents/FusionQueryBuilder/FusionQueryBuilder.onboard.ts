import { slice } from "../../Onboarding/slice.ts";
import type { Gesture, OwnPage } from "../../Onboarding/facts.ts";

const columns = [
  { field: "ward", label: "Ward", type: "string" },
  { field: "age", label: "Age", type: "number" },
];

const addCondition: Gesture = async (page) => {
  await page.locator(".e-add-btn").first().click();
  await page.getByText("Add Condition").first().click();
};

const dragged: OwnPage = {
  options: { allowDragAndDrop: true },
  act: async (page, probe) => {
    const handle = page.locator(".e-rule-container").first().locator(".e-drag-qb-rule");
    await handle.hover({ force: true });
    const from = await probe.box(handle);
    const to = await probe.box(page.locator(".e-rule-container").nth(1));
    await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
    await page.mouse.down();
    await page.mouse.move(from.x + 10, from.y + 10, { steps: 4 });
    await page.mouse.move(to.x + 40, to.y + to.height - 4, { steps: 8 });
    await page.mouse.up();
  },
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-querybuilder", name: "QueryBuilder", global: "ej.querybuilder.QueryBuilder" },
  summary: "A query builder: EJ2's QueryBuilder, rules a person builds from fields, operators and values to filter records.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: {
    columns,
    rule: {
      condition: "and",
      rules: [
        { label: "Ward", field: "ward", type: "string", operator: "equal", value: "North" },
        { label: "Age", field: "age", type: "number", operator: "greaterthan", value: 80 },
      ],
    },
  },
  gestures: {
    beforeChange: addCondition,
    change: addCondition,
    ruleChange: (page) => page.locator(".e-rule-container").first().locator(".e-rule-delete").click(),
    headerTemplate: (_page, probe) => probe.seen("headerTemplate"),
    destroyed: (_page, probe) => probe.call("destroy"),
    actionBegin: {
      options: { columns: [{ field: "ward", label: "Ward", type: "string", ruleTemplate: "<div class=\"ward-rule\">Ward</div>" }, { field: "age", label: "Age", type: "number" }] },
      act: (_page, probe) => probe.call("addRules", [{ label: "Ward", field: "ward", type: "string", operator: "equal", value: "South" }], "group0"),
    },
    dragStart: dragged,
    drag: dragged,
    drop: dragged,
  },
  unheard: {
    dataBound: "QueryBuilder.initialize raises it as the query builder renders (query-builder.js:417, called from initControl at :5208), and a page listens once the query builder is built",
  },
});
