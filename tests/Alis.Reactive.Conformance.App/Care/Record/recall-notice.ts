function rootOf(event: Event): Element {
  if (!(event instanceof CustomEvent)) throw new Error("A component lifecycle event must be a CustomEvent.");
  const detail: unknown = event.detail;
  if (typeof detail !== "object" || detail === null || !("root" in detail) || !(detail.root instanceof Element)) {
    throw new Error("A component lifecycle event must name its root.");
  }
  return detail.root;
}

document.addEventListener("alis:mount", (event) => {
  if (rootOf(event).querySelector("[data-recall-notice]") !== null) document.dispatchEvent(new CustomEvent("deskCardRecalled"));
});
