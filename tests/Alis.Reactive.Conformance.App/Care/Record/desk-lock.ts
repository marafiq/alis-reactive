class DeskLock extends HTMLElement {
  override replaceChildren(...nodes: (Node | string)[]): void {
    if (nodes.length === 0) throw new Error("The desk is locked.");
    super.replaceChildren(...nodes);
  }
}

customElements.define("desk-lock", DeskLock);
