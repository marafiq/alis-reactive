using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.TypeKnowledge;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS050DictionaryKeyIsNamedAlike : DiagnosticAnalyzer
{
    public const string Id = "ALIS050";

    private const string Category = "Alis.Reactive.Analyzers";
    private const string Expression = "System.Linq.Expressions.Expression`1";
    private const string Instant = "System.DateTimeOffset";
    private const string ItsOwnConverter = "System.Text.Json.Serialization.JsonConverterAttribute";
    private const string Pipeline = "Alis.Reactive.TriggersAndPipelines.Pipeline`1";
    private const string Binds = "Input";
    private const string InputFields = "Alis.Reactive.RenderingAndDelivery.InputFields";
    private const string Renders = "InputField";

    private static readonly string[] Dictionaries = ["System.Collections.Generic.IDictionary`2", "System.Collections.Generic.IReadOnlyDictionary`2"];

    private static readonly string[] Requests =
    [
        "Alis.Reactive.TriggersAndPipelines.QueryParts`1",
        "Alis.Reactive.TriggersAndPipelines.QueriedParts`1",
        "Alis.Reactive.TriggersAndPipelines.BodyParts`1",
        "Alis.Reactive.TriggersAndPipelines.BodiedParts`1",
        "Alis.Reactive.TriggersAndPipelines.WholeBodyParts`1",
        "Alis.Reactive.TriggersAndPipelines.JsonBody`1",
        "Alis.Reactive.TriggersAndPipelines.UrlEncodedBody`1",
        "Alis.Reactive.TriggersAndPipelines.MultipartBody`1",
        "Alis.Reactive.TriggersAndPipelines.CondensedRequests",
    ];

    private static readonly DiagnosticDescriptor NamedApart = new(
        Id,
        "A dictionary a request sends or an input binds is keyed by a type both names write alike",
        "'{0}' reaches an entry of a dictionary keyed by {1}, which cannot be sent: System.Text.Json and MVC's binding name write its keys apart, as {2} and {3}, so a JSON body and form data name one entry two ways; key it by text or a number",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(NamedApart);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(Start);
    }

    private static void Start(CompilationStartAnalysisContext start)
    {
        var compilation = start.Compilation;
        var expression = compilation.GetTypeByMetadataName(Expression);
        var instant = compilation.GetTypeByMetadataName(Instant);
        var dictionaries = Dictionaries.Select(compilation.GetTypeByMetadataName).OfType<INamedTypeSymbol>().ToImmutableArray();
        var requests = Requests.Select(compilation.GetTypeByMetadataName).OfType<INamedTypeSymbol>().ToImmutableArray();
        if (expression is null || instant is null || dictionaries.IsEmpty) return;
        var doors = new Doors(requests, compilation.GetTypeByMetadataName(Pipeline), compilation.GetTypeByMetadataName(InputFields));
        var keys = new Keys(dictionaries, instant, compilation.GetTypeByMetadataName(ItsOwnConverter));
        start.RegisterOperationAction(send => Send(send, expression, doors, keys), OperationKind.Invocation);
    }

    private static void Send(OperationAnalysisContext send, INamedTypeSymbol expression, Doors doors, Keys keys)
    {
        var invocation = (IInvocationOperation)send.Operation;
        if (!doors.Take(invocation.TargetMethod.ReducedFrom ?? invocation.TargetMethod)) return;
        foreach (var argument in invocation.Arguments)
        {
            if (argument.Parameter is not { } parameter || !SymbolEqualityComparer.Default.Equals(parameter.Type.OriginalDefinition, expression)) continue;
            if (argument.Value.Syntax is not LambdaExpressionSyntax lambda || BodyOf(argument.Value) is not { } body) continue;
            if (KeyReached(body, keys) is not { } key) continue;
            var (json, mvc) = key.SpecialType == SpecialType.System_DateTime
                ? ("2026-11-17T08:30:00", "11/17/2026 08:30:00")
                : ("2026-11-17T08:30:00+00:00", "11/17/2026 08:30:00 +00:00");
            send.ReportDiagnostic(Diagnostic.Create(NamedApart, lambda.GetLocation(), lambda.ToString(), key.Name, json, mvc));
        }
    }

    private static IOperation? BodyOf(IOperation member)
        => member.DescendantsAndSelf().OfType<IAnonymousFunctionOperation>().FirstOrDefault() is { Body.Operations: { Length: 1 } operations } && operations[0] is IReturnOperation { ReturnedValue: { } returned }
            ? returned
            : null;

    private static ITypeSymbol? KeyReached(IOperation body, Keys keys)
    {
        for (var node = body; node is not null;)
        {
            switch (node)
            {
                case IPropertyReferenceOperation { Arguments.Length: 1, Instance: { Type: { } holder } instance }:
                    if (keys.ApartIn(holder) is { } key) return key;
                    node = instance;
                    break;
                case IInvocationOperation { Arguments.Length: 1, Instance: { Type: { } holder } instance }:
                    if (keys.ApartIn(holder) is { } called) return called;
                    node = instance;
                    break;
                case IMemberReferenceOperation member:
                    node = member.Instance;
                    break;
                case IInvocationOperation call:
                    node = call.Instance;
                    break;
                case IArrayElementReferenceOperation position:
                    node = position.ArrayReference;
                    break;
                default:
                    node = null;
                    break;
            }
        }

        return null;
    }

    private sealed class Doors(ImmutableArray<INamedTypeSymbol> requests, INamedTypeSymbol? pipeline, INamedTypeSymbol? fields)
    {
        internal bool Take(IMethodSymbol method)
        {
            var owner = method.ContainingType.OriginalDefinition;
            return requests.Contains(owner, SymbolEqualityComparer.Default)
                || (method.Name == Binds && SymbolEqualityComparer.Default.Equals(owner, pipeline))
                || (method.Name == Renders && SymbolEqualityComparer.Default.Equals(owner, fields));
        }
    }

    private sealed class Keys(ImmutableArray<INamedTypeSymbol> dictionaries, INamedTypeSymbol instant, INamedTypeSymbol? itsOwnConverter)
    {
        internal ITypeSymbol? ApartIn(ITypeSymbol holder)
        {
            if (itsOwnConverter is not null && holder.GetAttributes().Any(held => Derives(held.AttributeClass, itsOwnConverter))) return null;
            foreach (var contract in holder is INamedTypeSymbol named ? holder.AllInterfaces.Add(named) : holder.AllInterfaces)
            {
                if (!dictionaries.Contains(contract.OriginalDefinition, SymbolEqualityComparer.Default)) continue;
                var key = contract.TypeArguments[0];
                if (key.SpecialType == SpecialType.System_DateTime || SymbolEqualityComparer.Default.Equals(key, instant)) return key;
            }

            return null;
        }

        private static bool Derives(INamedTypeSymbol? attribute, INamedTypeSymbol converter)
        {
            for (var held = attribute; held is not null; held = held.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(held, converter)) return true;
            }

            return false;
        }
    }
}
