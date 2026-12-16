import { describe, expect, test } from "vitest";
import { captureBusy, prepare as prepareChecked, sentParts } from "./index";

type Send = Parameters<typeof prepareChecked>[0];
type Field = Send["query"]["fields"][number];
type Form = Field["form"];
type Zone = Parameters<typeof prepareChecked>[1];
type Culture = Parameters<typeof prepareChecked>[2];
type Body = Send["body"];

const prepare = (send: Send, zone: Zone, culture: Culture) => prepareChecked(send, zone, culture, captureBusy(send.busy));
const clock: Zone = { kind: "clock" };
const enUs: Culture = { name: "en-US", collation: "en-US", decimal: ".", group: ",", negative: "-", positive: "+", hyphen: true, integer: { group: false, exponent: false }, fraction: { group: true, exponent: true } };
const deDe: Culture = { ...enUs, name: "de-DE", collation: "de-DE", decimal: ",", group: "." };
const svSe: Culture = { ...enUs, name: "sv-SE", collation: "sv-SE", decimal: ",", group: "\u{a0}", negative: "\u{2212}" };
const emptyInputs: Send["query"]["inputs"] = { container: { kind: "none" }, individual: [] };
const get = (fields: readonly Field[] = []): Send => ({
  method: "GET",
  url: { parts: [{ kind: "text", text: "/Residents" }], query: "" },
  query: { fields, inputs: emptyInputs },
  body: { kind: "none" },
  headers: [],
  antiforgery: { kind: "none" },
  retry: { kind: "none" },
  busy: { kind: "none" },
  respondedJson: false,
  contracts: [],
});
const field = (name: string, value: unknown, form: Form, whenNothing: Field["whenNothing"] = "leave"): Field => ({
  name, path: [name], value: { kind: "held", value }, form, whenNothing, when: true,
});
const care: Extract<Form, { kind: "flags" }> = {
  kind: "flags",
  values: [
    { held: "weekend", name: "Weekend", number: 96 },
    { held: "sun", name: "Sun", number: 64 },
    { held: "sat", name: "Sat", number: 32 },
    { held: "mon", name: "Mon", number: 1 },
    { held: "none", name: "None", number: 0 },
  ],
};

describe("when a bodyless request reaches Guard, its wire follows D9 and schema.md", () => {
  test("PathSegmentsAndQueryEncoding: fills every segment and keeps the URL's own query before encoded fields", () => {
    const send: Send = {
      ...get([field("Term", "a b+c&d", { kind: "text" }), field("Beds", 12.5, { kind: "number" }), field("Open", false, { kind: "boolean" })]),
      url: {
        parts: [
          { kind: "text", text: "/Wards/" },
          { kind: "member", name: "Ward", value: { kind: "held", value: "Éast !'()*" }, form: { kind: "text" } },
          { kind: "text", text: "/Residents/" },
          { kind: "member", name: "Id", value: { kind: "held", value: 7 }, form: { kind: "number" } },
        ],
        query: "fixed=a%20b&keep=%2f",
      },
    };
    const prepared = prepare(send, clock, enUs);
    expect(prepared.url).toBe("/Wards/%C3%89ast%20%21%27%28%29%2A/Residents/7?fixed=a%20b&keep=%2f&Term=a+b%2Bc%26d&Beds=12.5&Open=false");
    expect(prepared.request).toStrictEqual({ Ward: "Éast !'()*", Id: 7, Term: "a b+c&d", Beds: 12.5, Open: false });
  });

  test("RouteTemplate: an attempt is named by its path's template, each placeholder by its name, with neither its origin nor its query (D20.4, D20.5)", () => {
    const ward: Send["url"]["parts"][number] = { kind: "member", name: "Ward", value: { kind: "held", value: "East" }, form: { kind: "text" } };
    const onThePage = prepare({ ...get(), url: { parts: [{ kind: "text", text: "/Wards/" }, ward], query: "fixed=a" } }, clock, enUs);
    const elsewhere = prepare({ ...get(), url: { parts: [{ kind: "text", text: "https://pharmacy.example:8443/Stock/" }, ward], query: "" } }, clock, enUs);
    const bare = prepare({ ...get(), url: { parts: [{ kind: "text", text: "https://pharmacy.example" }], query: "" } }, clock, enUs);
    expect([onThePage.template, elsewhere.template, bare.template]).toStrictEqual(["/Wards/{Ward}", "/Stock/{Ward}", "/"]);
  });

  test("NothingBindsAsDeclared: leave omits a field, empty writes an empty field, and held null follows the same policy", () => {
    const missing: Field = { name: "Beds", path: ["Beds"], value: { kind: "nothing" }, form: { kind: "number" }, whenNothing: "leave", when: true };
    const send = get([
      missing,
      { ...missing, name: "Note", path: ["Note"], whenNothing: "empty", form: { kind: "text" } },
      field("Phone", null, { kind: "text" }, "empty"),
      field("Rooms", null, { kind: "list", item: { kind: "number" }, itemWhenNothing: "stop" }),
    ]);
    const prepared = prepare(send, clock, enUs);
    expect(prepared.url).toBe("/Residents?Note=&Phone=");
    expect(prepared.request).toStrictEqual({ Note: null, Phone: null });
  });

  test("ScalarWireForms: sends finite numbers invariantly, booleans and written text or numbers as held", () => {
    const prepared = prepare(get([
      field("Ratio", 0.00001, { kind: "number" }),
      field("Open", true, { kind: "boolean" }),
      field("Code", "007", { kind: "written" }),
      field("Count", 19, { kind: "written" }),
    ]), clock, enUs);
    expect(prepared.url).toBe("/Residents?Ratio=0.00001&Open=true&Code=007&Count=19");
  });

  test("EnumWireNames: maps the held form to its C# name, including a boolean held form", () => {
    const prepared = prepare(get([
      field("Choice", "high", { kind: "enum", values: [{ held: "low", name: "Minimum" }, { held: "high", name: "Maximum" }] }),
      field("Enabled", true, { kind: "enum", values: [{ held: false, name: "No" }, { held: true, name: "Yes" }] }),
    ]), clock, enUs);
    expect(prepared.url).toBe("/Residents?Choice=Maximum&Enabled=Yes");
  });

  test("FlagsUseTheExactSplit: splits text and numeric flags largest first and sends names smallest first beyond 32 bits", () => {
    const prepared = prepare(get([
      field("Care", "weekend, mon", care),
      field("Days", 97, { ...care, values: care.values.map(row => ({ ...row, held: row.number })) }),
      field("Large", 4_294_967_297, { kind: "flags", values: [{ held: 4_294_967_296, name: "High", number: 4_294_967_296 }, { held: 1, name: "Low", number: 1 }] }),
      field("Zero", "none", care),
    ]), clock, enUs);
    expect(prepared.url).toBe("/Residents?Care=Mon%2C+Weekend&Days=Mon%2C+Weekend&Large=Low%2C+High&Zero=None");
  });

  test("ItemNothingBindsAsDeclared: repeats a list key and keeps nullable items as empty fields", () => {
    const prepared = prepare(get([
      field("Shifts", ["day", null, undefined, "night"], { kind: "list", item: { kind: "enum", values: [{ held: "day", name: "Day" }, { held: "night", name: "Night" }] }, itemWhenNothing: "empty" }),
    ]), clock, enUs);
    expect(prepared.url).toBe("/Residents?Shifts=Day&Shifts=&Shifts=&Shifts=Night");
    expect(prepared.request).toStrictEqual({ Shifts: ["Day", null, null, "Night"] });
  });

  test("DateWire: dates keep wall fields, midnight omits time, and instants carry the offset of their own day", () => {
    const prepared = prepare(get([
      field("Day", new Date(2026, 0, 12), { kind: "date" }),
      field("Visit", new Date(2026, 0, 12, 9, 30, 0, 125), { kind: "date" }),
      field("Winter", new Date("2026-01-12T14:30:00Z"), { kind: "instant" }),
      field("Summer", new Date("2026-07-12T13:30:00Z"), { kind: "instant" }),
    ]), clock, enUs);
    expect(prepared.url).toBe("/Residents?Day=2026-01-12&Visit=2026-01-12T09%3A30%3A00.125&Winter=2026-01-12T09%3A30%3A00-05%3A00&Summer=2026-07-12T09%3A30%3A00-04%3A00");
  });

  test("InstantUsesTheViewsZone: a named zone overrides the browser clock and UTC writes Z", () => {
    const send = get([field("At", new Date("2026-01-12T00:00:00Z"), { kind: "instant" }), field("Day", new Date(2026, 0, 12), { kind: "date" })]);
    expect(prepare(send, { kind: "zone", id: "Asia/Kolkata" }, enUs).url).toBe("/Residents?At=2026-01-12T05%3A30%3A00%2B05%3A30&Day=2026-01-12");
    expect(prepare(send, { kind: "zone", id: "UTC" }, enUs).url).toBe("/Residents?At=2026-01-12T00%3A00%3A00Z&Day=2026-01-12");
  });

  test("HistoricalInstantStops: an instant whose zone's offset that day holds seconds stops the request, since no RFC 3339 offset writes it", () => {
    const send = get([field("At", new Date("1900-01-01T00:00:00Z"), { kind: "instant" })]);
    expect(() => prepare(send, { kind: "zone", id: "Europe/Paris" }, enUs))
      .toThrow("The request's instant falls at an offset with seconds in time zone 'Europe/Paris', which no RFC 3339 offset writes.");
    expect(prepare(get([field("At", new Date("1912-01-01T00:00:00Z"), { kind: "instant" })]), { kind: "zone", id: "Europe/Paris" }, enUs).url).toBe("/Residents?At=1912-01-01T00%3A00%3A00Z");
  });

  test("SentMembersUseTheirPaths: the request snapshot nests fields, keeps own names and does not share a sent list", () => {
    const beds = [2, 4];
    const prepared = prepare(get([
      { ...field("Lines[0].Beds", beds, { kind: "list", item: { kind: "number" }, itemWhenNothing: "stop" }), path: ["lines", 0, "beds"] },
      { ...field("Contact.Name", "Ada", { kind: "text" }), path: ["contact", "name"] },
      { ...field("Own", "kept", { kind: "text" }), path: ["__proto__", "own"] },
    ]), clock, enUs);
    beds.push(9);
    expect(prepared.request).toStrictEqual({ lines: [{ beds: [2, 4] }], contact: { name: "Ada" }, ["__proto__"]: { own: "kept" } });
    expect(prepared.url).toBe("/Residents?Lines%5B0%5D.Beds=2&Lines%5B0%5D.Beds=4&Contact.Name=Ada&Own=kept");
  });

  test("HeadersUseTheirWire: trims field whitespace, skips nothing and adds no header of its own", () => {
    const prepared = prepare({
      ...get(),
      headers: [
        { name: "X-Name", value: { kind: "held", value: " \tAda\t " }, form: { kind: "text" }, when: true },
        { name: "X-Count", value: { kind: "held", value: 2.5 }, form: { kind: "number" }, when: true },
        { name: "X-Missing", value: { kind: "nothing" }, form: { kind: "text" }, when: true },
        { name: "X-Null", value: { kind: "held", value: null }, form: { kind: "text" }, when: true },
      ],
    }, clock, enUs);
    expect([...prepared.headers]).toStrictEqual([["x-count", "2.5"], ["x-name", "Ada"]]);
  });

  test.each([undefined, null, "", "a/b", ".", ".."])("MissingPathValueStops: a path with %s stops before the send", value => {
    const send: Send = { ...get(), url: { parts: [{ kind: "text", text: "/Rooms/" }, { kind: "member", name: "Code", value: value === undefined ? { kind: "nothing" } : { kind: "held", value }, form: { kind: "text" } }], query: "" } };
    expect(() => prepare(send, clock, enUs)).toThrow("The request's path member 'Code' must hold nonempty text with no '/' and be neither '.' nor '..'.");
  });

  test.each([["...", "/Rooms/..."], ["B.12", "/Rooms/B.12"], [".a", "/Rooms/.a"]])("DotsInsideAPathValueAreSent: a path with %s fills its segment as written", (value, url) => {
    const send: Send = { ...get(), url: { parts: [{ kind: "text", text: "/Rooms/" }, { kind: "member", name: "Code", value: { kind: "held", value }, form: { kind: "text" } }], query: "" } };
    expect(prepare(send, clock, enUs).url).toBe(url);
  });

  test.each(["Zoë", "Ada\nHart", "Ada\rHart", "Ada\u007f"])("HeaderGuard: rejects %s outside the HTTP field value", value => {
    expect(() => prepare({ ...get(), headers: [{ name: "X-Applicant", value: { kind: "held", value }, form: { kind: "text" }, when: true }] }, clock, enUs))
      .toThrow("The request's header 'X-Applicant' must hold visible US-ASCII, spaces or tabs.");
  });

  test.each([
    field("Beds", "3", { kind: "number" }),
    field("Beds", Infinity, { kind: "number" }),
    field("Open", "true", { kind: "boolean" }),
    field("Name", 3, { kind: "text" }),
    field("Code", {}, { kind: "written" }),
    field("Day", new Date(NaN), { kind: "date" }),
    field("Beds", [1, null], { kind: "list", item: { kind: "number" }, itemWhenNothing: "stop" }),
    field("Beds", 1, { kind: "list", item: { kind: "number" }, itemWhenNothing: "stop" }),
  ])("WireGuard: refuses a present value outside $name's declared form", sent => {
    expect(() => prepare(get([sent]), clock, enUs)).toThrow("The request's member");
  });

  test("UnknownEnumStops: names the member and every accepted held form", () => {
    expect(() => prepare(get([field("Choice", "medium", { kind: "enum", values: [{ held: "low", name: "Minimum" }, { held: "high", name: "Maximum" }] })]), clock, enUs))
      .toThrow('The request\'s member \'Choice\' holds "medium"; its enum forms are "low", "high".');
  });

  test.each(["unknown", 97, "mon, unknown"])("FlagsGuard: refuses %s under text rows", held => {
    expect(() => prepare(get([field("Care", held, care)]), clock, enUs)).toThrow("The request's member 'Care'");
  });

  test.each([129, 0, 1.5, -1, 9_007_199_254_740_992, "1"])("FlagsGuard: refuses %s that numeric rows cannot split", held => {
    expect(() => prepare(get([field("Care", held, { kind: "flags", values: [{ held: 1, name: "Mon", number: 1 }] })]), clock, enUs))
      .toThrow("The request's member 'Care'");
  });

  test("MissingInputsStop: checks the captured absence of a container and an individual input", () => {
    expect(() => prepare({ ...get(), query: { fields: [], inputs: { container: { kind: "missing", id: "admission" }, individual: [] } } }, clock, enUs))
      .toThrow("The request's container 'admission' is missing.");
    expect(() => prepare({ ...get(), query: { fields: [], inputs: { container: { kind: "none" }, individual: [{ kind: "missing", id: "room", name: "Room" }] } } }, clock, enUs))
      .toThrow("The request's input 'room' for 'Room' is missing.");
  });
});

describe("when a request sends a body, D9.7 to D9.10, D9.16, D9.19, D9.21 and D9.22 write it", () => {
  const post = (body: Body, antiforgery: Send["antiforgery"] = { kind: "none" }): Send => ({ ...get(), method: "POST", body, antiforgery });
  const urlEncoded = (fields: readonly Field[]): Body => ({ kind: "urlEncoded", fields, inputs: emptyInputs });
  const multipart = (parts: Extract<Body, { kind: "multipart" }>["parts"]): Body => ({ kind: "multipart", parts, inputs: emptyInputs });
  const json = (held: unknown, enums: Extract<Body, { kind: "json" }>["enums"] = []): Body => ({ kind: "json", value: held, guarded: [], enums, inputs: emptyInputs });
  const sent = async (body: BodyInit | null): Promise<string> => new Response(body).text();

  test.each<Send["method"]>(["POST", "PUT", "DELETE"])("MethodsCarryTheirBodies: %s is sent as written, with no body when the plan carries none", method => {
    const prepared = prepare({ ...get(), method }, clock, enUs);
    expect(prepared.method).toBe(method);
    expect(prepared.body).toBeNull();
  });

  test("JsonBodySetsItsOwnType: one object, written by JSON.stringify under application/json", async () => {
    const prepared = prepare(post(json({ code: "A-7", beds: 2, open: true, ward: { name: "North" } })), clock, enUs);
    expect(prepared.headers.get("Content-Type")).toBe("application/json");
    expect(await sent(prepared.body)).toBe('{"code":"A-7","beds":2,"open":true,"ward":{"name":"North"}}');
  });

  test("NothingBindsAsDeclared: a value type or list that reads nothing is left out of JSON, a nullable is null, and form data leaves or empties it", async () => {
    expect(await sent(prepare(post(json({ beds: undefined, rooms: undefined, phone: null })), clock, enUs).body)).toBe('{"phone":null}');
    const missing: Field = { name: "Beds", path: ["Beds"], value: { kind: "nothing" }, form: { kind: "number" }, whenNothing: "leave", when: true };
    const form = prepare(post(urlEncoded([missing, { ...missing, name: "Phone", path: ["Phone"], form: { kind: "text" }, whenNothing: "empty" }])), clock, enUs);
    expect(await sent(form.body)).toBe("Phone=");
    expect(form.request).toStrictEqual({ Phone: null });
  });

  test("JsonEnumSentAsItsEndpointBindsIt: a held form is sent as its row's endpoint form, a list item by item, and nothing or null is left as it is (D9.13)", async () => {
    const shift = { kind: "enum", values: [{ held: 0, sent: "day" }, { held: 1, sent: "night" }] } as const;
    const enums = [
      { name: "Shift", path: ["shift"], form: shift },
      { name: "Rota.Shifts", path: ["rota", "shifts"], form: { kind: "list", item: shift, itemWhenNothing: "empty" } },
      { name: "Missing", path: ["missing"], form: shift },
      { name: "Cleared", path: ["cleared"], form: shift },
    ] as const;
    expect(await sent(prepare(post(json({ shift: 1, rota: { shifts: [0, null, 1] }, cleared: null }, enums)), clock, enUs).body))
      .toBe('{"shift":"night","rota":{"shifts":["day",null,"night"]},"cleared":null}');
  });

  test("JsonFlagsSentAsItsEndpointBindsIt: a held flags value is split and sent as its rows' texts joined, or as its number where its rows are numbers (D9.13)", async () => {
    const asTexts = { kind: "flags", values: care.values.map(row => ({ held: row.held, number: row.number, sent: row.name.toLowerCase() })) } as const;
    const asNumbers = { kind: "flags", values: care.values.map(row => ({ held: row.held, number: row.number, sent: row.number })) } as const;
    expect(await sent(prepare(post(json({ care: "mon, sat, sun" }, [{ name: "Care", path: ["care"], form: asTexts }])), clock, enUs).body))
      .toBe('{"care":"mon, weekend"}');
    expect(await sent(prepare(post(json({ care: "weekend, mon" }, [{ name: "Care", path: ["care"], form: asNumbers }])), clock, enUs).body))
      .toBe('{"care":97}');
  });

  test("JsonEnumUnlistedStops: a held form no row lists stops the request, naming the member and its forms (D9.13)", () => {
    const shift = { kind: "enum", values: [{ held: 0, sent: "day" }, { held: 1, sent: "night" }] } as const;
    expect(() => prepare(post(json({ shift: 2 }, [{ name: "Shift", path: ["shift"], form: shift }])), clock, enUs))
      .toThrow("The request's member 'Shift' holds 2; its enum forms are 0, 1.");
    expect(() => prepare(post(json({ shifts: [0, null] }, [{ name: "Shifts", path: ["shifts"], form: { kind: "list", item: shift, itemWhenNothing: "stop" } }])), clock, enUs))
      .toThrow("The request's member 'Shifts' must hold a list whose items all hold values.");
  });

  test("ObjectNothingBindsAsDeclared: an object that reads nothing is null in JSON and left out of form data", async () => {
    expect(await sent(prepare(post(json({ address: null })), clock, enUs).body)).toBe('{"address":null}');
    const address: Field = { name: "Address", path: ["Address"], value: { kind: "nothing" }, form: { kind: "text" }, whenNothing: "leave", when: true };
    expect(await sent(prepare(post(multipart([{ kind: "field", field: address }, { kind: "field", field: field("Ward", "North", { kind: "text" }) }])), clock, enUs).body))
      .not.toContain('name="Address"');
  });

  test("ItemNothingBindsAsDeclared: a nullable item in form data is an empty field, and a value or object item that reads nothing stops the request", async () => {
    const shifts = field("Shifts", ["Day", null], { kind: "list", item: { kind: "text" }, itemWhenNothing: "empty" });
    expect(await sent(prepare(post(urlEncoded([shifts])), clock, enUs).body)).toBe("Shifts=Day&Shifts=");
    expect(() => prepare(post(urlEncoded([field("Beds", [1, null], { kind: "list", item: { kind: "number" }, itemWhenNothing: "stop" })])), clock, enUs))
      .toThrow("The request's member 'Beds' must hold a list whose items all hold values.");
    expect(() => prepare(post(multipart([{ kind: "file", name: "Documents", value: { kind: "held", value: [null] }, when: true }])), clock, enUs))
      .toThrow("The request's file part 'Documents' must hold a file in each item.");
  });

  test("FormDataUsesTheViewsCulture: a number carries the culture's separator and a date its time, while the query stays invariant", async () => {
    const prepared = prepare({
      ...post(urlEncoded([field("Rate", 12.5, { kind: "number" }), field("Day", new Date(2026, 0, 12), { kind: "date" }), field("Visit", new Date(2026, 0, 12, 9, 30), { kind: "date" })])),
      query: { fields: [field("Rate", 12.5, { kind: "number" })], inputs: emptyInputs },
    }, clock, deDe);
    expect(prepared.url).toBe("/Residents?Rate=12.5");
    expect(await sent(prepared.body)).toBe("Rate=12%2C5&Day=2026-01-12T00%3A00%3A00&Visit=2026-01-12T09%3A30%3A00");
    expect(prepared.request).toStrictEqual({ Rate: 12.5, Day: new Date(2026, 0, 12), Visit: new Date(2026, 0, 12, 9, 30) });
  });

  test("a number goes into form data with the culture's signs and into the query as its invariant text, as both hosts bind them under sv-SE (D3.7, M2.X44002)", async () => {
    const prepared = prepare({
      ...post(urlEncoded([field("Rate", -2.5, { kind: "number" }), field("Tiny", -1e-7, { kind: "number" })])),
      query: { fields: [field("Rate", -2.5, { kind: "number" })], inputs: emptyInputs },
    }, clock, svSe);
    expect(prepared.url).toBe("/Residents?Rate=-2.5");
    expect(await sent(prepared.body)).toBe("Rate=%E2%88%922%2C5&Tiny=%E2%88%921e%E2%88%927");
  });

  test("MultipartSendsFieldsAndFiles: each field by its binding name and each file under its part's name with its own name", () => {
    const care = new File(["care plan"], "care plan \"v2\".pdf", { type: "application/pdf" });
    const scan = new File(["scan"], "Zoë.png", { type: "image/png" });
    const prepared = prepare(post(multipart([
      { kind: "field", field: field("Caption", "Plans", { kind: "text" }) },
      { kind: "file", name: "Documents", value: { kind: "held", value: [care, scan] }, when: true },
      { kind: "file", name: "Photo", value: { kind: "nothing" }, when: true },
    ])), clock, enUs);
    const form = prepared.body as FormData;
    expect(form.get("Caption")).toBe("Plans");
    expect(form.getAll("Documents").map(file => (file as File).name)).toStrictEqual(['care plan "v2".pdf', "Zoë.png"]);
    expect(form.has("Photo")).toBe(false);
  });

  test("FileOnlyInFormData: a file in a JSON body or a query stops the request, and form data or the whole body sends it", () => {
    const photo = new File(["photo"], "photo.png", { type: "image/png" });
    expect(() => prepare(post(json({ resident: { photo } })), clock, enUs)).toThrow("The request's JSON body holds a file, which is sent only in form data or as the whole body.");
    expect(() => prepare(get([field("Photo", photo, { kind: "text" })]), clock, enUs)).toThrow("The request's member 'Photo' must hold text.");
    const whole = prepare(post({ kind: "file", value: { kind: "held", value: photo }, inputs: emptyInputs }), clock, enUs);
    expect(whole.body).toBe(photo);
    expect(whole.headers.has("Content-Type")).toBe(false);
    expect((prepare(post(multipart([{ kind: "file", name: "Photo", value: { kind: "held", value: [photo] }, when: true }])), clock, enUs).body as FormData).get("Photo")).toBe(photo);
  });

  test("TextBodyIsOneValue: a text is the whole body, and the empty text C# writes for one that reads nothing is sent empty", async () => {
    expect(await sent(prepare(post({ kind: "text", value: { kind: "held", value: "Night round done" }, inputs: emptyInputs }), clock, enUs).body)).toBe("Night round done");
    expect(await sent(prepare(post({ kind: "text", value: { kind: "held", value: "" }, inputs: emptyInputs }), clock, enUs).body)).toBe("");
  });

  test("EnumThroughAListPosition: an enum past a list position is written in its endpoint's form inside its item", async () => {
    const shift: Extract<Body, { kind: "json" }>["enums"][number] = { name: "Items[1].Shift", path: ["items", "1", "shift"], form: { kind: "enum", values: [{ held: 1, sent: "day" }, { held: 2, sent: "night" }] } };
    expect(await sent(prepare(post(json({ items: [{ shift: 1 }, { shift: 2 }] }, [shift])), clock, enUs).body)).toBe('{"items":[{"shift":1},{"shift":"night"}]}');
  });

  test("an object made on File's or Blob's prototype is no file, so a part, a file body and a JSON body tell it from one", () => {
    const madeUp: unknown = Object.create(File.prototype);
    expect(() => prepare(post(multipart([{ kind: "file", name: "Photo", value: { kind: "held", value: [madeUp] }, when: true }])), clock, enUs)).toThrow("The request's file part 'Photo' must hold a file in each item.");
    expect(() => prepare(post({ kind: "file", value: { kind: "held", value: Object.create(Blob.prototype) }, inputs: emptyInputs }), clock, enUs)).toThrow("The request's file body must hold a file.");
    expect(prepare(post(json({ resident: { photo: { name: "photo.png" } } })), clock, enUs).body).toBe('{"resident":{"photo":{"name":"photo.png"}}}');
  });

  test("FileBodyHoldsAFile: a file body that reads nothing or holds null stops the request, as one that holds no file does", () => {
    expect(() => prepare(post({ kind: "file", value: { kind: "nothing" }, inputs: emptyInputs }), clock, enUs)).toThrow("The request's file body must hold a file.");
    expect(() => prepare(post({ kind: "file", value: { kind: "held", value: null }, inputs: emptyInputs }), clock, enUs)).toThrow("The request's file body must hold a file.");
  });

  test("AntiforgeryTakesItsPlace: the header place sets the header, and the field place sets the one field of a URL-encoded or multipart body", async () => {
    const header = prepare(post(json({}), { kind: "token", value: "tok-1", place: { kind: "header", name: "RequestVerificationToken" } }), clock, enUs);
    expect(header.headers.get("RequestVerificationToken")).toBe("tok-1");
    const inField = { kind: "token", value: "tok-2", place: { kind: "field", name: "__RequestVerificationToken" } } as const;
    expect(await sent(prepare(post(urlEncoded([]), inField), clock, enUs).body)).toBe("__RequestVerificationToken=tok-2");
    const held = prepare(post(multipart([{ kind: "field", field: field("__RequestVerificationToken", "stale", { kind: "text" }) }]), inField), clock, enUs);
    expect((held.body as FormData).getAll("__RequestVerificationToken")).toStrictEqual(["tok-2"]);
    expect(header.headers.has("__RequestVerificationToken")).toBe(false);
  });
});

type Captured = Extract<Send["query"]["inputs"]["container"], { kind: "captured" }>;
type Binding = Captured["inputs"][number]["entry"]["binding"];
type InputSent = Captured["inputs"][number]["sent"];
const asField = (form: Extract<InputSent, { kind: "field" }>["form"]): InputSent => ({ kind: "field", form, whenNothing: "empty", whenBlank: "send" });
const notValidFor = (member: string): Binding["binderMessage"] => ({ before: "The value '", after: "' is not valid for " + member + ".", past: "' is not valid for " + member + "." });
const bound = (name: string, path: Binding["path"], shape: Extract<Binding["converted"]["shape"], { kind: "nullable" }>["inner"], sent: InputSent): Captured["inputs"][number] => ({
  name,
  path,
  entry: {
    id: "Intake__" + name,
    binding: {
      name, path, committed: "change", invalidClass: "invalid", message: "", binderMessage: notValidFor(name),
      converted: { kind: "as", expr: { kind: "lit", value: null }, shape: { kind: "nullable", inner: shape } }, blank: { kind: "lit", value: null }, sent: { kind: "lit", value: null },
    },
  },
  sent,
  binderMessage: notValidFor(name),
});
const ward = bound("Ward", ["ward"], { kind: "string", date: "none", negativeZero: "0" }, asField({ kind: "text" }));
const beds = bound("Beds", ["beds"], { kind: "number", of: "integer", text: "invariant", overflow: "nothing", least: "-2147483648", most: "2147483647", precision: "double", binder: "int32" }, asField({ kind: "number" }));
const shiftRows = [{ held: 0, live: 0, number: 0 }, { held: 1, live: 1, number: 0 }] as const;
const shift = bound("Shift", ["shift"], { kind: "enum", flags: false, values: shiftRows }, {
  kind: "enum", form: { kind: "enum", values: [{ held: 0, name: "Day" }, { held: 1, name: "Night" }] },
  json: { kind: "enum", values: [{ held: 0, sent: "day" }, { held: 1, sent: "night" }] }, whenNothing: "leave", whenBlank: "send",
});
const due = bound("Due", ["due"], { kind: "date" }, { kind: "field", form: { kind: "date" }, whenNothing: "leave", whenBlank: "leave" });
type Hidden = readonly { readonly name: string; readonly value: string }[];
const container = (members: unknown, inputs: Captured["inputs"], hidden: Hidden = []): Send["query"]["inputs"] => ({ container: { kind: "captured", id: "intake", body: { members, hidden }, inputs }, individual: [] });
const post = (body: Body): Send => ({ ...get(), method: "POST", body });

describe("when a request sends a container or an input", () => {
  test("ContainerUnderItsBindingNames: a GET sends each framework input inside the container in its query, in its wire form", () => {
    const prepared = prepare({ ...get([field("Ward", "North", { kind: "text" })]), query: { fields: [field("Ward", "North", { kind: "text" })], inputs: container({ ward: "East", beds: 3 }, [ward, beds]) } }, clock, enUs);
    expect(prepared.url).toBe("/Residents?Ward=East&Beds=3");
    expect(prepared.inputs.map(input => input.name)).toStrictEqual(["Ward", "Beds"]);
  });

  test("ContainerInAnyBody: a JSON body holds the container's inputs over the members it sets, and multipart sends them as fields", () => {
    const json = prepare(post({ kind: "json", value: { ward: "North", room: "R4" }, guarded: [], enums: [], inputs: container({ ward: "East" }, [ward]) }), clock, enUs);
    expect(json.body).toBe("{\"ward\":\"East\",\"room\":\"R4\"}");
    const multipart = prepare(post({ kind: "multipart", parts: [], inputs: container({ beds: 2.5 }, [beds]) }), clock, deDe);
    expect([...(multipart.body as FormData).entries()]).toStrictEqual([["Beds", "2,5"]]);
  });

  test("AHiddenInputReachesAFormBodyAlone: a URL-encoded and a multipart body send the container's hidden inputs under their names, and a JSON body and a GET's query send none", async () => {
    const hidden: Hidden = [{ name: "Shift", value: "Night" }, { name: "Unit", value: "East" }];
    const form = prepare(post({ kind: "urlEncoded", fields: [], inputs: container({ ward: "North" }, [ward], hidden) }), clock, enUs);
    expect(await new Response(form.body).text()).toBe("Shift=Night&Unit=East&Ward=North");
    const multipart = prepare(post({ kind: "multipart", parts: [], inputs: container({ ward: "North" }, [ward], hidden) }), clock, enUs);
    expect([...(multipart.body as FormData).entries()]).toStrictEqual([["Shift", "Night"], ["Unit", "East"], ["Ward", "North"]]);
    const json = prepare(post({ kind: "json", value: {}, guarded: [], enums: [], inputs: container({ ward: "North" }, [ward], hidden) }), clock, enUs);
    expect(json.body).toBe("{\"ward\":\"North\"}");
    const query = prepare({ ...get(), query: { fields: [], inputs: container({ ward: "North" }, [ward], hidden) } }, clock, enUs);
    expect(query.url).toBe("/Residents?Ward=North");
  });

  test("AHiddenInputGivesWayToTheRequestsOwnMember: an input, a field, a part and the antiforgery field the request sends under a hidden input's name replace it, and a part whose condition failed replaces nothing", async () => {
    const hidden: Hidden = [{ name: "Ward", value: "South" }, { name: "Note", value: "hidden" }, { name: "__RequestVerificationToken", value: "view" }, { name: "Due", value: "hidden" }];
    const token: Send["antiforgery"] = { kind: "token", value: "plan", place: { kind: "field", name: "__RequestVerificationToken" } };
    const sent = prepare({ ...post({ kind: "urlEncoded", fields: [field("Note", "late", { kind: "text" })], inputs: container({ ward: "North" }, [ward, due], hidden) }), antiforgery: token }, clock, enUs);
    expect(await new Response(sent.body).text()).toBe("Note=late&Ward=North&__RequestVerificationToken=plan");
    const leftOut = prepare(sentParts({ ...post({ kind: "urlEncoded", fields: [{ ...field("Note", "late", { kind: "text" }), when: false }], inputs: container({}, [ward], hidden) }), antiforgery: token }), clock, enUs);
    expect(await new Response(leftOut.body).text()).toBe("Note=hidden&Due=hidden&__RequestVerificationToken=plan");
    const part = prepare(post({ kind: "multipart", parts: [{ kind: "field", field: field("Note", "late", { kind: "text" }) }], inputs: container({}, [], hidden) }), clock, enUs);
    expect([...(part.body as FormData).entries()]).toStrictEqual([["Ward", "South"], ["__RequestVerificationToken", "view"], ["Due", "hidden"], ["Note", "late"]]);
  });

  test("AHiddenInputGivesWayAsTheBinderComparesNames: a hidden input whose name .NET's ordinal ignore-case compare equates with the antiforgery field or a field the request sends gives way to it in a URL-encoded and a multipart body", async () => {
    const hidden: Hidden = [{ name: "__requestverificationtoken", value: "view" }, { name: "ς", value: "old" }, { name: "Shift", value: "Night" }];
    const token: Send["antiforgery"] = { kind: "token", value: "plan", place: { kind: "field", name: "__RequestVerificationToken" } };
    const form = prepare({ ...post({ kind: "urlEncoded", fields: [field("Σ", "new", { kind: "text" })], inputs: container({}, [], hidden) }), antiforgery: token }, clock, enUs);
    expect(await new Response(form.body).text()).toBe("Shift=Night&%CE%A3=new&__RequestVerificationToken=plan");
    const multipart = prepare({ ...post({ kind: "multipart", parts: [{ kind: "field", field: field("Σ", "new", { kind: "text" }) }], inputs: container({}, [], hidden) }), antiforgery: token }, clock, enUs);
    expect([...(multipart.body as FormData).entries()]).toStrictEqual([["Shift", "Night"], ["Σ", "new"], ["__RequestVerificationToken", "plan"]]);
  });

  test("InputSentByItsForm: an enum input is sent by its row's C# name in form data and by its JSON row in a JSON body, and a date in a JSON body as its wire text", async () => {
    const midnight = new Date(2026, 11, 1);
    const form = prepare(post({ kind: "urlEncoded", fields: [], inputs: container({ shift: 1, due: midnight }, [shift, due]) }), clock, enUs);
    expect(await new Response(form.body).text()).toBe("Shift=Night&Due=2026-12-01T00%3A00%3A00");
    const json = prepare(post({ kind: "json", value: {}, guarded: [], enums: [], inputs: container({ shift: 1, due: midnight }, [shift, due]) }), clock, enUs);
    expect(json.body).toBe("{\"shift\":\"night\",\"due\":\"2026-12-01\"}");
  });

  test("InputLeftOutWhereTheBodyLacksIt: an input the container's body does not hold sends no field and no JSON member", async () => {
    const form = prepare(post({ kind: "urlEncoded", fields: [], inputs: container({ ward: "East" }, [ward, due]) }), clock, enUs);
    expect(await new Response(form.body).text()).toBe("Ward=East");
    const json = prepare(post({ kind: "json", value: {}, guarded: [], enums: [], inputs: container({ ward: "East" }, [ward, due]) }), clock, enUs);
    expect(json.body).toBe("{\"ward\":\"East\"}");
  });

  test("FileOnlyInFormData: a file a container's input holds stops a GET or URL-encoded request that would send it", () => {
    const photo = bound("Photo", ["photo"], { kind: "file" }, { kind: "files" });
    const held = { photo: new File(["x"], "photo.png") };
    expect(() => prepare({ ...get(), query: { fields: [], inputs: container(held, [photo]) } }, clock, enUs))
      .toThrow(/^The request's file input 'Photo' holds a file, which is sent only in multipart form data\.$/);
    expect(() => prepare(post({ kind: "urlEncoded", fields: [], inputs: container(held, [photo]) }), clock, enUs))
      .toThrow(/^The request's file input 'Photo' holds a file, which is sent only in multipart form data\.$/);
  });

  test("MissingStopsAtTheGuard: a container or an input the page lacks stops the request where it is prepared", () => {
    expect(() => prepare({ ...get(), query: { fields: [], inputs: { container: { kind: "missing", id: "intake" }, individual: [] } } }, clock, enUs))
      .toThrow(/^The request's container 'intake' is missing\.$/);
    expect(() => prepare({ ...get(), query: { fields: [], inputs: { container: { kind: "none" }, individual: [{ kind: "missing", id: "Intake__Ward", name: "Ward" }] } } }, clock, enUs))
      .toThrow(/^The request's input 'Intake__Ward' for 'Ward' is missing\.$/);
  });
});

describe("when a part's condition reads false, D10.16 leaves the part out as if it were never gathered", () => {
  const guarded = (sent: Field, when: boolean): Field => ({ ...sent, when });
  const kept = field("Ward", "North", { kind: "text" });
  const leftOut = guarded(field("Note", "late", { kind: "text" }, "empty"), false);
  const header = (name: string, when: boolean): Send["headers"][number] => ({ name, value: { kind: "held", value: "yes" }, form: { kind: "text" }, when });

  test("FailedConditionLeavesThePartOut: a query field, a header, a form field and a file part whose condition failed are not sent, and their siblings are", async () => {
    const query = prepare(sentParts({ ...get([kept, leftOut]), headers: [header("X-Urgent", false), header("X-Ward", true)] }), clock, enUs);
    expect(query.url).toBe("/Residents?Ward=North");
    expect([...query.headers.keys()]).toEqual(["x-ward"]);
    expect(query.request).toEqual({ Ward: "North" });
    const urlEncoded = prepare(sentParts(post({ kind: "urlEncoded", fields: [kept, leftOut], inputs: emptyInputs })), clock, enUs);
    expect(await new Response(urlEncoded.body).text()).toBe("Ward=North");
    const scan = new File(["scan"], "scan.png");
    const multipart = prepare(sentParts(post({
      kind: "multipart",
      parts: [{ kind: "field", field: kept }, { kind: "field", field: leftOut }, { kind: "file", name: "Scan", value: { kind: "held", value: [scan] }, when: false }],
      inputs: emptyInputs,
    })), clock, enUs).body as FormData;
    expect([...multipart.keys()]).toEqual(["Ward"]);
  });

  test("HeldConditionSendsThePart: a part whose condition reads true is sent as it would be with no condition", async () => {
    const sent = prepare(sentParts(post({ kind: "urlEncoded", fields: [kept, guarded(leftOut, true)], inputs: emptyInputs })), clock, enUs);
    expect(await new Response(sent.body).text()).toBe("Ward=North&Note=late");
  });

  test("FailedConditionLeavesTheJsonMemberOut: the member and a holder only guarded members fill leave the value, and a held member and its siblings stay", () => {
    const value = { ward: "North", note: "late", address: { city: "Leeds" }, contact: { phone: "0113" } };
    const body = sentParts(post({
      kind: "json",
      value,
      guarded: [{ path: ["address"], when: false }, { path: ["note"], when: false }, { path: ["address", "city"], when: false }, { path: ["contact", "phone"], when: true }],
      enums: [], inputs: emptyInputs,
    })).body;
    expect(body.kind === "json" ? body.value : body.kind).toEqual({ ward: "North", contact: { phone: "0113" } });
    expect(value).toEqual({ ward: "North", note: "late", address: { city: "Leeds" }, contact: { phone: "0113" } });
  });

  test("FailedConditionThroughAListPosition: a member of a list item leaves its item, which keeps its place in its list", () => {
    const body = sentParts(post({
      kind: "json",
      value: { items: [{ name: "Aspirin", shift: 1 }, { name: "Saline", shift: 2 }] },
      guarded: [{ path: ["items", "0", "name"], when: false }, { path: ["items", "1", "name"], when: true }],
      enums: [], inputs: emptyInputs,
    })).body;
    expect(body.kind === "json" ? body.value : body.kind).toStrictEqual({ items: [{ shift: 1 }, { name: "Saline", shift: 2 }] });
  });

  test("LeftOutInputIsNotRecorded: an input whose condition failed is neither looked up nor among the inputs the request sent", () => {
    const prepared = prepare(sentParts({ ...get(), query: { fields: [], inputs: { container: { kind: "none" }, individual: [{ kind: "leftOut" }, { kind: "captured", input: ward }] } } }), clock, enUs);
    expect(prepared.inputs).toEqual([ward]);
  });
});
