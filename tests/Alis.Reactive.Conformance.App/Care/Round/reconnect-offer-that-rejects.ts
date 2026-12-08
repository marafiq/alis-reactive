interface ReconnectOffer {
  show(retry: () => void): Promise<void>;
  hide(): void;
}

const offer: ReconnectOffer = {
  show(): Promise<void> {
    return Promise.reject(new Error("The offer's banner did not load."));
  },
  hide(): void {
    return undefined;
  },
};

function provide(name: string, instance: unknown): void {
  const queue: unknown = Reflect.get(window, "__alisPlugins");
  if (Array.isArray(queue)) {
    queue.push({ name, instance });
    return;
  }
  Reflect.set(window, "__alisPlugins", [{ name, instance }]);
}

provide("reconnect", offer);
