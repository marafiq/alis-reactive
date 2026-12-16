using System;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Alis.Reactive.Analyzers.Vendors;

[Flags]
internal enum Kinds
{
    None = 0,
    Text = 1,
    Number = 2,
    Boolean = 4,
    Date = 8,
    List = 16,
    Object = 32,
    Function = 64,
    Promise = 128,
    Any = 256,
}

internal readonly struct Held
{
    internal Held(Kinds kinds, Kinds items)
    {
        Kinds = kinds;
        Items = items;
    }

    internal Kinds Kinds { get; }

    internal Kinds Items { get; }

    internal Held With(Held other) => new(Kinds | other.Kinds, Items | other.Items);

    internal static Held FromContract(string kind, string reference, string text) => kind switch
    {
        "self" => new(Kinds.Object, Kinds.None),
        "function" => new(Kinds.Function, Kinds.None),
        "object" => new(Reference(reference), Kinds.None),
        "items" => new(Kinds.List, reference.Length != 0 ? Reference(reference) : Text(text)),
        "other" => Text(text) == Kinds.List ? new(Kinds.List, Kinds.Any) : new(Text(text), Kinds.None),
        _ => new(Kinds.None, Kinds.None),
    };

    internal static Held FromProbe(string seen)
    {
        if (seen.StartsWith("mixed:", StringComparison.Ordinal))
            return seen.Substring(6).Split('|').Aggregate(new Held(Kinds.None, Kinds.None), (held, part) => held.With(FromProbe(part)));
        if (seen.StartsWith("event:", StringComparison.Ordinal)) return new(Kinds.Object, Kinds.None);
        return seen switch
        {
            "string" => new(Kinds.Text, Kinds.None),
            "number" => new(Kinds.Number, Kinds.None),
            "boolean" => new(Kinds.Boolean, Kinds.None),
            "date" => new(Kinds.Date, Kinds.None),
            "object" or "element" or "file" or "row" => new(Kinds.Object, Kinds.None),
            "elements" or "rows" => new(Kinds.List, Kinds.Object),
            "array" => new(Kinds.List, Kinds.Any),
            "function" => new(Kinds.Function, Kinds.None),
            "promise" => new(Kinds.Promise, Kinds.None),
            "null" => new(Kinds.None, Kinds.None),
            _ => new(Kinds.Any, Kinds.None),
        };
    }

    private static Kinds Reference(string reference)
    {
        var colon = reference.IndexOf(':');
        if (colon < 0) return Kinds.Object;
        var module = Uri.UnescapeDataString(reference.Substring(0, colon));
        var name = Uri.UnescapeDataString(reference.Substring(colon + 1));
        var mark = name.LastIndexOfAny(['@', '#']);
        if (mark > 0) name = name.Substring(0, mark);
        if (!module.StartsWith("lib.", StringComparison.Ordinal)) return Kinds.Object;
        return name switch
        {
            "Date" => Kinds.Date,
            "Object" => Kinds.Any,
            "Function" => Kinds.Function,
            "String" => Kinds.Text,
            "Number" => Kinds.Number,
            "Boolean" => Kinds.Boolean,
            "Promise" or "PromiseLike" => Kinds.Promise,
            _ => Kinds.Object,
        };
    }

    private static Kinds Text(string text)
    {
        if (text.Length == 0) return Kinds.Any;
        if (text is "string" || text[0] is '"' or '\'' or '`') return Kinds.Text;
        if (text is "number" or "bigint" || text[0] is >= '0' and <= '9' || text.Length > 1 && text[0] == '-' && text[1] is >= '0' and <= '9') return Kinds.Number;
        if (text is "boolean" or "true" or "false") return Kinds.Boolean;
        if (text is "any" or "unknown" or "object" or "{}") return Kinds.Any;
        if (text is "never" or "void" or "null" or "undefined" or "symbol" or "unique symbol") return Kinds.None;
        if (text[0] == '[' || text.EndsWith("[]", StringComparison.Ordinal) || text.StartsWith("readonly ", StringComparison.Ordinal)) return Kinds.List;
        return Kinds.Any;
    }
}

internal static class DotNetKinds
{
    internal static Held Of(ITypeSymbol type)
    {
        if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable) type = nullable.TypeArguments[0];
        if (type.TypeKind is TypeKind.TypeParameter or TypeKind.Dynamic or TypeKind.Error || type.SpecialType == SpecialType.System_Object) return new(Kinds.Any, Kinds.None);
        if (type is IArrayTypeSymbol array) return new(Kinds.List, Of(array.ElementType).Kinds);
        switch (type.SpecialType)
        {
            case SpecialType.System_String:
            case SpecialType.System_Char:
                return new(Kinds.Text, Kinds.None);
            case SpecialType.System_Boolean:
                return new(Kinds.Boolean, Kinds.None);
            case SpecialType.System_SByte:
            case SpecialType.System_Byte:
            case SpecialType.System_Int16:
            case SpecialType.System_UInt16:
            case SpecialType.System_Int32:
            case SpecialType.System_UInt32:
            case SpecialType.System_Int64:
            case SpecialType.System_UInt64:
            case SpecialType.System_Single:
            case SpecialType.System_Double:
            case SpecialType.System_Decimal:
                return new(Kinds.Number, Kinds.None);
            case SpecialType.System_DateTime:
                return new(Kinds.Date, Kinds.None);
        }

        var name = type.ContainingNamespace?.ToDisplayString() + "." + type.MetadataName;
        switch (name)
        {
            case "System.Guid":
            case "System.DateOnly":
            case "System.TimeOnly":
                return new(Kinds.Text, Kinds.None);
            case "System.Half":
            case "System.Int128":
            case "System.UInt128":
                return new(Kinds.Number, Kinds.None);
            case "System.DateTimeOffset":
                return new(Kinds.Date, Kinds.None);
            case "System.Text.Json.JsonElement":
            case "System.Text.Json.Nodes.JsonNode":
                return new(Kinds.Any, Kinds.None);
        }

        var converter = type.GetAttributes().FirstOrDefault(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Text.Json.Serialization.JsonConverterAttribute");
        if (type.TypeKind == TypeKind.Enum)
        {
            if (converter is null) return new(Kinds.Number, Kinds.None);
            var written = converter.ConstructorArguments.FirstOrDefault().Value as INamedTypeSymbol;
            return written?.OriginalDefinition.ToDisplayString() is "System.Text.Json.Serialization.JsonStringEnumConverter" or "System.Text.Json.Serialization.JsonStringEnumConverter<TEnum>"
                ? new(Kinds.Text, Kinds.None)
                : new(Kinds.Any, Kinds.None);
        }

        if (converter is not null) return new(Kinds.Any, Kinds.None);
        var implemented = type is INamedTypeSymbol { TypeKind: TypeKind.Interface } own ? type.AllInterfaces.Add(own) : type.AllInterfaces;
        if (implemented.Any(candidate => candidate.OriginalDefinition.ToDisplayString() is "System.Collections.Generic.IDictionary<TKey, TValue>" or "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>" or "System.Collections.IDictionary")) return new(Kinds.Object, Kinds.None);
        var enumerable = implemented.FirstOrDefault(candidate => candidate.OriginalDefinition.ToDisplayString() == "System.Collections.Generic.IEnumerable<T>");
        if (enumerable is not null) return new(Kinds.List, Of(enumerable.TypeArguments[0]).Kinds);
        return new(Kinds.Object, Kinds.None);
    }

    internal static bool Fits(Held value, Held vendor, bool read)
    {
        if (value.Kinds.HasFlag(Kinds.Any) || vendor.Kinds.HasFlag(Kinds.Any)) return true;
        if (Overlaps(value.Kinds & ~Kinds.List, vendor.Kinds, read)) return true;
        return value.Kinds.HasFlag(Kinds.List) && vendor.Kinds.HasFlag(Kinds.List)
            && (value.Items == Kinds.None || vendor.Items == Kinds.None || value.Items.HasFlag(Kinds.Any) || vendor.Items.HasFlag(Kinds.Any) || Overlaps(value.Items & ~Kinds.List, vendor.Items, read) || value.Items.HasFlag(Kinds.List) && vendor.Items.HasFlag(Kinds.List));
    }

    private static bool Overlaps(Kinds value, Kinds vendor, bool read)
        => (value & vendor) != Kinds.None || read && value.HasFlag(Kinds.Date) && vendor.HasFlag(Kinds.Text);

    internal static string Name(Kinds kinds)
    {
        var names = new[] { (Kinds.Text, "text"), (Kinds.Number, "a number"), (Kinds.Boolean, "a boolean"), (Kinds.Date, "a date"), (Kinds.List, "a list"), (Kinds.Object, "an object"), (Kinds.Function, "a function"), (Kinds.Promise, "a promise") }
            .Where(pair => kinds.HasFlag(pair.Item1)).Select(pair => pair.Item2).ToArray();
        return names.Length == 0 ? "no value" : names.Length == 1 ? names[0] : string.Join(", ", names.Take(names.Length - 1)) + " or " + names[names.Length - 1];
    }
}
