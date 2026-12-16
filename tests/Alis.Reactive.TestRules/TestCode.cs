using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.TestRules;

internal static class TestCode
{
    internal const string Category = "Alis.Reactive.TestRules";
    internal const string NUnitsTest = "NUnit.Framework.TestAttribute";
    internal const string NUnitsTestCase = "NUnit.Framework.TestCaseAttribute";
    internal const string NUnitsAssert = "NUnit.Framework.Assert";
    internal const string NUnitsConstraint = "NUnit.Framework.Constraints.IResolveConstraint";

    private const string Playwright = "Microsoft.Playwright";
    private const string Harness = "Harness";
    private const string That = "That";

    private static readonly char[] Separators = ['/', '\\'];

    internal static bool IsOfPlaywright(ISymbol symbol) => symbol.ContainingAssembly?.Name == Playwright;

    internal static bool IsInTheHarness(SyntaxTree tree)
    {
        var parts = tree.FilePath.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
        return parts.Take(parts.Length - 1).Contains(Harness, StringComparer.Ordinal);
    }

    internal static bool IsATest(IMethodSymbol method, INamedTypeSymbol test)
    {
        var row = test.ContainingAssembly.GetTypeByMetadataName(NUnitsTestCase);
        return method.GetAttributes().Any(applied => Is(applied.AttributeClass, test) || Is(applied.AttributeClass, row));
    }

    internal static ImmutableArray<AttributeData> RowsOf(IMethodSymbol method, INamedTypeSymbol test)
    {
        var row = test.ContainingAssembly.GetTypeByMetadataName(NUnitsTestCase);
        return row is null ? ImmutableArray<AttributeData>.Empty : method.GetAttributes().Where(applied => Is(applied.AttributeClass, row)).ToImmutableArray();
    }

    internal static ImmutableArray<TypedConstant> ArgumentsOf(AttributeData row)
    {
        var given = row.ConstructorArguments;
        var taken = row.AttributeConstructor?.Parameters ?? ImmutableArray<IParameterSymbol>.Empty;
        if (given.Length == 0 || taken.Length != given.Length || !taken[taken.Length - 1].IsParams) return given;

        var listed = given[given.Length - 1];
        if (listed.Kind != TypedConstantKind.Array || listed.IsNull) return given.RemoveAt(given.Length - 1);
        return given.RemoveAt(given.Length - 1).AddRange(listed.Values);
    }

    internal static IParameterSymbol? RowParameter(IOperation value, INamedTypeSymbol? test)
    {
        if (test is null || Written(value) is not IParameterReferenceOperation { Parameter: { ContainingSymbol: IMethodSymbol method } parameter }) return null;
        if (RowsOf(method, test).IsEmpty) return null;

        var body = value;
        while (body.Parent is not null) body = body.Parent;
        return body.DescendantsAndSelf().Any(written => Writes(written, parameter)) ? null : parameter;
    }

    internal static IEnumerable<(int Row, object? Value, Location At)> RowValuesOf(IParameterSymbol parameter, INamedTypeSymbol test)
    {
        if (parameter.ContainingSymbol is not IMethodSymbol method) yield break;

        var rows = RowsOf(method, test);
        for (var row = 0; row < rows.Length; row++)
        {
            var given = ArgumentsOf(rows[row]);
            var written = rows[row].ApplicationSyntaxReference?.GetSyntax() as AttributeSyntax;
            if (parameter.Ordinal < given.Length)
            {
                foreach (var value in ValuesOf(given[parameter.Ordinal])) yield return (row, value, PlaceOf(written, parameter.Ordinal, given.Length));
            }
            else if (parameter.HasExplicitDefaultValue)
            {
                var defaulted = parameter.DeclaringSyntaxReferences.Select(declared => declared.GetSyntax()).OfType<ParameterSyntax>().FirstOrDefault()?.Default?.Value;
                yield return (row, parameter.ExplicitDefaultValue, defaulted?.GetLocation() ?? PlaceOf(written, -1, given.Length));
            }
        }
    }

    internal static Location PlaceOf(AttributeData row)
        => row.ApplicationSyntaxReference?.GetSyntax().GetLocation() ?? Location.None;

    internal static IOperation Written(IOperation value)
    {
        while (value is IConversionOperation { IsImplicit: true } converted) value = converted.Operand;
        return value;
    }

    internal static bool IsAssertThat(IInvocationOperation called, INamedTypeSymbol assert)
        => called.TargetMethod.Name == That && SymbolEqualityComparer.Default.Equals(called.TargetMethod.ContainingType, assert);

    internal static IOperation? ConstraintOf(IInvocationOperation that, INamedTypeSymbol constraint)
        => that.Arguments.FirstOrDefault(given => SymbolEqualityComparer.Default.Equals(given.Parameter?.Type, constraint))?.Value;

    internal static Location NameOf(IInvocationOperation called) => called.Syntax switch
    {
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax reached } => reached.Name.GetLocation(),
        InvocationExpressionSyntax { Expression: MemberBindingExpressionSyntax bound } => bound.Name.GetLocation(),
        InvocationExpressionSyntax written => written.Expression.GetLocation(),
        _ => called.Syntax.GetLocation(),
    };

    internal static Location NameOf(IMemberReferenceOperation read) => read.Syntax switch
    {
        MemberAccessExpressionSyntax reached => reached.Name.GetLocation(),
        MemberBindingExpressionSyntax bound => bound.Name.GetLocation(),
        _ => read.Syntax.GetLocation(),
    };

    private static IEnumerable<object?> ValuesOf(TypedConstant given)
    {
        if (given.Kind != TypedConstantKind.Array) return [given.Value];
        return given.IsNull ? [null] : given.Values.SelectMany(ValuesOf);
    }

    private static Location PlaceOf(AttributeSyntax? written, int ordinal, int count)
    {
        if (written is null) return Location.None;

        var positional = written.ArgumentList?.Arguments.Where(given => given.NameEquals is null && given.NameColon is null).ToList() ?? [];
        return ordinal >= 0 && positional.Count == count ? positional[ordinal].GetLocation() : written.GetLocation();
    }

    private static bool Writes(IOperation operation, IParameterSymbol parameter) => operation switch
    {
        IAssignmentOperation assigned => IsTheParameter(assigned.Target, parameter),
        IIncrementOrDecrementOperation stepped => IsTheParameter(stepped.Target, parameter),
        IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } given => IsTheParameter(given.Value, parameter),
        IVariableDeclaratorOperation { Symbol.IsRef: true, Initializer: { } held } => IsTheParameter(held.Value, parameter),
        _ => false,
    };

    private static bool IsTheParameter(IOperation target, IParameterSymbol parameter) => target switch
    {
        IParameterReferenceOperation read => SymbolEqualityComparer.Default.Equals(read.Parameter, parameter),
        ITupleOperation tuple => tuple.Elements.Any(element => IsTheParameter(element, parameter)),
        _ => false,
    };

    private static bool Is(ITypeSymbol? type, INamedTypeSymbol? expected)
        => expected is not null && SymbolEqualityComparer.Default.Equals(type, expected);
}
