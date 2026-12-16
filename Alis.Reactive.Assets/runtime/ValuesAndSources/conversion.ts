import { assertNever, type Culture, type DateMeaning, type EnumShape, type FieldConversion, type FieldNothing, type NumberBinder, type NumberOf, type NumberOverflow, type NumberPrecision, type NumberShape, type Shape, type StringShape, type TimeZone } from "../Schema/index";
import { flagRows } from "./flags";
import { isADate, isAFile, nothing, value, type Read } from "./read";

interface WallTime {
  readonly year: number;
  readonly month: number;
  readonly day: number;
  readonly hour: number;
  readonly minute: number;
  readonly second: number;
  readonly millisecond: number;
}

type Offset = { readonly kind: "none" } | { readonly kind: "east"; readonly minutes: number };

interface DateText {
  readonly wall: WallTime;
  readonly offset: Offset;
}

interface NumberStyle {
  readonly decimal: string;
  readonly group: string;
  readonly negative: string;
  readonly positive: string;
  readonly hyphen: boolean;
  readonly decimalPoint: boolean;
  readonly thousands: boolean;
  readonly exponent: boolean;
  readonly trailingSign: boolean;
}

interface HexWidth {
  readonly bits: bigint;
  readonly signed: boolean;
  readonly reads: "convert" | "hexNumber";
}

interface DecimalText {
  readonly negative: boolean;
  readonly digits: string;
  readonly exponent: number;
}

interface BinaryFormat {
  readonly significandBits: number;
  readonly leastExponent: number;
  readonly largest: number;
  readonly digits: number;
}

const hyphenMinus = "-";

const plusSign = "+";

const invariantFloat: NumberStyle = { decimal: ".", group: ",", negative: hyphenMinus, positive: plusSign, hyphen: true, decimalPoint: true, thousands: false, exponent: true, trailingSign: false };

const invariantInteger: NumberStyle = { decimal: ".", group: ",", negative: hyphenMinus, positive: plusSign, hyphen: true, decimalPoint: false, thousands: false, exponent: false, trailingSign: false };

const hexPrefixes = ["0x", "0X", "&h", "&H"] as const;

const convertedPrefixes = ["0X", "&h", "&H"] as const;

const single: BinaryFormat = { significandBits: 24, leastExponent: -126, largest: 3.4028234663852886e38, digits: 9 };

const half: BinaryFormat = { significandBits: 11, leastExponent: -14, largest: 65504, digits: 5 };

const nul = 0x00;

const earliestInstant = -62_135_596_800_000;

const latestInstant = 253_402_300_799_999;

const latestOffsetMinutes = 14 * 60;

const dayMilliseconds = 86_400_000;

export function converted(read: Read, shape: Shape, culture: Culture, timeZone: TimeZone): Read {
  if (read.kind === "nothing") return nothing;
  const held = read.value;
  switch (shape.kind) {
    case "string":
      return asText(held, shape, culture, timeZone);
    case "number":
      return asNumber(held, shape, culture);
    case "boolean":
      return asBoolean(held);
    case "date":
      return asDate(held);
    case "instant":
      return asInstant(held, shape.from, timeZone);
    case "file":
      return isAFile(held) ? read : nothing;
    case "any":
      return read;
    case "array":
      return isList(held) ? asList(held, (item) => converted(item, shape.item, culture, timeZone)) : nothing;
    case "nullable":
      if (held === null) return read;
      return isBlank(held) ? nothing : converted(read, shape.inner, culture, timeZone);
    case "object":
      return isRecord(held) ? asRecord(held, Object.entries(shape.fields), (field, fieldShape) => converted(field, fieldShape, culture, timeZone)) : nothing;
    case "enum":
      return asEnum(held, shape);
    default:
      return assertNever(shape);
  }
}

function asText(held: unknown, shape: StringShape, culture: Culture, timeZone: TimeZone): Read {
  const text = textOf(held, shape, culture, timeZone);
  return text === undefined ? nothing : value(text);
}

function textOf(held: unknown, shape: StringShape, culture: Culture, timeZone: TimeZone): string | undefined {
  if (typeof held === "string") return held;
  if (typeof held === "number") return Number.isFinite(held) ? numberText(held, shape.negativeZero, culture) : undefined;
  if (typeof held === "boolean") return held ? "true" : "false";
  if (isList(held)) return listText(held, shape, culture, timeZone);
  if (!isADate(held) || !isMoment(held)) return undefined;
  switch (shape.date) {
    case "none":
      return undefined;
    case "date":
      return shownWall(localWall(held), false);
    case "instant":
      return shownInstant(held, timeZone);
    default:
      return assertNever(shape.date);
  }
}

function listText(items: readonly unknown[], shape: StringShape, culture: Culture, timeZone: TimeZone): string {
  const texts: string[] = [];
  for (const item of items) {
    const text = textOf(item, shape, culture, timeZone);
    texts.push(text ?? "");
  }
  return texts.join(",");
}

function numberText(held: number, negativeZero: string, culture: Culture): string {
  if (Object.is(held, -0)) return negativeZero;
  const written = held.toExponential();
  const at = written.indexOf("e");
  const exponent = Number(written.slice(at + 1));
  if (exponent < -4 || exponent >= 17) {
    const sign = exponent < 0 ? culture.negative : culture.positive;
    return separated(written.slice(0, at), culture) + "E" + sign + String(Math.abs(exponent)).padStart(2, "0");
  }
  return separated(String(held), culture);
}

function separated(digits: string, culture: Culture): string {
  const shown = digits.split(".").join(culture.decimal);
  return shown.startsWith(hyphenMinus) ? culture.negative + shown.slice(hyphenMinus.length) : shown;
}

function asNumber(held: unknown, shape: NumberShape, culture: Culture): Read {
  if (typeof held === "number") return Number.isFinite(held) ? value(held) : nothing;
  if (typeof held === "boolean") return value(held ? 1 : 0);
  if (isADate(held)) return isMoment(held) ? value(held.getTime()) : nothing;
  if (typeof held !== "string" || isBlank(held)) return nothing;
  return numberOf(boundText(held, shape.binder), shape, culture);
}

function styleOf(shape: NumberShape, culture: Culture): NumberStyle {
  switch (shape.text) {
    case "view":
      return viewStyle(shape.of, culture);
    case "invariant":
      return shape.binder === "none" ? invariantStyle(shape.of) : boundInvariantStyle(shape.of, culture);
    default:
      return assertNever(shape.text);
  }
}

function boundInvariantStyle(of: NumberOf, culture: Culture): NumberStyle {
  switch (of) {
    case "integer":
      return { ...invariantInteger, thousands: culture.integer.group, exponent: culture.integer.exponent };
    case "fraction":
      return { ...invariantFloat, thousands: culture.fraction.group, exponent: culture.fraction.exponent };
    default:
      return assertNever(of);
  }
}

function invariantStyle(of: NumberOf): NumberStyle {
  switch (of) {
    case "integer":
      return invariantInteger;
    case "fraction":
      return invariantFloat;
    default:
      return assertNever(of);
  }
}

function viewStyle(of: NumberOf, culture: Culture): NumberStyle {
  switch (of) {
    case "integer":
      return { decimal: culture.decimal, group: culture.group, negative: culture.negative, positive: culture.positive, hyphen: culture.hyphen, decimalPoint: false, thousands: culture.integer.group, exponent: culture.integer.exponent, trailingSign: false };
    case "fraction":
      return { decimal: culture.decimal, group: culture.group, negative: culture.negative, positive: culture.positive, hyphen: culture.hyphen, decimalPoint: true, thousands: culture.fraction.group, exponent: culture.fraction.exponent, trailingSign: false };
    default:
      return assertNever(of);
  }
}

export function readsAWholeNumberPastItsBounds(text: string, shape: Shape, culture: Culture): boolean {
  if (shape.kind === "nullable") return readsAWholeNumberPastItsBounds(text, shape.inner, culture);
  if (shape.kind !== "number" || shape.of !== "integer") return false;
  const written = wholeNumberText(boundText(text, shape.binder), shape, culture);
  if (written === undefined) return false;
  const exact = decimalText(written);
  return exact.digits.length <= exact.exponent && sideOfBounds(exact, shape) !== 0;
}

function numberOf(text: string, shape: NumberShape, culture: Culture): Read {
  switch (shape.of) {
    case "integer": {
      const written = wholeNumberText(text, shape, culture);
      return written === undefined ? nothing : wholeNumberOf(written, shape);
    }
    case "fraction": {
      const written = fractionText(text, shape, culture);
      return written === undefined ? nothing : fractionOf(written, shape);
    }
    default:
      return assertNever(shape.of);
  }
}

function boundText(text: string, binder: NumberBinder): string {
  switch (binder) {
    case "none":
    case "floatingPoint":
      return text;
    case "int8":
    case "uint8":
    case "int16":
    case "uint16":
    case "int32":
    case "uint32":
    case "int64":
    case "uint64":
    case "int128":
    case "uint128":
    case "half":
    case "double":
    case "decimal":
      return trimmed(text, isDotNetWhiteSpace);
    default:
      return assertNever(binder);
  }
}

function wholeNumberText(text: string, shape: NumberShape, culture: Culture): string | undefined {
  const width = hexWidthOf(shape.binder);
  const prefix = hexPrefixLength(text);
  if (width !== undefined && prefix > 0) return hexText(text.slice(prefix), width);
  return writtenNumber(text, styleOf(shape, culture));
}

function hexWidthOf(binder: NumberBinder): HexWidth | undefined {
  switch (binder) {
    case "int8":
      return { bits: 8n, signed: true, reads: "convert" };
    case "uint8":
      return { bits: 8n, signed: false, reads: "convert" };
    case "int16":
      return { bits: 16n, signed: true, reads: "convert" };
    case "uint16":
      return { bits: 16n, signed: false, reads: "convert" };
    case "int32":
      return { bits: 32n, signed: true, reads: "convert" };
    case "uint32":
      return { bits: 32n, signed: false, reads: "convert" };
    case "int64":
      return { bits: 64n, signed: true, reads: "convert" };
    case "uint64":
      return { bits: 64n, signed: false, reads: "convert" };
    case "int128":
      return { bits: 128n, signed: true, reads: "hexNumber" };
    case "uint128":
      return { bits: 128n, signed: false, reads: "hexNumber" };
    case "none":
    case "floatingPoint":
    case "half":
    case "double":
    case "decimal":
      return undefined;
    default:
      return assertNever(binder);
  }
}

function hexPrefixLength(text: string): number {
  if (text.startsWith("#")) return 1;
  return hexPrefixes.some((prefix) => text.startsWith(prefix)) ? 2 : 0;
}

function hexText(text: string, width: HexWidth): string | undefined {
  const digits = width.reads === "convert" ? convertedHexDigits(text) : hexNumberDigits(text);
  if (digits === undefined) return undefined;
  const read = BigInt("0x" + digits);
  if (read >= 1n << width.bits) return undefined;
  return String(width.signed && read >= 1n << (width.bits - 1n) ? read - (1n << width.bits) : read);
}

function convertedHexDigits(text: string): string | undefined {
  let at = text.startsWith(plusSign) ? plusSign.length : 0;
  if (text.startsWith("0x", at) || text.startsWith("0X", at)) at += 2;
  const start = at;
  while (at < text.length && isHexDigit(text.charCodeAt(at))) at += 1;
  return at > start && at === text.length ? text.slice(start) : undefined;
}

function hexNumberDigits(text: string): string | undefined {
  const start = pastNumberWhite(text, 0);
  let at = start;
  while (at < text.length && isHexDigit(text.charCodeAt(at))) at += 1;
  return at > start && pastNuls(text, pastNumberWhite(text, at)) === text.length ? text.slice(start, at) : undefined;
}

function fractionText(text: string, shape: NumberShape, culture: Culture): string | undefined {
  const prefixed = prefixedStyleOf(shape.binder, culture);
  if (prefixed !== undefined && convertedPrefixes.some((prefix) => text.startsWith(prefix))) return writtenNumber(text.slice(2), prefixed);
  return writtenNumber(text, styleOf(shape, culture));
}

function prefixedStyleOf(binder: NumberBinder, culture: Culture): NumberStyle | undefined {
  switch (binder) {
    case "double":
      return { decimal: culture.decimal, group: culture.group, negative: culture.negative, positive: culture.positive, hyphen: culture.hyphen, decimalPoint: true, thousands: true, exponent: true, trailingSign: false };
    case "decimal":
      return { decimal: culture.decimal, group: culture.group, negative: culture.negative, positive: culture.positive, hyphen: culture.hyphen, decimalPoint: true, thousands: true, exponent: false, trailingSign: true };
    case "none":
    case "int8":
    case "uint8":
    case "int16":
    case "uint16":
    case "int32":
    case "uint32":
    case "int64":
    case "uint64":
    case "int128":
    case "uint128":
    case "floatingPoint":
    case "half":
      return undefined;
    default:
      return assertNever(binder);
  }
}

function writtenNumber(text: string, style: NumberStyle): string | undefined {
  const leading = pastNumberWhite(text, 0);
  const sign = signAt(text, leading, style);
  let at = sign.end;
  let written = sign.written;
  let digits = false;
  let decimal = false;
  while (at < text.length) {
    if (isDigit(text.charCodeAt(at))) {
      written += text.charAt(at);
      digits = true;
      at += 1;
    } else if (style.decimalPoint && !decimal && startsWithSeparator(text, at, style.decimal)) {
      written += ".";
      decimal = true;
      at += style.decimal.length;
    } else if (style.thousands && digits && !decimal && startsWithSeparator(text, at, style.group)) {
      at += style.group.length;
    } else break;
  }
  if (!digits) return undefined;
  if (style.exponent && (text.startsWith("e", at) || text.startsWith("E", at))) {
    const power = exponentAt(text, at + 1, style);
    if (power !== undefined) {
      written += "e" + power.written;
      at = power.end;
    }
  }
  const trailing = trailingPart(text, at, style, sign.end > leading);
  if (pastNuls(text, trailing.end) !== text.length) return undefined;
  return trailing.negative ? hyphenMinus + written : written;
}

function trailingPart(text: string, from: number, style: NumberStyle, signed: boolean): { readonly negative: boolean; readonly end: number } {
  let at = pastNumberWhite(text, from);
  if (!style.trailingSign || signed) return { negative: false, end: at };
  const sign = signAt(text, at, style);
  if (sign.end === at) return { negative: false, end: at };
  at = pastNumberWhite(text, sign.end);
  return { negative: sign.written === hyphenMinus, end: at };
}

function wholeNumberOf(written: string, shape: NumberShape): Read {
  const exact = decimalText(written);
  if (exact.digits.length > exact.exponent) return nothing;
  const side = sideOfBounds(exact, shape);
  if (side < 0) return overflowed(shape.overflow, Number.NEGATIVE_INFINITY);
  if (side > 0) return overflowed(shape.overflow, Number.POSITIVE_INFINITY);
  return value(Number(written) + 0);
}

function sideOfBounds(exact: DecimalText, shape: NumberShape): number {
  if (compared(exact, decimalText(shape.least)) < 0) return -1;
  if (compared(exact, decimalText(shape.most)) > 0) return 1;
  return 0;
}

function fractionOf(written: string, shape: NumberShape): Read {
  const read = Number(written);
  if (read < Number(shape.least)) return overflowed(shape.overflow, Number.NEGATIVE_INFINITY);
  if (read > Number(shape.most)) return overflowed(shape.overflow, Number.POSITIVE_INFINITY);
  const format = formatOf(shape.precision);
  if (format === undefined) return value(read);
  const nearest = nearestIn(read, written, format);
  return Number.isFinite(nearest) ? value(shortestHeld(nearest, format)) : overflowed(shape.overflow, nearest);
}

function formatOf(precision: NumberPrecision): BinaryFormat | undefined {
  switch (precision) {
    case "double":
      return undefined;
    case "single":
      return single;
    case "half":
      return half;
    default:
      return assertNever(precision);
  }
}

function nearestIn(read: number, written: string, format: BinaryFormat): number {
  const magnitude = Math.abs(read);
  if (magnitude === 0) return read;
  const quantum = 2 ** (Math.max(exponentOf(magnitude), format.leastExponent) - format.significandBits + 1);
  const scaled = magnitude / quantum;
  const below = Math.floor(scaled);
  const rest = scaled - below;
  const up = rest > 0.5 || (rest === 0.5 && breaksTheTieUp(written, magnitude, below));
  const rounded = (up ? below + 1 : below) * quantum;
  const signed = rounded > format.largest ? Number.POSITIVE_INFINITY : rounded;
  return read < 0 ? -signed : signed;
}

function breaksTheTieUp(written: string, midpoint: number, below: number): boolean {
  const side = magnitudeCompared(decimalText(written), exactly(midpoint));
  return side === 0 ? below % 2 === 1 : side > 0;
}

function exponentOf(magnitude: number): number {
  const estimate = Math.floor(Math.log2(magnitude));
  if (2 ** estimate > magnitude) return estimate - 1;
  return 2 ** (estimate + 1) <= magnitude ? estimate + 1 : estimate;
}

function exactly(magnitude: number): DecimalText {
  let whole = magnitude;
  let halvings = 0;
  while (!Number.isInteger(whole)) {
    whole *= 2;
    halvings += 1;
  }
  return decimalText(String(BigInt(whole) * 5n ** BigInt(halvings)) + "e-" + String(halvings));
}

function shortestHeld(nearest: number, format: BinaryFormat): number {
  if (nearest === 0) return nearest;
  for (let digits = 1; digits < format.digits; digits += 1) {
    const held = heldAt(nearest, digits, format);
    if (held !== undefined) return held;
  }
  return Number(nearest.toPrecision(format.digits));
}

function heldAt(nearest: number, digits: number, format: BinaryFormat): number | undefined {
  const written = nearest.toExponential(digits - 1);
  const at = written.indexOf("e");
  const mantissa = BigInt(written.slice(0, at).replace(".", ""));
  const power = Number(written.slice(at + 1)) - digits + 1;
  let held: number | undefined;
  let heldDistance = Number.POSITIVE_INFINITY;
  for (const candidate of [mantissa - 1n, mantissa, mantissa + 1n]) {
    const text = String(candidate) + "e" + String(power);
    const read = Number(text);
    if (nearestIn(read, text, format) !== nearest) continue;
    const distance = Math.abs(read - nearest);
    if (distance < heldDistance || (distance === heldDistance && candidate % 2n === 0n)) {
      held = read;
      heldDistance = distance;
    }
  }
  return held;
}

function overflowed(overflow: NumberOverflow, infinity: number): Read {
  switch (overflow) {
    case "nothing":
      return nothing;
    case "infinity":
      return value(infinity);
    default:
      return assertNever(overflow);
  }
}

function decimalText(text: string): DecimalText {
  const negative = text.startsWith("-");
  const unsigned = negative || text.startsWith("+") ? text.slice(1) : text;
  const marker = Math.max(unsigned.indexOf("e"), unsigned.indexOf("E"));
  const mantissa = marker < 0 ? unsigned : unsigned.slice(0, marker);
  const power = marker < 0 ? 0 : Number(unsigned.slice(marker + 1));
  const point = mantissa.indexOf(".");
  const whole = point < 0 ? mantissa : mantissa.slice(0, point);
  const all = point < 0 ? mantissa : whole + mantissa.slice(point + 1);
  let first = 0;
  while (first < all.length && all.charAt(first) === "0") first += 1;
  let last = all.length;
  while (last > first && all.charAt(last - 1) === "0") last -= 1;
  return { negative, digits: all.slice(first, last), exponent: whole.length - first + power };
}

function compared(one: DecimalText, other: DecimalText): number {
  const oneSign = signOf(one);
  const otherSign = signOf(other);
  if (oneSign !== otherSign || oneSign === 0) return oneSign - otherSign;
  return oneSign * magnitudeCompared(one, other);
}

function signOf(text: DecimalText): number {
  if (text.digits.length === 0) return 0;
  return text.negative ? -1 : 1;
}

function magnitudeCompared(one: DecimalText, other: DecimalText): number {
  if (one.exponent !== other.exponent) return one.exponent < other.exponent ? -1 : 1;
  const length = Math.max(one.digits.length, other.digits.length);
  const oneDigits = one.digits.padEnd(length, "0");
  const otherDigits = other.digits.padEnd(length, "0");
  if (oneDigits === otherDigits) return 0;
  return oneDigits < otherDigits ? -1 : 1;
}

function exponentAt(text: string, from: number, style: NumberStyle): { readonly written: string; readonly end: number } | undefined {
  const sign = signAt(text, from, style);
  const start = sign.end;
  let at = start;
  while (at < text.length && isDigit(text.charCodeAt(at))) at += 1;
  return at === start ? undefined : { written: sign.written + text.slice(start, at), end: at };
}

function signAt(text: string, at: number, style: NumberStyle): { readonly written: string; readonly end: number } {
  if (startsWithSeparator(text, at, style.positive)) return { written: "", end: at + style.positive.length };
  if (startsWithSeparator(text, at, style.negative)) return { written: hyphenMinus, end: at + style.negative.length };
  if (style.hyphen && text.startsWith(hyphenMinus, at)) return { written: hyphenMinus, end: at + hyphenMinus.length };
  return { written: "", end: at };
}

function startsWithSeparator(text: string, at: number, separator: string): boolean {
  return separator.length > 0 && text.startsWith(separator, at);
}

function pastNuls(text: string, from: number): number {
  let at = from;
  while (at < text.length && text.charCodeAt(at) === nul) at += 1;
  return at;
}

function pastNumberWhite(text: string, from: number): number {
  let at = from;
  while (at < text.length && isNumberWhite(text.charCodeAt(at))) at += 1;
  return at;
}

function isNumberWhite(code: number): boolean {
  return (code >= 0x09 && code <= 0x0d) || code === 0x20;
}

function isDigit(code: number): boolean {
  return code >= 0x30 && code <= 0x39;
}

function isHexDigit(code: number): boolean {
  return isDigit(code) || (code >= 0x41 && code <= 0x46) || (code >= 0x61 && code <= 0x66);
}

function asBoolean(held: unknown): Read {
  if (typeof held === "boolean") return value(held);
  if (typeof held !== "string") return nothing;
  const word = trimmed(held, isWhiteSpaceOrNul);
  if (sameIgnoringAsciiCase(word, "true")) return value(true);
  if (sameIgnoringAsciiCase(word, "false")) return value(false);
  return nothing;
}

function sameIgnoringAsciiCase(word: string, lower: string): boolean {
  if (word.length !== lower.length) return false;
  for (let at = 0; at < word.length; at += 1) {
    if (asciiLower(word.charCodeAt(at)) !== lower.charCodeAt(at)) return false;
  }
  return true;
}

function asciiLower(code: number): number {
  return code >= 0x41 && code <= 0x5a ? code + 0x20 : code;
}

function isWhiteSpaceOrNul(code: number): boolean {
  return code === nul || isDotNetWhiteSpace(code);
}

export function isBlank(held: unknown): held is string {
  return typeof held === "string" && trimmed(held, isDotNetWhiteSpace).length === 0;
}

function trimmed(text: string, trims: (code: number) => boolean): string {
  let start = 0;
  let end = text.length;
  while (start < end && trims(text.charCodeAt(start))) start += 1;
  while (end > start && trims(text.charCodeAt(end - 1))) end -= 1;
  return text.slice(start, end);
}

function isDotNetWhiteSpace(code: number): boolean {
  return (
    (code >= 0x09 && code <= 0x0d) ||
    code === 0x20 ||
    code === 0x85 ||
    code === 0xa0 ||
    code === 0x1680 ||
    (code >= 0x2000 && code <= 0x200a) ||
    code === 0x2028 ||
    code === 0x2029 ||
    code === 0x202f ||
    code === 0x205f ||
    code === 0x3000
  );
}

function asDate(held: unknown): Read {
  if (isADate(held)) return isMoment(held) ? value(held) : nothing;
  const text = typeof held === "string" ? dateText(held) : undefined;
  return text === undefined ? nothing : value(localDate(text.wall));
}

function asInstant(held: unknown, from: DateMeaning, timeZone: TimeZone): Read {
  if (isADate(held)) return isMoment(held) ? instantOfDate(held, from, timeZone) : nothing;
  const text = typeof held === "string" ? dateText(held) : undefined;
  if (text === undefined) return nothing;
  const moment = momentOf(text, timeZone);
  if (moment < earliestInstant) return nothing;
  if (moment > latestInstant) return nothing;
  return value(new Date(moment));
}

function instantOfDate(held: Date, from: DateMeaning, timeZone: TimeZone): Read {
  switch (from) {
    case "none":
      return nothing;
    case "instant":
      return value(held);
    case "date": {
      const moment = zonedMoment(localWall(held), timeZone);
      return moment < earliestInstant || moment > latestInstant ? nothing : value(new Date(moment));
    }
    default:
      return assertNever(from);
  }
}

function localWall(held: Date): WallTime {
  return {
    year: held.getFullYear(),
    month: held.getMonth() + 1,
    day: held.getDate(),
    hour: held.getHours(),
    minute: held.getMinutes(),
    second: held.getSeconds(),
    millisecond: held.getMilliseconds(),
  };
}

function shownWall(wall: WallTime, withTime: boolean): string {
  const day = String(wall.year).padStart(4, "0") + "-" + twoDigits(wall.month) + "-" + twoDigits(wall.day);
  if (!withTime && wall.hour === 0 && wall.minute === 0 && wall.second === 0 && wall.millisecond === 0) return day;
  const time = "T" + twoDigits(wall.hour) + ":" + twoDigits(wall.minute) + ":" + twoDigits(wall.second);
  const fraction = wall.millisecond === 0 ? "" : "." + String(wall.millisecond).padStart(3, "0");
  return day + time + fraction;
}

function shownInstant(held: Date, timeZone: TimeZone): string {
  const offset = shownOffset(held, timeZone);
  const wall = new Date(held.getTime() + offset);
  return shownWall({
    year: wall.getUTCFullYear(),
    month: wall.getUTCMonth() + 1,
    day: wall.getUTCDate(),
    hour: wall.getUTCHours(),
    minute: wall.getUTCMinutes(),
    second: wall.getUTCSeconds(),
    millisecond: wall.getUTCMilliseconds(),
  }, true) + offsetText(offset);
}

function shownOffset(held: Date, timeZone: TimeZone): number {
  return zoneOffsetAt(timeZone, held.getTime());
}

function zoneOffsetAt(timeZone: TimeZone, moment: number): number {
  switch (timeZone.kind) {
    case "clock":
      return -new Date(moment).getTimezoneOffset() * 60_000;
    case "zone":
      return offsetIn(timeZone.id, moment);
    default:
      return assertNever(timeZone);
  }
}

function offsetText(offset: number): string {
  if (offset === 0) return "Z";
  const minutes = Math.abs(offset) / 60_000;
  return (offset < 0 ? "-" : "+") + twoDigits(Math.floor(minutes / 60)) + ":" + twoDigits(minutes % 60);
}

function twoDigits(value: number): string {
  return String(value).padStart(2, "0");
}

function momentOf(text: DateText, timeZone: TimeZone): number {
  switch (text.offset.kind) {
    case "east":
      return utcOf(text.wall) - text.offset.minutes * 60_000;
    case "none":
      return zonedMoment(text.wall, timeZone);
    default:
      return assertNever(text.offset);
  }
}

function zonedMoment(wall: WallTime, timeZone: TimeZone): number {
  const asIfUtc = utcOf(wall);
  return asIfUtc - wallOffset(timeZone, asIfUtc);
}

function wallOffset(timeZone: TimeZone, asIfUtc: number): number {
  const before = zoneOffsetAt(timeZone, asIfUtc - dayMilliseconds);
  const after = zoneOffsetAt(timeZone, asIfUtc + dayMilliseconds);
  if (before === after) return before;
  const beforeHolds = zoneOffsetAt(timeZone, asIfUtc - before) === before;
  const afterHolds = zoneOffsetAt(timeZone, asIfUtc - after) === after;
  if (beforeHolds !== afterHolds) return beforeHolds ? before : after;
  return Math.min(before, after);
}

function offsetIn(zone: string, moment: number): number {
  const parts = new Intl.DateTimeFormat("en-US", {
    timeZone: zone,
    hourCycle: "h23",
    era: "short",
    year: "numeric",
    month: "numeric",
    day: "numeric",
    hour: "numeric",
    minute: "numeric",
    second: "numeric",
  }).formatToParts(moment);
  const year = Number(partOf(parts, "year"));
  const wall: WallTime = {
    year: partOf(parts, "era") === "BC" ? 1 - year : year,
    month: Number(partOf(parts, "month")),
    day: Number(partOf(parts, "day")),
    hour: Number(partOf(parts, "hour")),
    minute: Number(partOf(parts, "minute")),
    second: Number(partOf(parts, "second")),
    millisecond: 0,
  };
  const millisecond = ((moment % 1000) + 1000) % 1000;
  return utcOf(wall) - (moment - millisecond);
}

function partOf(parts: readonly Intl.DateTimeFormatPart[], type: Intl.DateTimeFormatPartTypes): string {
  const part = parts.find((each) => each.type === type);
  if (part === undefined) throw new Error("The browser's Intl wrote no " + type + " of a moment in a time zone.");
  return part.value;
}

function dateText(text: string): DateText | undefined {
  const year = digitsAt(text, 0, 4);
  const month = digitsAt(text, 5, 2);
  const day = digitsAt(text, 8, 2);
  if (year === undefined || month === undefined || day === undefined || text[4] !== "-" || text[7] !== "-") return undefined;
  if (!isCalendarDay(year, month, day)) return undefined;
  if (text.length === 10) return { wall: { year, month, day, hour: 0, minute: 0, second: 0, millisecond: 0 }, offset: { kind: "none" } };
  const hour = digitsAt(text, 11, 2);
  const minute = digitsAt(text, 14, 2);
  if (text[10] !== "T" || hour === undefined || minute === undefined || text[13] !== ":" || hour > 23 || minute > 59) return undefined;
  let at = 16;
  let second = 0;
  let millisecond = 0;
  if (text[at] === ":") {
    const seconds = digitsAt(text, at + 1, 2);
    if (seconds === undefined || seconds > 59) return undefined;
    second = seconds;
    at += 3;
    if (text[at] === ".") {
      const places = fractionPlaces(text, at + 1);
      if (places === 0) return undefined;
      millisecond = Number(text.slice(at + 1, at + 1 + Math.min(places, 3)).padEnd(3, "0"));
      at += 1 + places;
    }
  }
  const offset = offsetAt(text, at);
  return offset === undefined ? undefined : { wall: { year, month, day, hour, minute, second, millisecond }, offset };
}

function offsetAt(text: string, at: number): Offset | undefined {
  if (at === text.length) return { kind: "none" };
  if (text[at] === "Z" && at + 1 === text.length) return { kind: "east", minutes: 0 };
  const sign = text[at] === "+" ? 1 : text[at] === "-" ? -1 : 0;
  const hours = digitsAt(text, at + 1, 2);
  const minutes = digitsAt(text, at + 4, 2);
  if (sign === 0 || hours === undefined || minutes === undefined || text[at + 3] !== ":" || at + 6 !== text.length) return undefined;
  const east = hours * 60 + minutes;
  if (minutes > 59 || east > latestOffsetMinutes) return undefined;
  return { kind: "east", minutes: sign * east };
}

function fractionPlaces(text: string, from: number): number {
  let places = 0;
  while (places < 7 && isDigit(text.charCodeAt(from + places))) places += 1;
  return places;
}

function digitsAt(text: string, at: number, count: number): number | undefined {
  if (at + count > text.length) return undefined;
  let read = 0;
  for (let position = at; position < at + count; position += 1) {
    const code = text.charCodeAt(position);
    if (!isDigit(code)) return undefined;
    read = read * 10 + (code - 0x30);
  }
  return read;
}

function isCalendarDay(year: number, month: number, day: number): boolean {
  return year >= 1 && month >= 1 && month <= 12 && day >= 1 && day <= daysIn(year, month);
}

function daysIn(year: number, month: number): number {
  if (month === 2) return isLeap(year) ? 29 : 28;
  return month === 4 || month === 6 || month === 9 || month === 11 ? 30 : 31;
}

function isLeap(year: number): boolean {
  return year % 4 === 0 && (year % 100 !== 0 || year % 400 === 0);
}

function localDate(wall: WallTime): Date {
  const local = new Date(2000, 0, 1, wall.hour, wall.minute, wall.second, wall.millisecond);
  local.setFullYear(wall.year, wall.month - 1, wall.day);
  return local;
}

function utcOf(wall: WallTime): number {
  const moment = new Date(0);
  moment.setUTCFullYear(wall.year, wall.month - 1, wall.day);
  return moment.setUTCHours(wall.hour, wall.minute, wall.second, wall.millisecond);
}

function isMoment(held: Date): boolean {
  return !Number.isNaN(held.getTime());
}

function asEnum(held: unknown, shape: EnumShape): Read {
  if (shape.flags) return asFlags(held, shape);
  const row = shape.values.find(row => row.held === held);
  return row === undefined ? nothing : value(row.live);
}

function asFlags(held: unknown, shape: EnumShape): Read {
  const taken = flagRows(held, shape.values);
  if (taken === undefined) return nothing;
  const names = taken.map(row => row.live).filter(live => typeof live === "string");
  return value(names.length === taken.length ? names.join(", ") : taken.reduce((sum, row) => sum + row.number, 0));
}

function asList(items: readonly unknown[], item: (read: Read) => Read): Read {
  const reads = Array.from(items, (each) => item(value(each)));
  if (reads.every((read, at) => keeps(items[at], read))) return value(items);
  return value(reads.map((read) => (read.kind === "value" ? read.value : undefined)));
}

function asRecord(held: object, fields: readonly (readonly [string, FieldConversion])[], field: (read: Read, shape: Shape) => Read): Read {
  const changed: [string, Read, FieldNothing][] = [];
  for (const [name, conversion] of fields) {
    const member: unknown = Reflect.get(held, name);
    const read = field(value(member), conversion.shape);
    if (!keeps(member, read)) changed.push([name, read, conversion.nothing]);
  }
  if (changed.length === 0) return value(held);
  if (!isPlainObject(held)) return nothing;
  const copy: Record<string, unknown> = { ...held };
  for (const [name, read, absent] of changed) {
    if (read.kind === "value") copy[name] = read.value;
    else {
      switch (absent) {
        case "omit":
          Reflect.deleteProperty(copy, name);
          break;
        case "null":
          copy[name] = null;
          break;
        default:
          return assertNever(absent);
      }
    }
  }
  return value(copy);
}

function keeps(held: unknown, read: Read): boolean {
  return read.kind === "nothing" ? held === undefined : Object.is(read.value, held);
}

function isList(held: unknown): held is readonly unknown[] {
  return Array.isArray(held);
}

function isRecord(held: unknown): held is object {
  return typeof held === "object" && held !== null && !Array.isArray(held);
}

function isPlainObject(held: object): boolean {
  const prototype: unknown = Object.getPrototypeOf(held);
  return prototype === Object.prototype || prototype === null;
}
