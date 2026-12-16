(heard) => {
  class ScriptedRecognition {
    continuous = false;
    interimResults = false;
    lang = "";
    onstart = null;
    onresult = null;
    onerror = null;
    onend = null;
    #listening = false;

    start() {
      if (this.#listening) throw new DOMException("recognition has already started", "InvalidStateError");
      this.#listening = true;
      setTimeout(() => (heard.refused ? this.#refuse() : this.#hear()));
    }

    stop() {
      if (!this.#listening) return;
      this.#listening = false;
      setTimeout(() => this.onend?.(new Event("end")));
    }

    abort() {
      if (!this.#listening) return;
      this.#listening = false;
      setTimeout(() => {
        this.onerror?.(Object.assign(new Event("error"), { error: "aborted", message: "" }));
        this.onend?.(new Event("end"));
      });
    }

    #hear() {
      this.onstart?.(new Event("start"));
      const result = Object.assign([{ transcript: heard.words, confidence: 1 }], { isFinal: true });
      this.onresult?.(Object.assign(new Event("result"), { resultIndex: 0, results: [result] }));
    }

    #refuse() {
      this.#listening = false;
      this.onerror?.(Object.assign(new Event("error"), { error: "not-allowed", message: "" }));
      this.onend?.(new Event("end"));
    }
  }

  window.SpeechRecognition = ScriptedRecognition;
  window.webkitSpeechRecognition = ScriptedRecognition;
}
