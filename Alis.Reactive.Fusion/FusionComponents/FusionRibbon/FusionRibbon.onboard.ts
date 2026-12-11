import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

const insert: Gesture = (page) => page.getByRole("tab", { name: "Insert" }).click();

const minimize: Gesture = (page) => page.getByRole("tab", { name: "Home" }).dblclick();

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-ribbon", name: "Ribbon", global: "ej.ribbon.Ribbon" },
  summary: "A ribbon: EJ2's Ribbon, tabs of grouped commands a person presses.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: {
    tabs: [
      {
        header: "Home",
        groups: [
          {
            header: "Clipboard",
            showLauncherIcon: true,
            collections: [{ items: [{ type: "Button", buttonSettings: { content: "Paste", iconCss: "e-icons e-paste" } }, { type: "Button", buttonSettings: { content: "Copy", iconCss: "e-icons e-copy" } }] }],
          },
          { header: "Notes", collections: [{ items: [{ type: "Button", buttonSettings: { content: "Add note", iconCss: "e-icons e-edit" } }] }] },
        ],
      },
      { header: "Insert", groups: [{ header: "Records", collections: [{ items: [{ type: "Button", buttonSettings: { content: "Add record" } }] }] }] },
    ],
  },
  gestures: {
    tabSelecting: insert,
    tabSelected: insert,
    launcherIconClick: async (page) => {
      await page.getByRole("tab", { name: "Home" }).click();
      await page.locator(".e-ribbon-launcher-icon").first().click();
    },
    ribbonCollapsing: minimize,
    ribbonExpanding: async (page, probe) => {
      await minimize(page, probe);
      await page.getByRole("tab", { name: "Home" }).click();
    },
    ribbonLayoutSwitched: (page) => page.locator(".e-ribbon-collapse-btn").click(),
  },
  unraisable: {
    overflowPopupOpen: "EJ2 raises it from the beforeOpen of the overflow DropDownButton Ribbon.addOverflowButton builds (ribbon.js:2102, :2121), which checkOverflow and checkOverflowHiddenItems build only when they measure the tab's items wider than the ribbon (ribbon.js:649, :1025); the probe page rendered no overflow button at 220px wide in the Simplified layout with six items, nor with an item whose displayOptions is Overflow",
    overflowPopupClose: "EJ2 raises it from the beforeClose of the overflow DropDownButton Ribbon.addOverflowButton builds (ribbon.js:2102, :2131), which the probe page never rendered, as overflowPopupOpen's reason states",
  },
});
