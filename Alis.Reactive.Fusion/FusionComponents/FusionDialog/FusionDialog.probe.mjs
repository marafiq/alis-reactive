const show = (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].show());

export default {
  root: { module: "@syncfusion/ej2-popups", name: "Dialog", global: "ej.popups.Dialog" },
  summary: "A dialog: EJ2's Dialog, a panel above the page that asks for a decision or shows details.",
  generic: null,
  html: "<div id=\"subject\">Discharge checklist</div>",
  options: { header: "Checklist", content: "Confirm the discharge", visible: false, showCloseIcon: true, width: "300px" },
  gestures: {
    beforeOpen: show,
    open: show,
    beforeClose: async (page) => {
      await show(page);
      await page.locator(".e-dlg-closeicon-btn").click();
    },
    close: async (page) => {
      await show(page);
      await page.locator(".e-dlg-closeicon-btn").click();
    },
    destroyed: (page) => page.evaluate(() => document.getElementById("subject").ej2_instances[0].destroy()),
    dragStart: { options: { visible: true, allowDragging: true, isModal: true }, act: async (page) => {
        const box = await page.locator(".e-dlg-header-content").first().boundingBox();
        await page.mouse.move(box.x + 40, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + 80, box.y + box.height / 2 + 20, { steps: 6 });
        await page.mouse.move(box.x + 120, box.y + box.height / 2 + 40, { steps: 6 });
        await page.mouse.up();
      } },
    drag: { options: { visible: true, allowDragging: true, isModal: true }, act: async (page) => {
        const box = await page.locator(".e-dlg-header-content").first().boundingBox();
        await page.mouse.move(box.x + 40, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + 80, box.y + box.height / 2 + 20, { steps: 6 });
        await page.mouse.move(box.x + 120, box.y + box.height / 2 + 40, { steps: 6 });
        await page.mouse.up();
      } },
    dragStop: { options: { visible: true, allowDragging: true, isModal: true }, act: async (page) => {
        const box = await page.locator(".e-dlg-header-content").first().boundingBox();
        await page.mouse.move(box.x + 40, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + 80, box.y + box.height / 2 + 20, { steps: 6 });
        await page.mouse.move(box.x + 120, box.y + box.height / 2 + 40, { steps: 6 });
        await page.mouse.up();
      } },
    resizeStart: { options: { visible: true, enableResize: true, resizeHandles: ["SouthEast"] }, act: async (page) => {
        const box = await page.locator(".e-resize-handle").first().boundingBox();
        await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + box.width / 2 + 30, box.y + box.height / 2 + 20, { steps: 4 });
        await page.mouse.move(box.x + box.width / 2 + 60, box.y + box.height / 2 + 40, { steps: 4 });
        await page.mouse.up();
      } },
    resizing: { options: { visible: true, enableResize: true, resizeHandles: ["SouthEast"] }, act: async (page) => {
        const box = await page.locator(".e-resize-handle").first().boundingBox();
        await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + box.width / 2 + 30, box.y + box.height / 2 + 20, { steps: 4 });
        await page.mouse.move(box.x + box.width / 2 + 60, box.y + box.height / 2 + 40, { steps: 4 });
        await page.mouse.up();
      } },
    resizeStop: { options: { visible: true, enableResize: true, resizeHandles: ["SouthEast"] }, act: async (page) => {
        const box = await page.locator(".e-resize-handle").first().boundingBox();
        await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
        await page.mouse.down();
        await page.mouse.move(box.x + box.width / 2 + 30, box.y + box.height / 2 + 20, { steps: 4 });
        await page.mouse.move(box.x + box.width / 2 + 60, box.y + box.height / 2 + 40, { steps: 4 });
        await page.mouse.up();
      } },
    overlayClick: { options: { visible: true, isModal: true }, act: async (page) => page.mouse.click(10, (await page.evaluate(() => innerHeight)) - 10) },
  },
};
