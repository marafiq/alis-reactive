import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-grids", name: "Pager", global: "ej.grids.Pager" },
  summary: "A pager: EJ2's Pager, the page numbers of a long list a person moves between.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { totalRecordsCount: 120, pageSize: 10, pageCount: 4, pageSizes: [10, 20, 50] },
  inject: ["grids.PagerDropDown"],
  gestures: {
    click: (page) => page.locator(".e-numericitem").getByText("2", { exact: true }).click(),
    dropDownChanged: async (page) => {
      await page.locator(".e-pagerdropdown .e-input-group").click();
      await page.locator(".e-popup-open li").getByText("20", { exact: true }).click();
    },
  },
});
