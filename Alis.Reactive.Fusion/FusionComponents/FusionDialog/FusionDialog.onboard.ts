import { slice } from "../../Onboarding/slice.ts";
import type { Gesture } from "../../Onboarding/facts.ts";

const show: Gesture = (_page, probe) => probe.call("show");

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-popups", name: "Dialog", global: "ej.popups.Dialog" },
  summary: "A dialog: EJ2's Dialog, a panel above the page that asks for a decision or shows details.",
  generic: null,
  html: "<div id=\"subject\">Discharge checklist</div>",
  options: { header: "Checklist", content: "Confirm the discharge", visible: false, showCloseIcon: true, width: "300px" },
  gestures: {
    beforeOpen: show,
    open: show,
    beforeClose: async (page, probe) => {
      await show(page, probe);
      await page.locator(".e-dlg-closeicon-btn").click();
    },
    close: async (page, probe) => {
      await show(page, probe);
      await page.locator(".e-dlg-closeicon-btn").click();
      await show(page, probe);
      await probe.call("hide");
    },
    beforeSanitizeHtml: (_page, probe) => probe.call("setProperties", { content: "Confirm the transfer" }),
    destroyed: (_page, probe) => probe.call("destroy"),
    dragStart: { options: { visible: true, allowDragging: true, isModal: true }, act: async (page, probe) => {
        const box = await probe.box(page.locator(".e-dlg-header-content").first());
        await page.mouse.move(box.x + 40, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + 80, box.y + box.height / 2 + 20, { steps: 6 });
        await page.mouse.move(box.x + 120, box.y + box.height / 2 + 40, { steps: 6 });
        await page.mouse.up();
      } },
    drag: { options: { visible: true, allowDragging: true, isModal: true }, act: async (page, probe) => {
        const box = await probe.box(page.locator(".e-dlg-header-content").first());
        await page.mouse.move(box.x + 40, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + 80, box.y + box.height / 2 + 20, { steps: 6 });
        await page.mouse.move(box.x + 120, box.y + box.height / 2 + 40, { steps: 6 });
        await page.mouse.up();
      } },
    dragStop: { options: { visible: true, allowDragging: true, isModal: true }, act: async (page, probe) => {
        const box = await probe.box(page.locator(".e-dlg-header-content").first());
        await page.mouse.move(box.x + 40, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + 80, box.y + box.height / 2 + 20, { steps: 6 });
        await page.mouse.move(box.x + 120, box.y + box.height / 2 + 40, { steps: 6 });
        await page.mouse.up();
      } },
    resizeStart: { options: { visible: true, enableResize: true, resizeHandles: ["SouthEast"] }, act: async (page, probe) => {
        const box = await probe.box(page.locator(".e-resize-handle").first());
        await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + box.width / 2 + 30, box.y + box.height / 2 + 20, { steps: 4 });
        await page.mouse.move(box.x + box.width / 2 + 60, box.y + box.height / 2 + 40, { steps: 4 });
        await page.mouse.up();
      } },
    resizing: { options: { visible: true, enableResize: true, resizeHandles: ["SouthEast"] }, act: async (page, probe) => {
        const box = await probe.box(page.locator(".e-resize-handle").first());
        await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + box.width / 2 + 30, box.y + box.height / 2 + 20, { steps: 4 });
        await page.mouse.move(box.x + box.width / 2 + 60, box.y + box.height / 2 + 40, { steps: 4 });
        await page.mouse.up();
      } },
    resizeStop: { options: { visible: true, enableResize: true, resizeHandles: ["SouthEast"] }, act: async (page, probe) => {
        const box = await probe.box(page.locator(".e-resize-handle").first());
        await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + box.width / 2 + 30, box.y + box.height / 2 + 20, { steps: 4 });
        await page.mouse.move(box.x + box.width / 2 + 60, box.y + box.height / 2 + 40, { steps: 4 });
        await page.mouse.up();
      } },
    overlayClick: { options: { visible: true, isModal: true }, act: async (page) => page.locator(".e-dlg-overlay").click({ position: { x: 10, y: 10 } }) },
  },
});
