export type JsonValue = string | number | boolean | null | readonly JsonValue[] | { readonly [key: string]: JsonValue };

export interface PlanDocument {
  readonly version: 7;
  readonly planId: string;
  readonly culture: Culture;
  readonly timeZone: TimeZone;
  readonly trace: Trace;
  readonly vendors: Readonly<Record<string, Vendor>>;
  readonly objects: Readonly<Record<string, Locator>>;
  readonly handlers: readonly Handler[];
}

export interface Culture {
  readonly name: string;
  readonly collation: string;
  readonly decimal: string;
  readonly group: string;
  readonly negative: string;
  readonly positive: string;
  readonly hyphen: boolean;
  readonly integer: NumberText;
  readonly fraction: NumberText;
}

export interface NumberText {
  readonly group: boolean;
  readonly exponent: boolean;
}

export type TimeZone = ClockTimeZone | ZoneTimeZone;

export interface ClockTimeZone {
  readonly kind: "clock";
}

export interface ZoneTimeZone {
  readonly kind: "zone";
  readonly id: string;
}

export type Trace = OffTrace | OnTrace;

export interface OffTrace {
  readonly kind: "off";
}

export interface OnTrace {
  readonly kind: "on";
  readonly traceparent: string;
  readonly tracestate: string;
  readonly console: boolean;
  readonly sources: readonly Source[];
}

export interface Source {
  readonly view: string;
  readonly line: number;
}

export interface Vendor {
  readonly locate: FnExpression;
  readonly listen: Listening;
}

export type Expression = LitExpression | ObjExpression | RefExpression | GetExpression | DataExpression | AsExpression | CallExpression | FnExpression | AnswerExpression | RecordExpression | ListExpression | OpExpression | SignalExpression;

export interface LitExpression {
  readonly kind: "lit";
  readonly value: JsonValue;
}

export interface ObjExpression {
  readonly kind: "obj";
  readonly id: string;
}

export interface RefExpression {
  readonly kind: "ref";
  readonly name: string;
}

export interface GetExpression {
  readonly kind: "get";
  readonly path: readonly PathStep[];
  readonly members: PathMembers;
  readonly target: Expression;
}

export type PathStep = string | number;

export type PathMembers = "required" | "optional" | "requiredIfHeld" | "optionalMember";

export interface DataExpression {
  readonly kind: "data";
  readonly path: readonly DataStep[];
  readonly target: Expression;
}

export interface DataStep {
  readonly name: string;
  readonly requires: readonly string[];
  readonly absent: Absence;
}

export type Absence = StartAbsence | NothingAbsence | UnboundAbsence;

export interface StartAbsence {
  readonly kind: "start";
  readonly value: JsonValue;
}

export interface NothingAbsence {
  readonly kind: "nothing";
}

export interface UnboundAbsence {
  readonly kind: "unbound";
}

export interface AsExpression {
  readonly kind: "as";
  readonly expr: Expression;
  readonly shape: Exclude<Shape, AnyShape>;
}

export type Shape = StringShape | NumberShape | BooleanShape | DateShape | InstantShape | FileShape | AnyShape | ArrayShape | NullableShape | ObjectShape | EnumShape;

export interface StringShape {
  readonly kind: "string";
  readonly date: DateMeaning;
  readonly negativeZero: string;
}

export type DateMeaning = "none" | "date" | "instant";

export interface NumberShape {
  readonly kind: "number";
  readonly of: NumberOf;
  readonly text: NumberCulture;
  readonly overflow: NumberOverflow;
  readonly least: string;
  readonly most: string;
  readonly precision: NumberPrecision;
  readonly binder: NumberBinder;
}

export type NumberOf = "integer" | "fraction";

export type NumberCulture = "view" | "invariant";

export type NumberOverflow = "nothing" | "infinity";

export type NumberPrecision = "double" | "single" | "half";

export type NumberBinder = "none" | "int8" | "uint8" | "int16" | "uint16" | "int32" | "uint32" | "int64" | "uint64" | "int128" | "uint128" | "floatingPoint" | "half" | "double" | "decimal";

export interface BooleanShape {
  readonly kind: "boolean";
}

export interface DateShape {
  readonly kind: "date";
}

export interface InstantShape {
  readonly kind: "instant";
  readonly from: DateMeaning;
}

export interface FileShape {
  readonly kind: "file";
}

export interface AnyShape {
  readonly kind: "any";
}

export interface ArrayShape {
  readonly kind: "array";
  readonly item: Shape;
}

export interface NullableShape {
  readonly kind: "nullable";
  readonly inner: Exclude<Shape, NullableShape>;
}

export interface ObjectShape {
  readonly kind: "object";
  readonly fields: Readonly<Record<string, FieldConversion>>;
}

export interface FieldConversion {
  readonly shape: Shape;
  readonly nothing: FieldNothing;
}

export type FieldNothing = "omit" | "null";

export interface EnumShape {
  readonly kind: "enum";
  readonly flags: boolean;
  readonly values: readonly LiveEnumValue[];
}

export interface LiveEnumValue {
  readonly held: string | number | boolean;
  readonly live: JsonValue;
  readonly number: number;
}

export interface CallExpression {
  readonly kind: "call";
  readonly path: readonly PathStep[];
  readonly members: PathMembers;
  readonly target: Expression;
  readonly args: readonly Expression[];
}

export interface FnExpression {
  readonly kind: "fn";
  readonly params: readonly string[];
  readonly body: Expression;
}

export interface AnswerExpression {
  readonly kind: "answer";
  readonly arguments: string;
  readonly body: Expression;
}

export interface RecordExpression {
  readonly kind: "record";
  readonly fields: readonly RecordField[];
}

export interface RecordField {
  readonly name: string;
  readonly value: Expression;
}

export interface ListExpression {
  readonly kind: "list";
  readonly items: readonly Expression[];
}

export type OpExpression = {
  readonly kind: "op";
  readonly op: "matches";
  readonly args: readonly [Expression, LitExpression];
} | {
  readonly kind: "op";
  readonly op: Exclude<Operator, "matches">;
  readonly args: readonly Expression[];
};

export type Operator = "eq" | "neq" | "lt" | "lte" | "gt" | "gte" | "and" | "or" | "not" | "coalesce" | "cond" | "nullableValue" | "nonNull" | "empty" | "matches" | "toArray" | "compareNumbers" | "compareOrdinal" | "compareBooleans" | "compareCulture" | "trim" | "trimStart" | "trimEnd" | "upperInvariant" | "lowerInvariant" | "upper" | "lower" | "upperTurkic" | "lowerTurkic" | "contains" | "startsWith" | "endsWith" | "nullOrEmpty" | "includes" | "sumInt" | "sumDouble" | "sumDecimal" | "eqDecimal" | "dateKey" | "wallKey" | "instantKey" | "dayKey" | "timeKey" | "spanKey" | "year" | "month" | "day" | "hour" | "minute" | "second" | "dayOfWeek" | "emailAddress" | "creditCard" | "url" | "precisionScale" | "inFlags";

export interface SignalExpression {
  readonly kind: "signal";
}

export type Listening = MethodListening | AssignmentListening | ReturnedListening;

export interface MethodListening {
  readonly kind: "method";
  readonly subscribe: string;
  readonly unsubscribe: string;
}

export interface AssignmentListening {
  readonly kind: "assignment";
}

export interface ReturnedListening {
  readonly kind: "returned";
  readonly subscribe: string;
}

export type Locator = ElementLocator | PluginLocator;

export interface ElementLocator {
  readonly kind: "element";
  readonly id: string;
  readonly vendor: string;
}

export interface PluginLocator {
  readonly kind: "plugin";
  readonly name: string;
  readonly key: string;
  readonly listen: Listening;
  readonly data: PluginData;
}

export type PluginData = NonePluginData | HubPluginData | StreamPluginData | ModelPluginData | FormPluginData;

export interface NonePluginData {
  readonly kind: "none";
}

export interface HubPluginData {
  readonly kind: "hub";
  readonly offer: boolean;
  readonly waits: readonly number[];
  readonly client: string;
}

export interface StreamPluginData {
  readonly kind: "stream";
  readonly offer: boolean;
}

export interface ModelPluginData {
  readonly kind: "model";
  readonly inputs: Readonly<Record<string, InputBinding>>;
  readonly containers: Readonly<Record<string, Container>>;
}

export interface InputBinding {
  readonly name: string;
  readonly path: readonly PathStep[];
  readonly converted: AsExpression;
  readonly blank: LitExpression;
  readonly sent: Expression;
  readonly committed: string;
  readonly invalidClass: string;
  readonly message: string;
  readonly binderMessage: BinderMessage;
}

export interface BinderMessage {
  readonly before: string;
  readonly after: string;
  readonly past: string;
}

export interface Container {
  readonly model: string;
  readonly prefix: FieldPrefix;
  readonly summary: string;
  readonly live: readonly [] | readonly [Live];
}

export interface FieldPrefix {
  readonly name: string;
  readonly path: readonly PathStep[];
}

export interface Live {
  readonly validator: string;
  readonly ruleSet: string;
  readonly body: Expression;
}

export interface FormPluginData {
  readonly kind: "form";
  readonly registration: Registration;
}

export interface Registration {
  readonly validator: string;
  readonly ruleSet: string;
  readonly start: JsonValue;
  readonly objects: readonly BoundObject[];
  readonly lists: readonly BoundList[];
  readonly whiteSpace: BoundWhiteSpace;
  readonly rules: RuleGroup;
}

export interface BoundObject {
  readonly path: readonly RegistrationStep[];
  readonly start: JsonValue;
  readonly json: BoundObjectJson;
}

export type RegistrationStep = PathStep | EachRegistrationStep;

export interface EachRegistrationStep {
  readonly kind: "each";
}

export type BoundObjectJson = "fill" | "replace";

export interface BoundList {
  readonly path: readonly RegistrationStep[];
  readonly item: JsonValue;
  readonly json: BoundListJson;
  readonly emptyField: BoundListEmptyField;
}

export type BoundListJson = "append" | "replace";

export type BoundListEmptyField = "null" | "emptyText";

export type BoundWhiteSpace = "empty" | "kept";

export interface RuleGroup {
  readonly path: readonly RegistrationStep[];
  readonly when: FnExpression;
  readonly fields: readonly RuleField[];
  readonly groups: readonly RuleGroup[];
}

export interface RuleField {
  readonly path: readonly RegistrationStep[];
  readonly tests: readonly RuleTest[];
}

export interface RuleTest {
  readonly check: FnExpression;
  readonly when: FnExpression;
  readonly message: string;
}

export interface Handler {
  readonly on: string;
  readonly path: readonly PathStep[];
  readonly event: string;
  readonly payload: readonly PathStep[];
  readonly members: PathMembers;
  readonly policy: Policy;
  readonly do: readonly Statement[];
}

export type Policy = "overlap" | "replace" | "skip";

export type Statement = SetStatement | DoStatement | LetStatement | IfStatement | AllStatement | RequestStatement | ListenStatement | StopStatement;

export interface SetStatement {
  readonly kind: "set";
  readonly path: readonly PathStep[];
  readonly members: SetMembers;
  readonly content: boolean;
  readonly target: Expression;
  readonly value: Expression;
}

export type SetMembers = "required" | "optional";

export interface DoStatement {
  readonly kind: "do";
  readonly await: boolean;
  readonly expr: Expression;
}

export interface LetStatement {
  readonly kind: "let";
  readonly name: string;
  readonly await: boolean;
  readonly binds: LetBinds;
  readonly expr: Expression;
}

export type LetBinds = "line" | "read";

export interface IfStatement {
  readonly kind: "if";
  readonly when: Expression;
  readonly then: readonly Statement[];
  readonly else: readonly Statement[];
}

export interface AllStatement {
  readonly kind: "all";
  readonly blocks: readonly (readonly Statement[])[];
}

export interface RequestStatement {
  readonly kind: "request";
  readonly argument: string;
  readonly reply: string;
  readonly send: Expression;
  readonly check: readonly Statement[];
  readonly layers: readonly Layer[];
  readonly success: Route;
  readonly statuses: readonly StatusRoute[];
  readonly otherwise: OtherwiseRoute;
  readonly chained: readonly Statement[];
}

export interface Layer {
  readonly whileLoading: readonly Statement[];
  readonly finally: readonly Statement[];
}

export interface Route {
  readonly kind: SuccessBody;
  readonly do: readonly Statement[];
}

export type SuccessBody = "none" | "json" | "text" | "html" | "file";

export interface StatusRoute {
  readonly status: 300 | 301 | 302 | 303 | 304 | 305 | 306 | 307 | 308 | 309 | 310 | 311 | 312 | 313 | 314 | 315 | 316 | 317 | 318 | 319 | 320 | 321 | 322 | 323 | 324 | 325 | 326 | 327 | 328 | 329 | 330 | 331 | 332 | 333 | 334 | 335 | 336 | 337 | 338 | 339 | 340 | 341 | 342 | 343 | 344 | 345 | 346 | 347 | 348 | 349 | 350 | 351 | 352 | 353 | 354 | 355 | 356 | 357 | 358 | 359 | 360 | 361 | 362 | 363 | 364 | 365 | 366 | 367 | 368 | 369 | 370 | 371 | 372 | 373 | 374 | 375 | 376 | 377 | 378 | 379 | 380 | 381 | 382 | 383 | 384 | 385 | 386 | 387 | 388 | 389 | 390 | 391 | 392 | 393 | 394 | 395 | 396 | 397 | 398 | 399 | 400 | 401 | 402 | 403 | 404 | 405 | 406 | 407 | 408 | 409 | 410 | 411 | 412 | 413 | 414 | 415 | 416 | 417 | 418 | 419 | 420 | 421 | 422 | 423 | 424 | 425 | 426 | 427 | 428 | 429 | 430 | 431 | 432 | 433 | 434 | 435 | 436 | 437 | 438 | 439 | 440 | 441 | 442 | 443 | 444 | 445 | 446 | 447 | 448 | 449 | 450 | 451 | 452 | 453 | 454 | 455 | 456 | 457 | 458 | 459 | 460 | 461 | 462 | 463 | 464 | 465 | 466 | 467 | 468 | 469 | 470 | 471 | 472 | 473 | 474 | 475 | 476 | 477 | 478 | 479 | 480 | 481 | 482 | 483 | 484 | 485 | 486 | 487 | 488 | 489 | 490 | 491 | 492 | 493 | 494 | 495 | 496 | 497 | 498 | 499 | 500 | 501 | 502 | 503 | 504 | 505 | 506 | 507 | 508 | 509 | 510 | 511 | 512 | 513 | 514 | 515 | 516 | 517 | 518 | 519 | 520 | 521 | 522 | 523 | 524 | 525 | 526 | 527 | 528 | 529 | 530 | 531 | 532 | 533 | 534 | 535 | 536 | 537 | 538 | 539 | 540 | 541 | 542 | 543 | 544 | 545 | 546 | 547 | 548 | 549 | 550 | 551 | 552 | 553 | 554 | 555 | 556 | 557 | 558 | 559 | 560 | 561 | 562 | 563 | 564 | 565 | 566 | 567 | 568 | 569 | 570 | 571 | 572 | 573 | 574 | 575 | 576 | 577 | 578 | 579 | 580 | 581 | 582 | 583 | 584 | 585 | 586 | 587 | 588 | 589 | 590 | 591 | 592 | 593 | 594 | 595 | 596 | 597 | 598 | 599;
  readonly kind: ErrorBody;
  readonly do: readonly Statement[];
}

export type ErrorBody = "none" | "json" | "text" | "html";

export interface OtherwiseRoute {
  readonly kind: OtherwiseBody;
  readonly do: readonly Statement[];
}

export type OtherwiseBody = "none" | "json";

export interface ListenStatement {
  readonly kind: "listen";
  readonly event: string;
  readonly listen: Listening;
  readonly release: Release;
  readonly payload: readonly PathStep[];
  readonly members: PathMembers;
  readonly policy: Policy;
  readonly payloadName: string;
  readonly argumentsName: string;
  readonly object: Expression;
  readonly do: readonly Statement[];
}

export type Release = LivingRelease | HeldRelease | LocatedRelease;

export interface LivingRelease {
  readonly kind: "living";
}

export interface HeldRelease {
  readonly kind: "held";
  readonly vendor: string;
  readonly element: readonly PathStep[];
}

export interface LocatedRelease {
  readonly kind: "located";
  readonly id: string;
}

export interface StopStatement {
  readonly kind: "stop";
  readonly reason: string;
}

export interface FormCheck {
  readonly registration: string;
  readonly body: CheckedBody;
  readonly inputs: readonly SentInput[];
  readonly place: FormPlace;
}

export interface CheckedBody {
  readonly format: BodyFormat;
  readonly value: EvaluatedValue;
}

export type BodyFormat = "none" | "json" | "urlEncoded" | "multipart" | "text" | "file";

export type EvaluatedValue = unknown;

export interface SentInput {
  readonly name: string;
  readonly path: readonly PathStep[];
  readonly entry: InputEntry;
  readonly sent: InputSent;
  readonly binderMessage: BinderMessage;
}

export interface InputEntry {
  readonly id: string;
  readonly binding: InputBinding;
}

export type InputSent = FieldInputSent | EnumInputSent | FilesInputSent;

export interface FieldInputSent {
  readonly kind: "field";
  readonly form: WireForm;
  readonly whenNothing: WhenNothing;
  readonly whenBlank: WhenBlank;
}

export type WireForm = TextScalarWireForm | NumberScalarWireForm | BooleanScalarWireForm | DateScalarWireForm | InstantScalarWireForm | WrittenScalarWireForm | EnumScalarWireForm | FlagsScalarWireForm | ListWireForm;

export interface TextScalarWireForm {
  readonly kind: "text";
}

export interface NumberScalarWireForm {
  readonly kind: "number";
}

export interface BooleanScalarWireForm {
  readonly kind: "boolean";
}

export interface DateScalarWireForm {
  readonly kind: "date";
}

export interface InstantScalarWireForm {
  readonly kind: "instant";
}

export interface WrittenScalarWireForm {
  readonly kind: "written";
}

export interface EnumScalarWireForm {
  readonly kind: "enum";
  readonly values: readonly EnumValue[];
}

export interface EnumValue {
  readonly held: string | number | boolean;
  readonly name: string;
}

export interface FlagsScalarWireForm {
  readonly kind: "flags";
  readonly values: readonly FlagValue[];
}

export interface FlagValue {
  readonly held: string | number | boolean;
  readonly name: string;
  readonly number: number;
}

export interface ListWireForm {
  readonly kind: "list";
  readonly item: ScalarWireForm;
  readonly itemWhenNothing: ItemWhenNothing;
}

export type ScalarWireForm = TextScalarWireForm | NumberScalarWireForm | BooleanScalarWireForm | DateScalarWireForm | InstantScalarWireForm | WrittenScalarWireForm | EnumScalarWireForm | FlagsScalarWireForm;

export type ItemWhenNothing = "empty" | "stop";

export type WhenNothing = "leave" | "empty";

export type WhenBlank = "send" | "leave" | "leaveUnlessAlone";

export interface EnumInputSent {
  readonly kind: "enum";
  readonly form: WireForm;
  readonly json: JsonForm;
  readonly whenNothing: WhenNothing;
  readonly whenBlank: WhenBlank;
}

export type JsonForm = EnumJsonForm | FlagsJsonForm | ListJsonForm;

export interface EnumJsonForm {
  readonly kind: "enum";
  readonly values: readonly JsonEnumValue[];
}

export interface JsonEnumValue {
  readonly held: string | number | boolean;
  readonly sent: JsonValue;
}

export interface FlagsJsonForm {
  readonly kind: "flags";
  readonly values: readonly JsonFlagValue[];
}

export interface JsonFlagValue {
  readonly held: string | number | boolean;
  readonly number: number;
  readonly sent: JsonValue;
}

export interface ListJsonForm {
  readonly kind: "list";
  readonly item: JsonForm;
  readonly itemWhenNothing: ItemWhenNothing;
}

export interface FilesInputSent {
  readonly kind: "files";
}

export interface FormPlace {
  readonly destination: FormDestination;
}

export type FormDestination = SummaryFormDestination | NoticeFormDestination;

export interface SummaryFormDestination {
  readonly kind: "summary";
  readonly containerId: string;
}

export interface NoticeFormDestination {
  readonly kind: "notice";
  readonly separator: string;
}

export interface HttpSend {
  readonly method: RequestMethod;
  readonly url: RequestUrl;
  readonly query: SentQuery;
  readonly body: SentBody;
  readonly headers: readonly SentHeader[];
  readonly antiforgery: Antiforgery;
  readonly retry: RetryPolicy;
  readonly busy: Busy;
  readonly respondedJson: boolean;
  readonly contracts: readonly RequestContract[];
}

export type RequestMethod = "GET" | "HEAD" | "OPTIONS" | "POST" | "PUT" | "DELETE";

export interface RequestUrl {
  readonly parts: readonly PathPart[];
  readonly query: string;
}

export type PathPart = TextPathPart | MemberPathPart;

export interface TextPathPart {
  readonly kind: "text";
  readonly text: string;
}

export interface MemberPathPart {
  readonly kind: "member";
  readonly name: string;
  readonly value: ValueRead;
  readonly form: ScalarWireForm;
}

export type ValueRead = NothingValueRead | HeldValueRead;

export interface NothingValueRead {
  readonly kind: "nothing";
}

export interface HeldValueRead {
  readonly kind: "held";
  readonly value: EvaluatedValue;
}

export interface SentQuery {
  readonly fields: readonly SentField[];
  readonly inputs: SentInputs;
}

export interface SentField {
  readonly name: string;
  readonly path: readonly PathStep[];
  readonly value: ValueRead;
  readonly form: WireForm;
  readonly whenNothing: WhenNothing;
  readonly when: boolean;
}

export interface SentInputs {
  readonly container: ContainerCapture;
  readonly individual: readonly InputCapture[];
}

export type ContainerCapture = NoneContainerCapture | MissingContainerCapture | CapturedContainerCapture;

export interface NoneContainerCapture {
  readonly kind: "none";
}

export interface MissingContainerCapture {
  readonly kind: "missing";
  readonly id: string;
}

export interface CapturedContainerCapture {
  readonly kind: "captured";
  readonly id: string;
  readonly body: EvaluatedValue;
  readonly inputs: readonly SentInput[];
}

export type InputCapture = MissingInputCapture | CapturedInputCapture | LeftOutInputCapture;

export interface MissingInputCapture {
  readonly kind: "missing";
  readonly id: string;
  readonly name: string;
}

export interface CapturedInputCapture {
  readonly kind: "captured";
  readonly input: SentInput;
}

export interface LeftOutInputCapture {
  readonly kind: "leftOut";
}

export type SentBody = NoneSentBody | JsonSentBody | UrlEncodedSentBody | MultipartSentBody | TextSentBody | FileSentBody;

export interface NoneSentBody {
  readonly kind: "none";
}

export interface JsonSentBody {
  readonly kind: "json";
  readonly value: EvaluatedValue;
  readonly guarded: readonly GuardedMember[];
  readonly enums: readonly SentEnum[];
  readonly inputs: SentInputs;
}

export interface GuardedMember {
  readonly path: readonly string[];
  readonly when: boolean;
}

export interface SentEnum {
  readonly name: string;
  readonly path: readonly string[];
  readonly form: JsonForm;
}

export interface UrlEncodedSentBody {
  readonly kind: "urlEncoded";
  readonly fields: readonly SentField[];
  readonly inputs: SentInputs;
}

export interface MultipartSentBody {
  readonly kind: "multipart";
  readonly parts: readonly MultipartPart[];
  readonly inputs: SentInputs;
}

export type MultipartPart = FieldMultipartPart | FileMultipartPart;

export interface FieldMultipartPart {
  readonly kind: "field";
  readonly field: SentField;
}

export interface FileMultipartPart {
  readonly kind: "file";
  readonly name: string;
  readonly value: ValueRead;
  readonly when: boolean;
}

export interface TextSentBody {
  readonly kind: "text";
  readonly value: ValueRead;
  readonly inputs: SentInputs;
}

export interface FileSentBody {
  readonly kind: "file";
  readonly value: ValueRead;
  readonly inputs: SentInputs;
}

export interface SentHeader {
  readonly name: string;
  readonly value: ValueRead;
  readonly form: ScalarWireForm;
  readonly when: boolean;
}

export type Antiforgery = NoneAntiforgery | TokenAntiforgery;

export interface NoneAntiforgery {
  readonly kind: "none";
}

export interface TokenAntiforgery {
  readonly kind: "token";
  readonly value: string;
  readonly place: TokenPlace;
}

export type TokenPlace = HeaderTokenPlace | FieldTokenPlace;

export interface HeaderTokenPlace {
  readonly kind: "header";
  readonly name: string;
}

export interface FieldTokenPlace {
  readonly kind: "field";
  readonly name: string;
}

export type RetryPolicy = NoneRetryPolicy | StandardRetryPolicy;

export interface NoneRetryPolicy {
  readonly kind: "none";
}

export interface StandardRetryPolicy {
  readonly kind: "standard";
  readonly attempts: number;
  readonly firstWaitMilliseconds: number;
}

export type Busy = NoneBusy | PageBusy | TargetsBusy;

export interface NoneBusy {
  readonly kind: "none";
}

export interface PageBusy {
  readonly kind: "page";
}

export interface TargetsBusy {
  readonly kind: "targets";
  readonly values: readonly BusyTarget[];
}

export type BusyTarget = MissingBusyTarget | ElementBusyTarget | ComponentBusyTarget;

export interface MissingBusyTarget {
  readonly kind: "missing";
  readonly id: string;
}

export interface ElementBusyTarget {
  readonly kind: "element";
  readonly id: string;
}

export interface ComponentBusyTarget {
  readonly kind: "component";
  readonly id: ValueRead;
}

export type RequestContract = "busy" | "notice";

export interface HttpResponse {
  readonly status: number;
  readonly outcome: HttpOutcome;
  readonly headers: BrowserHeaders;
  readonly request: EvaluatedValue;
  readonly inputs: readonly SentInput[];
  readonly body: ResponseBody;
}

export type HttpOutcome = "ok" | "status" | "network" | "redirect" | "content";

export type BrowserHeaders = Headers;

export type ResponseBody = NoneResponseBody | JsonResponseBody | TextResponseBody | HtmlResponseBody | FileResponseBody;

export interface NoneResponseBody {
  readonly kind: "none";
}

export interface JsonResponseBody {
  readonly kind: "json";
  readonly value: EvaluatedValue;
}

export interface TextResponseBody {
  readonly kind: "text";
  readonly value: string;
}

export interface HtmlResponseBody {
  readonly kind: "html";
  readonly value: string;
}

export interface FileResponseBody {
  readonly kind: "file";
  readonly value: ResponseFile;
}

export interface ResponseFile {
  readonly name: string;
  readonly size: number;
  readonly type: string;
}
