using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.RenderingAndDelivery;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS049PartialOfAGenericTypeNamesItsView : DiagnosticAnalyzer
{
    public const string Id = "ALIS049";

    private const string Category = "Alis.Reactive.Analyzers";
    private const string MemberPartials = "Alis.Reactive.RenderingAndDelivery.MemberPartials";
    private const string Renders = "PartialFor";
    private const int TheMembersOwnName = 2;

    private static readonly Dictionary<SpecialType, string> Keywords = new()
    {
        [SpecialType.System_Boolean] = "bool",
        [SpecialType.System_Byte] = "byte",
        [SpecialType.System_SByte] = "sbyte",
        [SpecialType.System_Int16] = "short",
        [SpecialType.System_UInt16] = "ushort",
        [SpecialType.System_Int32] = "int",
        [SpecialType.System_UInt32] = "uint",
        [SpecialType.System_Int64] = "long",
        [SpecialType.System_UInt64] = "ulong",
        [SpecialType.System_Single] = "float",
        [SpecialType.System_Double] = "double",
        [SpecialType.System_Decimal] = "decimal",
        [SpecialType.System_Char] = "char",
        [SpecialType.System_String] = "string",
        [SpecialType.System_Object] = "object",
    };

    private static readonly DiagnosticDescriptor NamesNoView = new(
        Id,
        "A partial of a generic type names its view",
        "'{0}' renders a member of {1}, a generic type that names no partial view: pass the view name to Html.PartialFor",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(NamesNoView);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(Start);
    }

    private static void Start(CompilationStartAnalysisContext start)
    {
        var partials = start.Compilation.GetTypeByMetadataName(MemberPartials);
        if (partials is null) return;
        start.RegisterOperationAction(render => Render(render, partials), OperationKind.Invocation);
    }

    private static void Render(OperationAnalysisContext render, INamedTypeSymbol partials)
    {
        var invocation = (IInvocationOperation)render.Operation;
        var method = invocation.TargetMethod.ReducedFrom ?? invocation.TargetMethod;
        if (method.Name != Renders || method.Parameters.Length != TheMembersOwnName || !SymbolEqualityComparer.Default.Equals(method.ContainingType, partials)) return;
        if (invocation.TargetMethod.TypeArguments.LastOrDefault() is not INamedTypeSymbol member || !IsGeneric(member)) return;
        var lambda = invocation.Arguments.Last().Value.Syntax;
        render.ReportDiagnostic(Diagnostic.Create(NamesNoView, lambda.GetLocation(), lambda.ToString(), Named(member)));
    }

    private static bool IsGeneric(INamedTypeSymbol type)
    {
        for (var held = type; held is not null; held = held.ContainingType)
        {
            if (held.TypeArguments.Length != 0) return true;
        }

        return false;
    }

    private static string Named(ITypeSymbol type)
    {
        if (Keywords.TryGetValue(type.SpecialType, out var keyword)) return keyword;
        if (type is IArrayTypeSymbol array) return Named(array.ElementType) + "[" + new string(',', array.Rank - 1) + "]";
        if (type is not INamedTypeSymbol named) return type.Name;
        if (named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T) return Named(named.TypeArguments[0]) + "?";
        return named.TypeArguments.Length == 0 ? named.Name : named.Name + "<" + string.Join(", ", named.TypeArguments.Select(Named)) + ">";
    }
}
