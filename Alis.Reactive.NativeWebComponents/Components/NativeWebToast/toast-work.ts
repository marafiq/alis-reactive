import { toast, type Toaster, type ToastContent } from "@ui-sdk/web/toast";

interface PendingToast {
  readonly toaster: Toaster<ToastContent>;
  readonly resolve: (message: string) => void;
  readonly reject: (reason: Error) => void;
}

class ToastWork extends HTMLElement {
  #pending = new Map<string, PendingToast>();

  get toaster(): Toaster<ToastContent> {
    const region = this.closest("ui-toast-region");
    if (region === null) throw new Error("Place the NativeWeb toast work helper inside its toast region.");
    return region.toaster ?? toast;
  }

  begin(loading: string): string {
    const toaster = this.toaster;
    const { promise, resolve, reject } = Promise.withResolvers<string>();
    const id = toaster.promise(promise, {
      loading,
      success: message => message,
      error: reason => reason instanceof Error ? reason.message : String(reason),
    });
    this.#pending.set(id, { toaster, resolve, reject });
    return id;
  }

  complete(id: string, message: string): void {
    const pending = this.#pending.get(id);
    this.#pending.delete(id);
    pending?.resolve(message);
  }

  fail(id: string, message: string): void {
    const pending = this.#pending.get(id);
    this.#pending.delete(id);
    pending?.reject(new Error(message));
  }

  disconnectedCallback(): void {
    for (const [id, pending] of this.#pending) {
      pending.toaster.dismiss(id);
      this.fail(id, "The toast region was removed.");
    }
  }
}

customElements.define("alis-native-web-toast-work", ToastWork);
