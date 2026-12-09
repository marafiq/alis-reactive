import {
  assertNever, type CapturedContainerCapture, type Culture, type HttpSend, type InputSent, type MultipartPart, type PathPart, type PathStep, type SentBody,
  type SentEnum, type SentField, type SentHeader, type SentInput, type SentInputs, type TimeZone, type ValueRead, type WhenNothing, type WireForm, type ItemWhenNothing as SentItemWhenNothing,
} from "../Schema/index";
import type { ContainerBody } from "../InputsAndIds/index";
import { plugin } from "../Plugins/index";
import { isABlob, isAFile, ordinalUpper, Stop } from "../ValuesAndSources/index";
import type { CapturedBusy } from "./busy";
import { enumJson, fieldTexts, formDataPlace, held, invariantPlace, scalarText, type TextPlace } from "./wire";

export interface PreparedRequest {
  readonly method: HttpSend["method"];
  readonly url: string;
  readonly template: string;
  readonly headers: Headers;
  readonly body: BodyInit | null;
  readonly request: object;
  readonly inputs: readonly SentInput[];
  readonly respondedJson: boolean;
  readonly retry: HttpSend["retry"];
  readonly releaseBusy: () => void;
}

export function prepare(send: HttpSend, zone: TimeZone, culture: Culture, busy: CapturedBusy, findPlugin: typeof plugin = plugin): PreparedRequest {
  const contracts = new Map<HttpSend["contracts"][number], unknown>();
  for (const contract of send.contracts) contracts.set(contract, findPlugin(contract, ""));
  const request = {};
  const path = send.url.parts.map(part => pathText(part, zone, request)).join("");
  const template = routeTemplate(send.url.parts);
  const query = new URLSearchParams();
  appendFields(query, send.query.fields, zone, invariantPlace, request);
  appendInputs(query, send.query.inputs, zone, invariantPlace, request);
  const ownQuery = send.url.query === "" ? "" : "?" + send.url.query;
  const appended = query.toString();
  const url = path + ownQuery + (appended === "" ? "" : (ownQuery === "" ? "?" : "&") + appended);
  const headers = new Headers();
  for (const header of send.headers) appendHeader(headers, header, zone);
  const token = send.antiforgery;
  if (token.kind === "token" && token.place.kind === "header") headers.set(token.place.name, token.value);
  const field = token.kind === "token" && token.place.kind === "field" ? { name: token.place.name, value: token.value } : undefined;
  const body = bodyOf(send.body, headers, { zone, place: formDataPlace(culture), request, token: field });
  const inputs = [...sentInputs(send.query.inputs), ...sentInputs(send.body.kind === "none" ? noInputs : send.body.inputs)];
  const releaseBusy = busy.hold(contracts.get("busy"));
  return { method: send.method, url, template, headers, body, request, inputs, respondedJson: send.respondedJson, retry: send.retry, releaseBusy };
}

export function sentParts(send: HttpSend): HttpSend {
  return {
    ...send,
    url: { ...send.url, parts: send.url.parts.map(readPart) },
    query: { ...send.query, fields: send.query.fields.filter(field => field.when).map(readField) },
    body: sentBody(send.body),
    headers: send.headers.filter(header => header.when).map(header => ({ ...header, value: readOnce(header.value) })),
  };
}

function sentBody(body: SentBody): SentBody {
  switch (body.kind) {
    case "none":
      return body;
    case "text":
    case "file":
      return { ...body, value: readOnce(body.value) };
    case "json":
      return { ...body, value: copied(body.guarded.reduce<unknown>((value, member) => (member.when ? value : without(value, member.path)), body.value)) };
    case "urlEncoded":
      return { ...body, fields: body.fields.filter(field => field.when).map(readField) };
    case "multipart":
      return { ...body, parts: body.parts.filter(partSent).map(readMultipart) };
    default:
      return assertNever(body);
  }
}

function readPart(part: PathPart): PathPart {
  switch (part.kind) {
    case "text":
      return part;
    case "member":
      return { ...part, value: readOnce(part.value) };
    default:
      return assertNever(part);
  }
}

function readField(field: SentField): SentField {
  return { ...field, value: readOnce(field.value) };
}

function readMultipart(part: MultipartPart): MultipartPart {
  switch (part.kind) {
    case "field":
      return { ...part, field: readField(part.field) };
    case "file":
      return { ...part, value: readOnce(part.value) };
    default:
      return assertNever(part);
  }
}

function readOnce(read: ValueRead): ValueRead {
  switch (read.kind) {
    case "nothing":
      return read;
    case "held":
      return { kind: "held", value: copied(read.value) };
    default:
      return assertNever(read);
  }
}

function copied(value: unknown): unknown {
  return typeof value === "object" && value !== null ? structuredClone(value) : value;
}

function partSent(part: MultipartPart): boolean {
  switch (part.kind) {
    case "field":
      return part.field.when;
    case "file":
      return part.when;
    default:
      return assertNever(part);
  }
}

function without(holder: unknown, path: readonly string[]): unknown {
  const [step, ...past] = path;
  if (step === undefined || typeof holder !== "object" || holder === null || !Object.hasOwn(holder, step)) return holder;
  const copy = shallowCopy(holder);
  if (past.length === 0) Reflect.deleteProperty(copy, step);
  else Reflect.set(copy, step, without(Reflect.get(holder, step), past));
  return copy;
}

function shallowCopy(holder: object): object {
  return Array.isArray(holder) ? [...(holder as readonly unknown[])] : { ...holder };
}

function withEnum(holder: unknown, member: SentEnum): unknown {
  return replaced(holder, member.path, held => (held === undefined || held === null ? held : enumJson(held, member.form, member.name)));
}

function replaced(holder: unknown, path: readonly string[], replace: (held: unknown) => unknown): unknown {
  const [step, ...past] = path;
  if (step === undefined) return replace(holder);
  if (typeof holder !== "object" || holder === null || !Object.hasOwn(holder, step)) return holder;
  const copy = shallowCopy(holder);
  Reflect.set(copy, step, replaced(Reflect.get(holder, step), past, replace));
  return copy;
}

interface FormWriting {
  readonly zone: TimeZone;
  readonly place: TextPlace;
  readonly request: object;
  readonly token: { readonly name: string; readonly value: string } | undefined;
}

const noInputs: SentInputs = { container: { kind: "none" }, individual: [] };

function bodyOf(body: SentBody, headers: Headers, writing: FormWriting): BodyInit | null {
  switch (body.kind) {
    case "none":
      return null;
    case "json": {
      const value = withContainer(body.enums.reduce<unknown>((sent, member) => withEnum(sent, member), body.value), body.inputs, writing.zone);
      refuseFiles(value);
      headers.set("Content-Type", "application/json");
      return JSON.stringify(value);
    }
    case "urlEncoded": {
      const form = new URLSearchParams();
      appendHidden(form, body.inputs, withTheToken(body.fields.map(field => field.name), writing.token), writing.request);
      appendFields(form, body.fields, writing.zone, writing.place, writing.request);
      appendInputs(form, body.inputs, writing.zone, writing.place, writing.request);
      if (writing.token !== undefined) form.set(writing.token.name, writing.token.value);
      return form;
    }
    case "multipart": {
      const form = new FormData();
      appendHidden(form, body.inputs, withTheToken(body.parts.map(partName), writing.token), writing.request);
      for (const part of body.parts) appendPart(form, part, writing);
      appendInputs(form, body.inputs, writing.zone, writing.place, writing.request);
      if (writing.token !== undefined) form.set(writing.token.name, writing.token.value);
      return form;
    }
    case "text": {
      const text = held(body.value);
      if (typeof text !== "string") throw new Stop("The request's text body must hold text.");
      return text;
    }
    case "file": {
      const file = held(body.value);
      if (!isABlob(file)) throw new Stop("The request's file body must hold a file.");
      return file;
    }
    default:
      return assertNever(body);
  }
}

function appendFields(form: URLSearchParams | FormData, fields: readonly SentField[], zone: TimeZone, place: TextPlace, request: object): void {
  for (const field of fields) {
    const texts = fieldTexts(field, zone, place);
    for (const text of texts) form.append(field.name, text);
    if (texts.length > 0) write(request, field.path, recorded(held(field.value), field.form, field.name, zone));
  }
}

function appendInputs(form: URLSearchParams | FormData, inputs: SentInputs, zone: TimeZone, place: TextPlace, request: object): void {
  const container = inputs.container;
  if (container.kind !== "captured") return;
  const fielded = container.inputs.filter(input => setInput(form, input, containerBody(container).members, zone, place, request));
  for (const input of fielded) refuseAPositionPastAFieldlessOne(fielded, input, container.id);
}

function refuseAPositionPastAFieldlessOne(fielded: readonly SentInput[], input: SentInput, containerId: string): void {
  input.path.forEach((step, at) => {
    if (typeof step !== "number") return;
    const list = input.path.slice(0, at);
    for (let position = 0; position < step; position += 1) {
      const item = [...list, position];
      if (fielded.some(other => item.every((held, index) => other.path[index] === held))) continue;
      throw new Stop("Input '" + input.entry.binding.name + "' writes position " + String(step) + " of a list inside container '" + containerId +
        "', and no input inside it sends a field of position " + String(position) + ", so the endpoint's list would end before it on both hosts.");
    }
  });
}

function appendHidden(form: URLSearchParams | FormData, inputs: SentInputs, sentNames: readonly string[], request: object): void {
  const container = inputs.container;
  if (container.kind !== "captured") return;
  const sent = new Set([...sentNames, ...sentInputs(inputs).map(input => input.name)].map(ordinalUpper));
  for (const hidden of containerBody(container).hidden) {
    if (sent.has(ordinalUpper(hidden.name))) continue;
    form.append(hidden.name, hidden.value);
    const path = namedSteps(hidden.name);
    if (!holds(request, path)) write(request, path, hidden.value);
  }
}

function withTheToken(names: readonly string[], token: FormWriting["token"]): readonly string[] {
  return token === undefined ? names : [...names, token.name];
}

function partName(part: MultipartPart): string {
  switch (part.kind) {
    case "field":
      return part.field.name;
    case "file":
      return part.name;
    default:
      return assertNever(part);
  }
}

function containerBody(container: CapturedContainerCapture): ContainerBody {
  return container.body as ContainerBody;
}

function setInput(form: URLSearchParams | FormData, input: SentInput, members: unknown, zone: TimeZone, place: TextPlace, request: object): boolean {
  const path = input.path;
  form.delete(input.name);
  if (!holds(members, path)) {
    leaveOut(request, recordPath(input));
    return false;
  }
  const value = readAt(members, path);
  const sent = input.sent;
  switch (sent.kind) {
    case "files":
      return appendFiles(form, input.name, value) > 0;
    case "field":
    case "enum": {
      const field: SentField = { name: input.name, path: [], value: { kind: "held", value }, form: sent.form, whenNothing: sent.whenNothing, when: true };
      const texts = fieldTexts(field, zone, place);
      for (const text of texts) form.append(input.name, text);
      write(request, recordPath(input), recorded(value, sent.form, input.name, zone));
      return texts.length > 0;
    }
    default:
      return assertNever(sent);
  }
}

function recordPath(input: SentInput): readonly PathStep[] {
  return namedParts(input.name).map(({ text }, at) => {
    const sent = input.path[at];
    return typeof sent === "number" ? sent : text;
  });
}

function namedSteps(name: string): readonly PathStep[] {
  return namedParts(name).map(({ text, position }) => (position && /^\d+$/u.test(text) ? Number(text) : text));
}

function namedParts(name: string): readonly { readonly text: string; readonly position: boolean }[] {
  const parts: { readonly text: string; readonly position: boolean }[] = [];
  let at = 0;
  while (at < name.length) {
    const position = name.charAt(at) === "[";
    if (position || parts.length > 0) at += 1;
    const start = at;
    while (at < name.length && !endsStep(name.charAt(at), position)) at += 1;
    parts.push({ text: name.slice(start, at), position });
    if (position) at += 1;
  }
  return parts;
}

function endsStep(character: string, position: boolean): boolean {
  return position ? character === "]" : character === "." || character === "[";
}

function appendFiles(form: URLSearchParams | FormData, name: string, value: unknown): number {
  if (value === undefined || value === null) return 0;
  const files = Array.isArray(value) ? value as readonly unknown[] : [value];
  for (const file of files) {
    if (!isAFile(file)) throw new Stop("The request's file input '" + name + "' must hold a file in each item.");
    if (form instanceof URLSearchParams) throw new Stop("The request's file input '" + name + "' holds a file, which is sent only in multipart form data.");
    form.append(name, file);
  }
  return files.length;
}

function withContainer(value: unknown, inputs: SentInputs, zone: TimeZone): unknown {
  const container = inputs.container;
  if (container.kind !== "captured") return value;
  const members: unknown = containerBody(container).members;
  const merged = typeof value === "object" && value !== null ? structuredClone(value) : {};
  for (const input of container.inputs) {
    const path = input.path;
    const member = holds(members, path) ? jsonMember(readAt(members, path), input.sent, input.name, zone) : undefined;
    if (member === undefined) leaveOut(merged, path);
    else write(merged, path, member);
  }
  return merged;
}

function jsonMember(value: unknown, sent: InputSent, name: string, zone: TimeZone): unknown {
  switch (sent.kind) {
    case "files":
      return value;
    case "field":
      return value === undefined || value === null ? nothingInJson(sent.whenNothing) : fieldJson(value, sent.form, name, zone);
    case "enum":
      return value === undefined || value === null ? nothingInJson(sent.whenNothing) : enumJson(value, sent.json, name);
    default:
      return assertNever(sent);
  }
}

function nothingInJson(whenNothing: WhenNothing): null | undefined {
  switch (whenNothing) {
    case "leave":
      return undefined;
    case "empty":
      return null;
    default:
      return assertNever(whenNothing);
  }
}

function fieldJson(value: unknown, form: WireForm, name: string, zone: TimeZone): unknown {
  switch (form.kind) {
    case "date":
    case "instant":
      return scalarText(value, form, name, zone, invariantPlace);
    case "list": {
      if (!Array.isArray(value)) throw new Stop("The request's member '" + name + "' must hold a list.");
      const { item, itemWhenNothing } = form;
      return Array.from(value as readonly unknown[], held => (held === undefined || held === null ? itemNothingInJson(itemWhenNothing, name) : fieldJson(held, item, name, zone)));
    }
    case "text":
    case "number":
    case "boolean":
    case "written":
    case "enum":
    case "flags":
      return value;
    default:
      return assertNever(form);
  }
}

function itemNothingInJson(whenNothing: SentItemWhenNothing, name: string): null {
  switch (whenNothing) {
    case "empty":
      return null;
    case "stop":
      throw new Stop("The request's member '" + name + "' must hold a list whose items all hold values.");
    default:
      return assertNever(whenNothing);
  }
}

function holds(holder: unknown, path: readonly PathStep[]): boolean {
  let current = holder;
  for (const step of path) {
    if (typeof current !== "object" || current === null || !Object.hasOwn(current, step)) return false;
    current = Reflect.get(current, step);
  }
  return true;
}

function readAt(holder: unknown, path: readonly PathStep[]): unknown {
  let current = holder;
  for (const step of path) {
    if (typeof current !== "object" || current === null) return undefined;
    current = Reflect.get(current, step);
  }
  return current;
}

function appendPart(form: FormData, part: MultipartPart, writing: FormWriting): void {
  switch (part.kind) {
    case "field":
      appendFields(form, [part.field], writing.zone, writing.place, writing.request);
      return;
    case "file": {
      const files = held(part.value);
      if (files === undefined || files === null) return;
      for (const file of files as readonly unknown[]) {
        if (!isAFile(file)) throw new Stop("The request's file part '" + part.name + "' must hold a file in each item.");
        form.append(part.name, file);
      }
      return;
    }
    default:
      assertNever(part);
  }
}

function refuseFiles(value: unknown): void {
  if (isABlob(value)) throw new Stop("The request's JSON body holds a file, which is sent only in form data or as the whole body.");
  if (Array.isArray(value)) {
    for (const item of value as readonly unknown[]) refuseFiles(item);
    return;
  }
  if (typeof value === "object" && value !== null) for (const member of Object.values(value)) refuseFiles(member);
}

function sentInputs(capture: SentInputs): readonly SentInput[] {
  const inputs: SentInput[] = [];
  switch (capture.container.kind) {
    case "none":
      break;
    case "missing":
      throw new Stop("The request's container '" + capture.container.id + "' is missing.");
    case "captured":
      inputs.push(...capture.container.inputs);
      break;
    default:
      assertNever(capture.container);
  }
  for (const individual of capture.individual) {
    switch (individual.kind) {
      case "missing":
        throw new Stop("The request's input '" + individual.id + "' for '" + individual.name + "' is missing.");
      case "captured":
        inputs.push(individual.input);
        break;
      case "leftOut":
        break;
      default:
        assertNever(individual);
    }
  }
  return inputs;
}

function routeTemplate(parts: readonly PathPart[]): string {
  const written = parts.map(templateText).join("");
  const origin = /^https?:\/\/[^/]*/iu.exec(written);
  if (origin === null) return written;
  const path = written.slice(origin[0].length);
  return path === "" ? "/" : path;
}

function templateText(part: PathPart): string {
  switch (part.kind) {
    case "text":
      return part.text;
    case "member":
      return "{" + part.name + "}";
    default:
      return assertNever(part);
  }
}

function pathText(part: PathPart, zone: TimeZone, request: object): string {
  switch (part.kind) {
    case "text":
      return part.text;
    case "member": {
      const value = held(part.value);
      const text = value === undefined || value === null ? "" : scalarText(value, part.form, part.name, zone, invariantPlace);
      if (text === "" || text.includes("/") || text === "." || text === "..") {
        throw new Stop("The request's path member '" + part.name + "' must hold nonempty text with no '/' and be neither '.' nor '..'.");
      }
      write(request, [part.name], recorded(value, part.form, part.name, zone));
      try {
        return encodeURIComponent(text).replace(/[!'()*]/gu, character => "%" + character.charCodeAt(0).toString(16).toUpperCase());
      } catch {
        throw new Stop("The request's path member '" + part.name + "' is not valid Unicode text.");
      }
    }
    default:
      return assertNever(part);
  }
}

function appendHeader(headers: Headers, header: SentHeader, zone: TimeZone): void {
  const value = held(header.value);
  if (value === undefined || value === null) return;
  const text = scalarText(value, header.form, header.name, zone, invariantPlace);
  for (const character of text) {
    const code = character.charCodeAt(0);
    if (code !== 9 && (code < 32 || code > 126)) {
      throw new Stop("The request's header '" + header.name + "' must hold visible US-ASCII, spaces or tabs.");
    }
  }
  headers.append(header.name, text);
}

function recorded(value: unknown, form: WireForm, name: string, zone: TimeZone): unknown {
  if (value === undefined || value === null) return null;
  switch (form.kind) {
    case "enum":
    case "flags":
      return scalarText(value, form, name, zone, invariantPlace);
    case "list":
      return Array.isArray(value) ? Array.from(value as readonly unknown[], item => recorded(item, form.item, name, zone)) : snapshot(value);
    case "text":
    case "number":
    case "boolean":
    case "written":
    case "date":
    case "instant":
      return snapshot(value);
    default:
      return assertNever(form);
  }
}

function snapshot(value: unknown): unknown {
  if (value === undefined || value === null) return null;
  if (Array.isArray(value)) return Array.from(value as readonly unknown[], snapshot);
  return structuredClone(value);
}

function leaveOut(holder: object, path: readonly PathStep[]): void {
  const last = path.at(-1);
  if (typeof last !== "string") return;
  const parent = readAt(holder, path.slice(0, -1));
  if (typeof parent === "object" && parent !== null && !Array.isArray(parent)) Reflect.deleteProperty(parent, last);
}

function write(holder: object, path: readonly PathStep[], value: unknown): void {
  const [step, ...past] = path;
  if (step === undefined) return;
  if (past.length === 0) {
    Object.defineProperty(holder, step, { value, enumerable: true, writable: true, configurable: true });
    return;
  }
  const held: unknown = Object.hasOwn(holder, step) ? Reflect.get(holder, step) : undefined;
  const child = typeof held === "object" && held !== null ? held : typeof past[0] === "number" ? [] : {};
  Object.defineProperty(holder, step, { value: child, enumerable: true, writable: true, configurable: true });
  write(child, past, value);
}
