using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.Realtime;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS046PushHoldsOneObject : DiagnosticAnalyzer
{
    public const string Id = "ALIS046";

    private const string Category = "Alis.Reactive.Analyzers";
    private const string Hub = "Alis.Reactive.Realtime.SignalRHub";
    private const string Pushes = "Push";
    private const string NameParameter = "name";
    private const string DeclaredByParameter = "declaredBy";
    private const string ItsOwnConverter = "System.Text.Json.Serialization.JsonConverterAttribute";
    private const string Node = "System.Text.Json.Nodes.JsonNode";
    private const string Scalar = "a scalar";
    private const string List = "a list";

    private static readonly string[] ScalarTypes =
    [
        "System.Half", "System.Int128", "System.UInt128", "System.DateTimeOffset", "System.DateOnly", "System.TimeOnly", "System.TimeSpan", "System.Guid",
        "System.Uri", "System.Version", "System.Type", "System.Text.Json.JsonElement", "System.Text.Json.JsonDocument",
    ];

    private static readonly string[] Memories = ["System.Memory`1", "System.ReadOnlyMemory`1"];

    private static readonly string[] Dictionaries = ["System.Collections.IDictionary", "System.Collections.Generic.IDictionary`2", "System.Collections.Generic.IReadOnlyDictionary`2"];

    private static readonly string[] Lists = ["System.Collections.Generic.IAsyncEnumerable`1"];

    private static readonly Dictionary<SpecialType, string> Keywords = new()
    {
        [SpecialType.System_Boolean] = "bool",
        [SpecialType.System_Byte] = "byte",
        [SpecialType.System_SByte] = "sbyte",
        [SpecialType.System_Char] = "char",
        [SpecialType.System_Decimal] = "decimal",
        [SpecialType.System_Double] = "double",
        [SpecialType.System_Single] = "float",
        [SpecialType.System_Int32] = "int",
        [SpecialType.System_UInt32] = "uint",
        [SpecialType.System_IntPtr] = "nint",
        [SpecialType.System_UIntPtr] = "nuint",
        [SpecialType.System_Int64] = "long",
        [SpecialType.System_UInt64] = "ulong",
        [SpecialType.System_Int16] = "short",
        [SpecialType.System_UInt16] = "ushort",
        [SpecialType.System_Object] = "object",
        [SpecialType.System_String] = "string",
    };

    private static readonly DiagnosticDescriptor WrittenAsNoObject = new(
        Id,
        "A hub push's message is one object",
        "The push '{0}' declares its message as {1}, which the hub's JSON writes as {2}, and a page's handler reads the one object a push holds; declare the message as a class whose members the hub writes, as Push<StatusChange>() does",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(WrittenAsNoObject);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(Start);
    }

    private static void Start(CompilationStartAnalysisContext start)
    {
        var compilation = start.Compilation;
        var hub = compilation.GetTypeByMetadataName(Hub);
        if (hub is null) return;

        var json = new JsonTypes(
            compilation.GetTypeByMetadataName(ItsOwnConverter),
            compilation.GetTypeByMetadataName(Node),
            Known(compilation, ScalarTypes),
            Known(compilation, Memories),
            Known(compilation, Dictionaries),
            Known(compilation, Lists));
        start.RegisterOperationAction(push => Declared(push, hub, json), OperationKind.Invocation);
    }

    private static ImmutableArray<INamedTypeSymbol> Known(Compilation compilation, string[] names)
        => names.Select(compilation.GetTypeByMetadataName).OfType<INamedTypeSymbol>().ToImmutableArray();

    private static void Declared(OperationAnalysisContext push, INamedTypeSymbol hub, JsonTypes json)
    {
        var invocation = (IInvocationOperation)push.Operation;
        var method = invocation.TargetMethod;
        if (method.Name != Pushes || method.TypeArguments.Length != 1 || !SymbolEqualityComparer.Default.Equals(method.ContainingType.OriginalDefinition, hub)) return;

        var message = method.TypeArguments[0];
        if (WrittenAs(message, json) is not { } written) return;

        var at = invocation.Syntax is InvocationExpressionSyntax { Expression: GenericNameSyntax { TypeArgumentList.Arguments: { Count: 1 } arguments } } ? arguments[0].GetLocation() : invocation.Syntax.GetLocation();
        push.ReportDiagnostic(Diagnostic.Create(WrittenAsNoObject, at, PushName(invocation, push.ContainingSymbol), Named(message), written));
    }

    private static string? WrittenAs(ITypeSymbol type, JsonTypes json)
    {
        if (HasItsOwnConverter(type, json)) return null;
        if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable) return WrittenAs(nullable.TypeArguments[0], json);
        if (type is IArrayTypeSymbol array) return array is { Rank: 1, ElementType.SpecialType: SpecialType.System_Byte } ? Scalar : List;
        if (type.TypeKind is TypeKind.Enum or TypeKind.Delegate || Keywords.ContainsKey(type.SpecialType) || type.SpecialType == SpecialType.System_DateTime) return Scalar;
        if (json.Scalars.Any(scalar => Is(type, scalar)) || IsANode(type, json.Node)) return Scalar;
        if (json.Memories.Any(memory => Is(type.OriginalDefinition, memory)))
            return ((INamedTypeSymbol)type).TypeArguments[0].SpecialType == SpecialType.System_Byte ? Scalar : List;
        if (json.Dictionaries.Any(dictionary => IsOrImplements(type, dictionary))) return null;
        if (json.Lists.Any(list => IsOrImplements(type, list)) || type.SpecialType == SpecialType.System_Collections_IEnumerable || type.AllInterfaces.Any(contract => contract.SpecialType == SpecialType.System_Collections_IEnumerable)) return List;
        return null;
    }

    private static bool HasItsOwnConverter(ITypeSymbol type, JsonTypes json)
        => json.ItsOwnConverter is { } attribute && type.GetAttributes().Any(held => Derives(held.AttributeClass, attribute));

    private static bool Derives(INamedTypeSymbol? type, INamedTypeSymbol from)
    {
        for (var at = type; at is not null; at = at.BaseType)
        {
            if (Is(at, from)) return true;
        }

        return false;
    }

    private static bool IsANode(ITypeSymbol type, INamedTypeSymbol? node) => node is not null && Derives(type as INamedTypeSymbol, node);

    private static bool IsOrImplements(ITypeSymbol type, INamedTypeSymbol contract)
        => Is(type.OriginalDefinition, contract) || type.AllInterfaces.Any(implemented => Is(implemented.OriginalDefinition, contract));

    private static bool Is(ITypeSymbol type, ITypeSymbol other) => SymbolEqualityComparer.Default.Equals(type, other);

    private static string PushName(IInvocationOperation invocation, ISymbol? declaring)
    {
        var name = invocation.Arguments.FirstOrDefault(argument => argument.Parameter?.Name == NameParameter);
        if (name is { ArgumentKind: ArgumentKind.Explicit } && !(name.Value.ConstantValue is { HasValue: true, Value: null }))
            return name.Value.ConstantValue is { HasValue: true, Value: string named } ? named : name.Value.Syntax.ToString();

        var declaredBy = invocation.Arguments.FirstOrDefault(argument => argument.Parameter?.Name == DeclaredByParameter);
        var member = declaredBy?.Value.ConstantValue is { HasValue: true, Value: string written } ? written : DeclaringMember(declaring);
        return CamelCase(member);
    }

    private static string DeclaringMember(ISymbol? declaring)
        => declaring is IMethodSymbol { AssociatedSymbol: { } associated } ? associated.Name : declaring?.Name ?? "";

    private static string CamelCase(string name)
    {
        if (name.Length == 0 || !char.IsUpper(name[0])) return name;

        var letters = name.ToCharArray();
        for (var at = 0; at < letters.Length; at++)
        {
            if (at == 1 && !char.IsUpper(letters[at])) break;

            var hasNext = at + 1 < letters.Length;
            if (at > 0 && hasNext && !char.IsUpper(letters[at + 1]))
            {
                if (letters[at + 1] == ' ') letters[at] = char.ToLowerInvariant(letters[at]);
                break;
            }

            letters[at] = char.ToLowerInvariant(letters[at]);
        }

        return new string(letters);
    }

    private static string Named(ITypeSymbol type)
    {
        if (Keywords.TryGetValue(type.SpecialType, out var keyword)) return keyword;
        if (type is IArrayTypeSymbol)
        {
            var ranks = new StringBuilder();
            var element = type;
            while (element is IArrayTypeSymbol level)
            {
                ranks.Append('[').Append(',', level.Rank - 1).Append(']');
                element = level.ElementType;
            }

            return Named(element) + ranks;
        }

        if (type is not INamedTypeSymbol named) return type.Name;
        if (named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T) return Named(named.TypeArguments[0]) + "?";
        if (named.TypeArguments.Length == 0) return named.Name;

        var written = new StringBuilder(named.Name).Append('<');
        written.Append(string.Join(", ", named.TypeArguments.Select(Named)));
        return written.Append('>').ToString();
    }

    private sealed class JsonTypes(
        INamedTypeSymbol? itsOwnConverter,
        INamedTypeSymbol? node,
        ImmutableArray<INamedTypeSymbol> scalars,
        ImmutableArray<INamedTypeSymbol> memories,
        ImmutableArray<INamedTypeSymbol> dictionaries,
        ImmutableArray<INamedTypeSymbol> lists)
    {
        internal INamedTypeSymbol? ItsOwnConverter { get; } = itsOwnConverter;

        internal INamedTypeSymbol? Node { get; } = node;

        internal ImmutableArray<INamedTypeSymbol> Scalars { get; } = scalars;

        internal ImmutableArray<INamedTypeSymbol> Memories { get; } = memories;

        internal ImmutableArray<INamedTypeSymbol> Dictionaries { get; } = dictionaries;

        internal ImmutableArray<INamedTypeSymbol> Lists { get; } = lists;
    }
}
