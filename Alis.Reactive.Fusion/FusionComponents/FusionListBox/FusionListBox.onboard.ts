import { slice } from "../../Onboarding/slice.ts";
import type { OwnPage } from "../../Onboarding/facts.ts";

const reorder: OwnPage = {
  options: { allowDragAndDrop: true, allowFiltering: false, fields: { text: "name", value: "code" } },
  act: async (page, probe) => {
    const from = await probe.box(page.getByRole("option", { name: "Ann" }));
    const to = await probe.box(page.getByRole("option", { name: "Carey" }));
    await page.mouse.move(from.x + from.width / 2, from.y + from.height / 2);
    await page.mouse.down();
    await page.mouse.move(from.x + from.width / 2 + 10, from.y + from.height / 2 + 10, { steps: 4 });
    await page.mouse.move(to.x + to.width / 2, to.y + to.height / 2 + 4, { steps: 8 });
    await page.mouse.up();
  },
};

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-dropdowns", name: "ListBox", global: "ej.dropdowns.ListBox" },
  summary: "A list box: EJ2's ListBox, a list whose items a person selects.",
  generic: "TValue",
  html: "<input id=\"subject\" />",
  options: {
    dataSource: [{ code: "carey", name: "Carey", table: "Window" }, { code: "dev", name: "Dev", table: "Door" }, { code: "ann", name: "Ann", table: "Window" }],
    fields: { text: "name", value: "code", groupBy: "table" },
    value: ["dev"],
    allowFiltering: true,
  },
  gestures: {
    change: (page) => page.getByRole("option", { name: "Ann" }).click(),
    filtering: (page) => page.locator(".e-filter-parent input").pressSequentially("zz"),
    destroyed: (_page, probe) => probe.call("destroy"),
    dragStart: reorder,
    drag: reorder,
    beforeDrop: reorder,
    drop: reorder,
  },
  unraisable: {
    actionFailure: "DropDownBase.onActionFailure raises it from setListData when a DataManager's query fails, and a DataManager has no door on a component",
    actionFailureTemplate: "DropDownBase.l10nUpdate shows it from onActionFailure when a DataManager's query fails, and a DataManager has no door on a component",
    select: "ListBox declares it and no function of list-box.js or of DropDownBase raises it: a person's selection raises change through ListBox.triggerChange",
  },
});
