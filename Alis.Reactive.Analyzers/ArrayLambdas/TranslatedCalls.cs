using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

internal enum Translation
{
    Read,
    Trimmed,
    ByTheCulture,
    Ordinal,
    Matched,
    OverItsItems,
    Lookup,
}

internal sealed class TranslatedCalls
{
    private const string Regex = "System.Text.RegularExpressions.Regex";
    private const string RegexOptions = "System.Text.RegularExpressions.RegexOptions";
    private const string Enumerable = "System.Linq.Enumerable";
    private const string MemoryExtensions = "System.MemoryExtensions";
    private const string Comparison = "System.StringComparison";
    private const string EnumerableOfT = "System.Collections.Generic.IEnumerable`1";
    private const string EqualityComparerOfT = "System.Collections.Generic.IEqualityComparer`1";
    private const string ListOfT = "System.Collections.Generic.List`1";
    private const string HashSetOfT = "System.Collections.Generic.HashSet`1";
    private const string ReadOnlyCollectionOfT = "System.Collections.Generic.IReadOnlyCollection`1";
    private const string CollectionOfT = "System.Collections.Generic.ICollection`1";
    private const string ReadOnlySpanOfT = "System.ReadOnlySpan`1";
    private const string Predicate = "System.Func`2";
    private const string DateTimeOffset = "System.DateTimeOffset";
    private const string DateOnly = "System.DateOnly";
    private const string TimeOnly = "System.TimeOnly";

    private static readonly ImmutableArray<string> ClockParts = ImmutableArray.Create("Year", "Month", "Day", "Hour", "Minute", "Second", "DayOfWeek");
    private static readonly ImmutableArray<string> DayParts = ImmutableArray.Create("Year", "Month", "Day", "DayOfWeek");
    private static readonly ImmutableArray<string> TimeParts = ImmutableArray.Create("Hour", "Minute", "Second");

    private readonly ImmutableDictionary<ISymbol, Translation> _table;

    private TranslatedCalls(ImmutableDictionary<ISymbol, Translation> table) => _table = table;

    internal static TranslatedCalls Of(Compilation compilation)
    {
        var table = ImmutableDictionary.CreateBuilder<ISymbol, Translation>(SymbolEqualityComparer.Default);
        var text = compilation.GetSpecialType(SpecialType.System_String);
        var comparison = compilation.GetTypeByMetadataName(Comparison);
        var options = compilation.GetTypeByMetadataName(RegexOptions);

        Add(table, Translation.Read, PropertyOf(text, "Length"));
        Add(table, Translation.Read, MethodsOf(text, "Trim"));
        Add(table, Translation.Read, MethodsOf(text, "TrimStart"));
        Add(table, Translation.Read, MethodsOf(text, "TrimEnd"));
        Add(table, Translation.Trimmed, MethodsOf(text, "TrimStart", IsAParamsCharArray));
        Add(table, Translation.Trimmed, MethodsOf(text, "TrimEnd", IsAParamsCharArray));
        Add(table, Translation.Read, MethodsOf(text, "ToUpperInvariant"));
        Add(table, Translation.Read, MethodsOf(text, "ToLowerInvariant"));
        Add(table, Translation.Read, MethodsOf(text, "ToUpper"));
        Add(table, Translation.Read, MethodsOf(text, "ToLower"));
        Add(table, Translation.Read, MethodsOf(text, "Contains", IsText));
        Add(table, Translation.Read, MethodsOf(text, "Contains", IsAChar));
        Add(table, Translation.Ordinal, MethodsOf(text, "StartsWith", IsText, parameter => Is(parameter, comparison)));
        Add(table, Translation.Ordinal, MethodsOf(text, "EndsWith", IsText, parameter => Is(parameter, comparison)));
        Add(table, Translation.ByTheCulture, MethodsOf(text, "StartsWith", IsText));
        Add(table, Translation.ByTheCulture, MethodsOf(text, "EndsWith", IsText));
        Add(table, Translation.Read, MethodsOf(text, "IsNullOrEmpty", IsText));
        Add(table, Translation.Read, MethodsOf(text, "IsNullOrWhiteSpace", IsText));

        var regex = compilation.GetTypeByMetadataName(Regex);
        Add(table, Translation.Matched, MethodsOf(regex, "IsMatch", IsText, IsText).Where(method => method.IsStatic));
        Add(table, Translation.Matched, MethodsOf(regex, "IsMatch", IsText, IsText, parameter => Is(parameter, options)).Where(method => method.IsStatic));

        var linq = compilation.GetTypeByMetadataName(Enumerable);
        Add(table, Translation.Read, MethodsOf(linq, "Any", IsAnEnumerable));
        Add(table, Translation.OverItsItems, MethodsOf(linq, "Any", IsAnEnumerable, IsAPredicate));
        Add(table, Translation.OverItsItems, MethodsOf(linq, "All", IsAnEnumerable, IsAPredicate));
        Add(table, Translation.Read, MethodsOf(linq, "Count", IsAnEnumerable));
        Add(table, Translation.OverItsItems, MethodsOf(linq, "Count", IsAnEnumerable, IsAPredicate));
        Add(table, Translation.Lookup, MethodsOf(linq, "Contains", IsAnEnumerable, IsATypeParameter));
        Add(table, Translation.Lookup, MethodsOf(linq, "Contains", IsAnEnumerable, IsATypeParameter, IsAnEqualityComparer));

        Add(table, Translation.Read, PropertyOf(compilation.GetTypeByMetadataName(ListOfT), "Count"));
        Add(table, Translation.Read, PropertyOf(compilation.GetTypeByMetadataName(ReadOnlyCollectionOfT), "Count"));
        Add(table, Translation.Read, PropertyOf(compilation.GetTypeByMetadataName(CollectionOfT), "Count"));
        Add(table, Translation.Lookup, MethodsOf(compilation.GetTypeByMetadataName(ListOfT), "Contains", IsATypeParameter));
        Add(table, Translation.Lookup, MethodsOf(compilation.GetTypeByMetadataName(HashSetOfT), "Contains", IsATypeParameter));
        var spans = compilation.GetTypeByMetadataName(MemoryExtensions);
        Add(table, Translation.Lookup, MethodsOf(spans, "Contains", IsAReadOnlySpan, IsATypeParameter));
        Add(table, Translation.Lookup, MethodsOf(spans, "Contains", IsAReadOnlySpan, IsATypeParameter, IsAnEqualityComparer));

        var nullable = compilation.GetSpecialType(SpecialType.System_Nullable_T);
        Add(table, Translation.Read, PropertyOf(nullable, "HasValue"));
        Add(table, Translation.Read, PropertyOf(nullable, "Value"));

        foreach (var part in ClockParts)
        {
            Add(table, Translation.Read, PropertyOf(compilation.GetSpecialType(SpecialType.System_DateTime), part));
            Add(table, Translation.Read, PropertyOf(compilation.GetTypeByMetadataName(DateTimeOffset), part));
        }

        foreach (var part in DayParts) Add(table, Translation.Read, PropertyOf(compilation.GetTypeByMetadataName(DateOnly), part));
        foreach (var part in TimeParts) Add(table, Translation.Read, PropertyOf(compilation.GetTypeByMetadataName(TimeOnly), part));

        return new TranslatedCalls(table.ToImmutable());
    }

    internal Translation? Of(IOperation read) => read switch
    {
        IInvocationOperation call when _table.TryGetValue(call.TargetMethod.OriginalDefinition, out var translation) => translation,
        IPropertyReferenceOperation { Instance: not null } member when _table.TryGetValue(member.Property.OriginalDefinition, out var translation) => translation,
        _ => null,
    };

    private static void Add(ImmutableDictionary<ISymbol, Translation>.Builder table, Translation translation, IEnumerable<ISymbol> members)
    {
        foreach (var member in members) table[member] = translation;
    }

    private static IEnumerable<ISymbol> PropertyOf(INamedTypeSymbol? type, string name)
        => type is null ? [] : type.GetMembers(name).OfType<IPropertySymbol>().Where(property => property.Parameters.Length == 0);

    private static IEnumerable<IMethodSymbol> MethodsOf(INamedTypeSymbol? type, string name, params Func<IParameterSymbol, bool>[] parameters)
        => type is null
            ? []
            : type.GetMembers(name).OfType<IMethodSymbol>().Where(method => method.Parameters.Length == parameters.Length
                && method.Parameters.Select((parameter, at) => parameters[at](parameter)).All(matches => matches));

    private static bool IsText(IParameterSymbol parameter) => parameter.Type.SpecialType == SpecialType.System_String;

    private static bool IsAChar(IParameterSymbol parameter) => parameter.Type.SpecialType == SpecialType.System_Char;

    private static bool IsAParamsCharArray(IParameterSymbol parameter)
        => parameter.IsParams && parameter.Type is IArrayTypeSymbol { ElementType.SpecialType: SpecialType.System_Char };

    private static bool IsATypeParameter(IParameterSymbol parameter) => parameter.Type.TypeKind == TypeKind.TypeParameter;

    private static bool IsAnEnumerable(IParameterSymbol parameter) => IsOf(parameter, EnumerableOfT);

    private static bool IsAPredicate(IParameterSymbol parameter) => IsOf(parameter, Predicate);

    private static bool IsAnEqualityComparer(IParameterSymbol parameter) => IsOf(parameter, EqualityComparerOfT);

    private static bool IsAReadOnlySpan(IParameterSymbol parameter) => IsOf(parameter, ReadOnlySpanOfT);

    private static bool IsOf(IParameterSymbol parameter, string definition)
        => parameter.Type is INamedTypeSymbol { IsGenericType: true } type && MetadataNameOf(type.OriginalDefinition) == definition;

    private static bool Is(IParameterSymbol parameter, INamedTypeSymbol? type) => type is not null && SymbolEqualityComparer.Default.Equals(parameter.Type, type);

    private static string MetadataNameOf(INamedTypeSymbol type)
        => type.ContainingNamespace is { IsGlobalNamespace: false } held ? held.ToDisplayString() + "." + type.MetadataName : type.MetadataName;
}
