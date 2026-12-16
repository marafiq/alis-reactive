type Listener = ((event: Event) => void) | null;

export function scriptedSpeech(transcript: string): new () => object {
  return class {
    continuous = false;
    interimResults = false;
    lang = "";
    onstart: Listener = null;
    onresult: Listener = null;
    onerror: Listener = null;
    onend: Listener = null;
    #listening = false;

    start(): void {
      if (this.#listening) throw new DOMException("recognition has already started", "InvalidStateError");
      this.#listening = true;
      setTimeout(() => {
        this.onstart?.(new Event("start"));
        const result = Object.assign([{ transcript, confidence: 1 }], { isFinal: true });
        this.onresult?.(Object.assign(new Event("result"), { resultIndex: 0, results: [result] }));
      });
    }

    stop(): void {
      if (!this.#listening) return;
      this.#listening = false;
      setTimeout(() => {
        this.onend?.(new Event("end"));
      });
    }

    abort(): void {
      if (!this.#listening) return;
      this.#listening = false;
      setTimeout(() => {
        this.onerror?.(Object.assign(new Event("error"), { error: "aborted", message: "" }));
        this.onend?.(new Event("end"));
      });
    }
  };
}
