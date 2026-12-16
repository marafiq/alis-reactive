type Listener = () => void;

interface CardRadio {
  on(event: string, listener: Listener): void;
  off(event: string, listener: Listener): void;
  transmit(): void;
}

const cardRadio: CardRadio = {
  on(event: string): void {
    throw new Error("The card radio is stuck, so it hears no '" + event + "'.");
  },
  off(): void {
    return undefined;
  },
  transmit(): void {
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

provide("card-radio", cardRadio);
