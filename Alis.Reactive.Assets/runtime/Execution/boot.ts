import { pageInputs } from "../InputsAndIds/index";
import { slotsNamedBy, type Owner, type Placed } from "../OwnershipAndState/index";
import { Slots } from "../PartialsAndSlots/index";
import { plugin, provideOwn, readQueue, type PluginRegistration } from "../Plugins/index";
import { hubClient, Hubs, reconnectContract, ReconnectOffer, Streams, type HubClient } from "../Realtime/index";
import type { PlanDocument } from "../Schema/index";
import { tracing } from "../Tracing/index";
import { DocumentPlugin, raisesOnClick } from "../TriggersAndPipelines/index";
import { checksLive } from "../Validation/index";
import { elementById } from "./objects";
import { scriptsOtherThanPlansWithin } from "./plan-scripts";
import { planReadsWithin, plansWithin } from "./plans";
import { cutsRunsInTheirStep } from "./run";
import { start } from "./start";

declare global {
  interface Window {
    __alisPlugins?: PluginRegistration[];
  }
}

type Announced = "alis:mount" | "alis:unmount";

function announces(event: Announced): (root: Placed) => void {
  return (root) => {
    document.dispatchEvent(new CustomEvent(event, { detail: { root } }));
  };
}

function startsWith(streams: Streams, hubs: Hubs): (plan: PlanDocument, owner: Owner) => void {
  return (plan, owner) => {
    start(plan, owner, elementById, plugin, (trace) => tracing.planTrace(trace), (admitted, holder) => {
      streams.holds(admitted, holder);
      hubs.holds(admitted, holder);
    });
  };
}

function parsed(html: string): DocumentFragment {
  const template = document.createElement("template");
  template.innerHTML = html;
  return template.content;
}

function holdsServedContent(served: WeakSet<Node>): (container: HTMLElement) => boolean {
  return (container) => [...container.childNodes].some((node) => served.has(node) && (node instanceof Element || (node instanceof Text && node.data.trim() !== "")));
}

function serves(served: WeakSet<Node>, root: Node): void {
  const walker = document.createTreeWalker(root);
  for (let node = walker.nextNode(); node !== null; node = walker.nextNode()) served.add(node);
}

function runsScripts(container: HTMLElement): void {
  for (const inert of scriptsOtherThanPlansWithin(container)) {
    const script = document.createElement("script");
    for (const attribute of inert.attributes) script.setAttribute(attribute.name, attribute.value);
    script.text = inert.text;
    inert.replaceWith(script);
  }
}

function loadsClient(asset: string): Promise<HubClient> {
  return new Promise((resolve, reject) => {
    const script = document.createElement("script");
    script.src = asset;
    script.onload = () => {
      try {
        resolve(hubClient(plugin("alis.signalr", "")));
      } catch (error) {
        reject(error instanceof Error ? error : new Error(String(error)));
      }
    };
    script.onerror = () => {
      script.remove();
      reject(new Error("the SignalR client '" + asset + "' did not load."));
    };
    document.head.append(script);
  });
}

function clientsByAsset(): (asset: string) => Promise<HubClient> {
  const loading = new Map<string, Promise<HubClient>>();
  return (asset) => {
    const client = loading.get(asset) ?? loadsClient(asset);
    loading.set(asset, client);
    client.catch(() => {
      loading.delete(asset);
    });
    return client;
  };
}

function logs(error: string): void {
  console.error(error);
}

export function boot(): void {
  const offer = new ReconnectOffer(() => reconnectContract(plugin("reconnect", "")), logs);
  const streams = new Streams({ opens: (url) => new EventSource(url), logs }, offer);
  const hubs = new Hubs({
    client: clientsByAsset(),
    waits: (milliseconds, cancelled) => new Promise((resolve) => {
      const timer = setTimeout(resolve, milliseconds);
      cancelled.addEventListener("abort", () => {
        clearTimeout(timer);
        resolve();
      }, { once: true });
    }),
    logs,
  }, offer);
  const starts = startsWith(streams, hubs);
  const documentPlugin = new DocumentPlugin(document, location);
  raisesOnClick(document, documentPlugin);
  checksLive(document);
  const served = new WeakSet<Node>();
  const slots = new Slots<HTMLElement, DocumentFragment>({
    elementById,
    holdsContent: holdsServedContent(served),
    parsed,
    plansIn: planReadsWithin,
    admits: (plan, place, leaving) => {
      pageInputs.admits(plan, place, leaving);
    },
    replaces: (container, content) => {
      container.replaceChildren(content);
    },
    empties: (container) => {
      container.replaceChildren();
    },
    runsScripts,
    mounts: announces("alis:mount"),
    unmounts: announces("alis:unmount"),
    starts,
    started: () => {
      documentPlugin.started();
    },
    cuts: cutsRunsInTheirStep,
    logs: (error) => {
      console.error(error);
    },
  });
  provideOwn("alis.document", () => documentPlugin);
  provideOwn("alis.model", () => pageInputs);
  provideOwn("alis.slot", (key) => slots.of(key));
  provideOwn("alis.stream", (key) => streams.of(key));
  provideOwn("alis.hub", (key) => hubs.of(key));
  readQueue(window.__alisPlugins ??= []);
  announces("alis:mount")(document.body);
  serves(served, document.body);
  const found = plansWithin(document);
  const named = new Set(found.flatMap(({ plan }) => slotsNamedBy(plan)));
  slots.holdsWhatTheServerRendered(named);
  for (const { plan, script } of found) starts(plan, slots.ownerAround(script, named));
  documentPlugin.started();
}
