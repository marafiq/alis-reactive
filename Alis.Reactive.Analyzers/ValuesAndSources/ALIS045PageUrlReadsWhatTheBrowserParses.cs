using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.ValuesAndSources;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS045PageUrlReadsWhatTheBrowserParses : DiagnosticAnalyzer
{
    public const string Id = "ALIS045";

    private const string Category = "Alis.Reactive.Analyzers";
    private const string PageUrl = "Alis.Reactive.RequestsAndResponses.PageUrl`1";
    private const string Reads = "Read";
    private const char MemberApart = '.';

    private static readonly (string Type, string Name)[] TextTheBrowserDoesNotParse =
    [
        ("System.Guid", "Guid"),
        ("System.TimeSpan", "TimeSpan"),
        ("System.DateOnly", "DateOnly"),
    ];

    private static readonly DiagnosticDescriptor NotParsedAsDotNetParsesIt = new(
        Id,
        "A page URL read takes a type the browser parses as .NET does",
        "'{0}' reads {1}, a {2} the page's URL holds as text, which the browser does not parse as .NET parses a {2}: read a member that holds text, or read it on the server",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor AnEnum = new(
        Id,
        "A page URL read takes a type the browser parses as .NET does",
        "'{0}' reads {1}, an enum the page's URL holds by its name or its number, which the browser does not read as the enum's value: read a member that holds text, or read it on the server",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly ImmutableArray<DiagnosticDescriptor> Rules = ImmutableArray.Create(NotParsedAsDotNetParsesIt, AnEnum);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => Rules;

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(Start);
    }

    private static void Start(CompilationStartAnalysisContext start)
    {
        var pageUrl = start.Compilation.GetTypeByMetadataName(PageUrl);
        if (pageUrl is null) return;

        var unparsed = TextTheBrowserDoesNotParse
            .Select(type => (Symbol: start.Compilation.GetTypeByMetadataName(type.Type), type.Name))
            .Where(type => type.Symbol is not null)
            .Select(type => (Symbol: (ITypeSymbol)type.Symbol!, type.Name))
            .ToImmutableArray();
        start.RegisterOperationAction(read => Read(read, pageUrl, unparsed), OperationKind.Invocation);
    }

    private static void Read(OperationAnalysisContext read, INamedTypeSymbol pageUrl, ImmutableArray<(ITypeSymbol Symbol, string Name)> unparsed)
    {
        var invocation = (IInvocationOperation)read.Operation;
        var method = invocation.TargetMethod;
        if (method.Name != Reads || method.TypeArguments.Length != 1 || !SymbolEqualityComparer.Default.Equals(method.ContainingType.OriginalDefinition, pageUrl)) return;
        if (invocation.Arguments.FirstOrDefault()?.Value.Syntax is not LambdaExpressionSyntax { ExpressionBody: { } body } member) return;
        if (MemberPath(body, ParameterOf(member)) is not { } name) return;

        var held = Underlying(method.TypeArguments[0]);
        if (held.TypeKind == TypeKind.Enum)
        {
            read.ReportDiagnostic(Diagnostic.Create(AnEnum, member.GetLocation(), member.ToString(), name));
            return;
        }

        var type = held.SpecialType == SpecialType.System_Char ? "char" : NameOf(held, unparsed);
        if (type is null) return;
        read.ReportDiagnostic(Diagnostic.Create(NotParsedAsDotNetParsesIt, member.GetLocation(), member.ToString(), name, type));
    }

    private static ITypeSymbol Underlying(ITypeSymbol value)
        => value is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : value;

    private static string? NameOf(ITypeSymbol held, ImmutableArray<(ITypeSymbol Symbol, string Name)> unparsed)
    {
        foreach (var type in unparsed)
        {
            if (SymbolEqualityComparer.Default.Equals(held, type.Symbol)) return type.Name;
        }

        return null;
    }

    private static string? ParameterOf(LambdaExpressionSyntax member) => member switch
    {
        SimpleLambdaExpressionSyntax simple => simple.Parameter.Identifier.ValueText,
        ParenthesizedLambdaExpressionSyntax { ParameterList.Parameters.Count: 1 } parenthesized => parenthesized.ParameterList.Parameters[0].Identifier.ValueText,
        _ => null,
    };

    private static string? MemberPath(ExpressionSyntax body, string? parameter)
    {
        var names = new List<string>();
        var node = body;
        while (node is MemberAccessExpressionSyntax access)
        {
            names.Insert(0, access.Name.Identifier.ValueText);
            node = access.Expression;
        }

        return node is IdentifierNameSyntax { Identifier.ValueText: var reached } && reached == parameter && names.Count > 0 ? string.Join(MemberApart.ToString(), names) : null;
    }
}
