class DeskRecall extends HTMLElement {
  connectedCallback(): void {
    document.dispatchEvent(new CustomEvent("deskCardRecalled"));
  }
}

customElements.define("desk-recall", DeskRecall);
