import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-splitbuttons", name: "ProgressButton", global: "ej.splitbuttons.ProgressButton" },
  summary: "A progress button: EJ2's ProgressButton, a button that shows the progress of the action it starts.",
  generic: null,
  html: "<button id=\"subject\">Send</button>",
  options: { content: "Send", duration: 400, enableProgress: true },
  gestures: {
    begin: (page) => page.locator("#subject").click(),
    progress: (page) => page.locator("#subject").click(),
    end: async (page) => {
      await page.locator("#subject").click();
      await page.locator("#subject.e-progress-active").waitFor({ state: "detached" });
    },
  },
  unraisable: {
    fail: "EJ2 raises it only from the catch around its own progress step, when that step throws, which no gesture causes",
  },
});
