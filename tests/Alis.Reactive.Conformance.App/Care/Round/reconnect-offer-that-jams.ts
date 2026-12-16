interface ReconnectOffer {
  show(retry: () => void): void;
  hide(): void;
}

const offer: ReconnectOffer = {
  show(): void {
    throw new Error("The offer's banner is torn.");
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
