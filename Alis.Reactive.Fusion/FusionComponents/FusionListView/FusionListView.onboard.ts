import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-lists", name: "ListView", global: "ej.lists.ListView" },
  summary: "A list view: EJ2's ListView, a list of items a person selects or checks.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: {
    dataSource: [
      { id: "lena", text: "Lena Ortiz", ward: "North" },
      { id: "omar", text: "Omar Haddad", ward: "North" },
      { id: "ruth", text: "Ruth Kim", ward: "South" },
      { id: "sami", text: "Sami Berg", ward: "South" },
      { id: "tara", text: "Tara Moss", ward: "South" },
      { id: "umar", text: "Umar Diaz", ward: "East" },
    ],
    fields: { id: "id", text: "text", groupBy: "ward" },
    showHeader: true,
    headerTitle: "Residents",
    showCheckBox: true,
    height: "120px",
  },
  gestures: {
    select: (page) => page.getByText("Omar Haddad").click(),
    scroll: async (page) => {
      await page.getByText("Lena Ortiz").hover();
      await page.mouse.wheel(0, 120);
    },
  },
  unraisable: {
    actionFailure: "EJ2 raises it in triggerActionFailure when a DataManager query fails, and the shared DataManager has no door on a component",
  },
});
