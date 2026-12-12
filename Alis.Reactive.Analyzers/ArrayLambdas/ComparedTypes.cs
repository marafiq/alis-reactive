using Microsoft.CodeAnalysis;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

internal static class ComparedTypes
{
    private const string Clock = "System";

    private const int BytesOfTheWidestWholeAFloatHolds = 2;

    internal static bool IsNumber(ITypeSymbol? type) => IsWhole(type) || IsFraction(type);

    internal static bool IsChar(ITypeSymbol? type) => Underlying(type)?.SpecialType == SpecialType.System_Char;

    internal static bool IsDecimal(ITypeSymbol? type) => Underlying(type)?.SpecialType == SpecialType.System_Decimal;

    internal static bool IsInt(ITypeSymbol? type) => Underlying(type)?.SpecialType == SpecialType.System_Int32;

    internal static bool IsFraction(ITypeSymbol? type) => Underlying(type)?.SpecialType is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal;

    internal static bool IsWhole(ITypeSymbol? type) => Whole(type) is not null;

    internal static bool WidensAFloat(ITypeSymbol? from, ITypeSymbol? to)
        => Underlying(from)?.SpecialType == SpecialType.System_Single && Underlying(to)?.SpecialType == SpecialType.System_Double;

    internal static bool Narrows(ITypeSymbol? from, ITypeSymbol? to)
    {
        if (Underlying(to)?.SpecialType == SpecialType.System_Single)
            return Underlying(from)?.SpecialType == SpecialType.System_Double || Whole(from) is { Bytes: > BytesOfTheWidestWholeAFloatHolds };
        if (Whole(to) is not { } whole) return false;
        if (IsFraction(from)) return true;
        if (Whole(from) is not { } cast) return false;
        var holdsEvery = cast.Signed == whole.Signed ? whole.Bytes >= cast.Bytes : !cast.Signed && whole.Bytes > cast.Bytes;
        return !holdsEvery;
    }

    internal static bool KeyedAlike(ITypeSymbol? one, ITypeSymbol? other) => KeyOf(one) is { } key && key == KeyOf(other);

    internal static ITypeSymbol? Underlying(ITypeSymbol? type)
        => type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : type;

    internal static bool IsNullable(ITypeSymbol? type) => type?.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;

    private static (int Bytes, bool Signed)? Whole(ITypeSymbol? type) => Underlying(type)?.SpecialType switch
    {
        SpecialType.System_SByte => (1, true),
        SpecialType.System_Byte => (1, false),
        SpecialType.System_Int16 => (2, true),
        SpecialType.System_UInt16 => (2, false),
        SpecialType.System_Int32 => (4, true),
        SpecialType.System_UInt32 => (4, false),
        SpecialType.System_Int64 => (8, true),
        SpecialType.System_UInt64 => (8, false),
        _ => null,
    };

    private static string? KeyOf(ITypeSymbol? type)
    {
        var underlying = Underlying(type);
        if (underlying?.SpecialType == SpecialType.System_DateTime) return nameof(SpecialType.System_DateTime);
        if (underlying is not INamedTypeSymbol { ContainingNamespace: { } held } named || held.ToDisplayString() != Clock) return null;
        return named.MetadataName is "DateTimeOffset" or "TimeSpan" or "DateOnly" or "TimeOnly" ? named.MetadataName : null;
    }
}
