using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alis.Reactive.Schema;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(StringShape), "string")]
[JsonDerivedType(typeof(NumberShape), "number")]
[JsonDerivedType(typeof(BooleanShape), "boolean")]
[JsonDerivedType(typeof(DateShape), "date")]
[JsonDerivedType(typeof(InstantShape), "instant")]
[JsonDerivedType(typeof(FileShape), "file")]
[JsonDerivedType(typeof(AnyShape), "any")]
[JsonDerivedType(typeof(ArrayShape), "array")]
[JsonDerivedType(typeof(NullableShape), "nullable")]
[JsonDerivedType(typeof(ObjectShape), "object")]
[JsonDerivedType(typeof(EnumShape), "enum")]
internal abstract class Shape
{
    private protected Shape()
    {
    }
}

internal sealed class StringShape : Shape
{
    internal StringShape(DateMeaning date, string negativeZero)
    {
        Date = date;
        NegativeZero = negativeZero;
    }

    public DateMeaning Date { get; }

    public string NegativeZero { get; }
}

internal sealed class NumberShape : Shape
{
    internal NumberShape(NumberOf of, NumberCulture text, NumberOverflow overflow, string least, string most, NumberPrecision precision, NumberBinder binder)
    {
        Of = of;
        Text = text;
        Overflow = overflow;
        Least = least;
        Most = most;
        Precision = precision;
        Binder = binder;
    }

    public NumberOf Of { get; }

    public NumberCulture Text { get; }

    public NumberOverflow Overflow { get; }

    public string Least { get; }

    public string Most { get; }

    public NumberPrecision Precision { get; }

    public NumberBinder Binder { get; }
}

[JsonConverter(typeof(ChoiceConverter<NumberOf>))]
internal sealed class NumberOf : IChoice
{
    internal static readonly NumberOf Integer = new("integer");
    internal static readonly NumberOf Fraction = new("fraction");

    private NumberOf(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

[JsonConverter(typeof(ChoiceConverter<NumberPrecision>))]
internal sealed class NumberPrecision : IChoice
{
    internal static readonly NumberPrecision Double = new("double");
    internal static readonly NumberPrecision Single = new("single");
    internal static readonly NumberPrecision Half = new("half");

    private NumberPrecision(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

[JsonConverter(typeof(ChoiceConverter<NumberBinder>))]
internal sealed class NumberBinder : IChoice
{
    internal static readonly NumberBinder None = new("none");
    internal static readonly NumberBinder Int8 = new("int8");
    internal static readonly NumberBinder UInt8 = new("uint8");
    internal static readonly NumberBinder Int16 = new("int16");
    internal static readonly NumberBinder UInt16 = new("uint16");
    internal static readonly NumberBinder Int32 = new("int32");
    internal static readonly NumberBinder UInt32 = new("uint32");
    internal static readonly NumberBinder Int64 = new("int64");
    internal static readonly NumberBinder UInt64 = new("uint64");
    internal static readonly NumberBinder Int128 = new("int128");
    internal static readonly NumberBinder UInt128 = new("uint128");
    internal static readonly NumberBinder FloatingPoint = new("floatingPoint");
    internal static readonly NumberBinder Half = new("half");
    internal static readonly NumberBinder Double = new("double");
    internal static readonly NumberBinder Decimal = new("decimal");

    private NumberBinder(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

[JsonConverter(typeof(ChoiceConverter<NumberCulture>))]
internal sealed class NumberCulture : IChoice
{
    internal static readonly NumberCulture View = new("view");
    internal static readonly NumberCulture Invariant = new("invariant");

    private NumberCulture(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

internal sealed class BooleanShape : Shape
{
    internal static readonly BooleanShape Instance = new();

    private BooleanShape()
    {
    }
}

internal sealed class DateShape : Shape
{
    internal static readonly DateShape Instance = new();

    private DateShape()
    {
    }
}

internal sealed class InstantShape : Shape
{
    internal InstantShape(DateMeaning from)
    {
        From = from;
    }

    public DateMeaning From { get; }
}

internal sealed class FileShape : Shape
{
    internal static readonly FileShape Instance = new();

    private FileShape()
    {
    }
}

internal sealed class AnyShape : Shape
{
    internal static readonly AnyShape Instance = new();

    private AnyShape()
    {
    }
}

internal sealed class ArrayShape : Shape
{
    internal ArrayShape(Shape item)
    {
        Item = item;
    }

    public Shape Item { get; }
}

internal sealed class NullableShape : Shape
{
    internal NullableShape(Shape inner)
    {
        Inner = inner;
    }

    [NotOfKind(typeof(NullableShape))]
    public Shape Inner { get; }
}

internal sealed class ObjectShape : Shape
{
    internal ObjectShape(IReadOnlyDictionary<string, FieldConversion> fields)
    {
        Fields = fields;
    }

    public IReadOnlyDictionary<string, FieldConversion> Fields { get; }
}

internal sealed class FieldConversion
{
    internal FieldConversion(Shape shape, FieldNothing nothing)
    {
        Shape = shape;
        Nothing = nothing;
    }

    public Shape Shape { get; }

    public FieldNothing Nothing { get; }
}

internal sealed class EnumShape : Shape
{
    internal EnumShape(bool flags, IReadOnlyList<LiveEnumValue> values)
    {
        Flags = flags;
        Values = values;
    }

    public bool Flags { get; }

    public IReadOnlyList<LiveEnumValue> Values { get; }
}

internal sealed class LiveEnumValue
{
    internal LiveEnumValue(JsonElement held, JsonElement live, long number)
    {
        Held = held;
        Live = live;
        Number = number;
    }

    [ScalarJson]
    public JsonElement Held { get; }

    public JsonElement Live { get; }

    public long Number { get; }
}

[JsonConverter(typeof(ChoiceConverter<DateMeaning>))]
internal sealed class DateMeaning : IChoice
{
    internal static readonly DateMeaning None = new("none");
    internal static readonly DateMeaning Date = new("date");
    internal static readonly DateMeaning Instant = new("instant");

    private DateMeaning(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

[JsonConverter(typeof(ChoiceConverter<NumberOverflow>))]
internal sealed class NumberOverflow : IChoice
{
    internal static readonly NumberOverflow Nothing = new("nothing");
    internal static readonly NumberOverflow Infinity = new("infinity");

    private NumberOverflow(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

[JsonConverter(typeof(ChoiceConverter<FieldNothing>))]
internal sealed class FieldNothing : IChoice
{
    internal static readonly FieldNothing Omit = new("omit");
    internal static readonly FieldNothing Null = new("null");

    private FieldNothing(string text)
    {
        Text = text;
    }

    public string Text { get; }
}
