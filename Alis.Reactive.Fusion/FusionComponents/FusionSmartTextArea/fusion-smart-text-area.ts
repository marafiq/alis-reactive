import { announcedRoot, mountsEach } from "../mounted";

const marker = "data-fusion-smart-text-area";

type SmartTextAreaClass = new (options: object) => { appendTo(element: HTMLElement): void };

interface SuggestionRequest {
  readonly endpoint: string;
  readonly requestToken: string;
}

function memberOf(holder: unknown, member: string): unknown {
  return typeof holder === "object" && holder !== null ? Reflect.get(holder, member) : undefined;
}

function smartTextAreaClass(area: HTMLTextAreaElement): SmartTextAreaClass {
  const created = memberOf(memberOf(memberOf(window, "ej"), "inputs"), "SmartTextArea");
  if (typeof created !== "function") throw new Error("The smart text area '" + area.id + "' finds no EJ2 SmartTextArea: link ej2.min.js before alis-reactive-fusion.js.");
  return created as SmartTextAreaClass;
}

function startOf(area: HTMLTextAreaElement): object {
  const written = area.getAttribute(marker);
  if (written === null) throw new Error("The smart text area '" + area.id + "' carries no " + marker + ".");
  const start: unknown = JSON.parse(written);
  if (typeof start !== "object" || start === null) throw new Error("The smart text area '" + area.id + "' starts from no object.");
  return start;
}

async function suggestionFrom(area: HTMLTextAreaElement, request: SuggestionRequest, settings: unknown, signal: AbortSignal): Promise<string> {
  try {
    const response = await fetch(request.endpoint, {
      method: "POST",
      mode: "same-origin",
      headers: { "Content-Type": "application/json", RequestVerificationToken: request.requestToken },
      body: JSON.stringify(settings),
      signal,
    });
    if (!response.ok) throw new Error("The smart text area '" + area.id + "' asked " + request.endpoint + " for a suggestion, which answered " + String(response.status) + ".");
    return await response.text();
  } catch (error) {
    if (signal.aborted) return "";
    throw error;
  }
}

function optionsOf(area: HTMLTextAreaElement, start: object, signal: AbortSignal): object {
  if (!("suggestionEndpoint" in start)) return start;
  if (!("requestToken" in start)) throw new Error("The smart text area '" + area.id + "' names a suggestion endpoint and carries no request token.");
  const { suggestionEndpoint, requestToken, ...options } = start;
  if (typeof suggestionEndpoint !== "string") throw new Error("The smart text area '" + area.id + "' names its suggestion endpoint by no text.");
  if (typeof requestToken !== "string") throw new Error("The smart text area '" + area.id + "' carries its request token as no text.");
  const request: SuggestionRequest = { endpoint: suggestionEndpoint, requestToken };
  return { ...options, aiSuggestionHandler: (settings: unknown) => suggestionFrom(area, request, settings, signal) };
}

function mountsArea(area: HTMLTextAreaElement): void {
  const SmartTextArea = smartTextAreaClass(area);
  const lifetime = new AbortController();
  new SmartTextArea(optionsOf(area, startOf(area), lifetime.signal)).appendTo(area);
  document.addEventListener("alis:unmount", (event) => {
    if (!announcedRoot(event).contains(area)) return;
    lifetime.abort();
  }, { signal: lifetime.signal });
}

export function mountsSmartTextAreas(): void {
  mountsEach(marker, HTMLTextAreaElement, mountsArea);
}
