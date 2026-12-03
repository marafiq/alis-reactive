class NativeWebListener extends HTMLElement {
  invoked?: (args: readonly unknown[]) => void;

  readonly listener = (...args: readonly unknown[]): void => { this.invoked?.(args); };
}

customElements.define("alis-native-web-listener", NativeWebListener);
