using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;

namespace Alis.Reactive.TestRules;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TEST012TestCarriesItsPromise : DiagnosticAnalyzer
{
    public const string Id = "TEST012";

    private const string Title = "A test carries the one promise it proves, and a mutant names one a test carries";
    private const string World = "Alis.Reactive.Conformance.World.";
    private const string When = "When";
    private const string MutantsFile = "mutants.jsonl";
    private const string MutantsId = "id";
    private const string MutantsTest = "test";

    private static readonly char[] Separators = ['/', '\\'];

    private static readonly DiagnosticDescriptor NoMark = new(
        Id,
        Title,
        "'{0}' carries no [FailsFor]; a test names the one promise it proves",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor NoConstant = new(
        Id,
        Title,
        "'{0}' names its promise by a value of its own; [FailsFor] and a [TestCase] row's first argument take a constant of Promises, which the spec generates",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor Unnamed = new(
        Id,
        Title,
        "'{0}' has a [TestCase] row that names no promise; a row's first argument is the constant of Promises it proves",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor Beside = new(
        Id,
        Title,
        "'{0}' carries [FailsFor] beside [TestCase] rows; each row names its promise by its first argument, so remove [FailsFor]",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor Fixture = new(
        Id,
        Title,
        "'{0}' holds a test and is not named When and its situation; name the fixture for the situation its tests share",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor Gate = new(
        Id,
        Title,
        "'{0}' never arms {1}, which its promise holds; arm the gate before the gesture and release it once it is held",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor Twice = new(
        Id,
        Title,
        "'{0}' proves {1}, which '{2}' proves already; a promise has one test or one row",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.CompilationEnd);

    private static readonly DiagnosticDescriptor NoCatcher = new(
        Id,
        Title,
        "Mutant '{0}' names {1}, which no test carries; every mutant has a test that catches it",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.CompilationEnd);

    private static readonly DiagnosticDescriptor NoRow = new(
        Id,
        Title,
        "This line of mutants.jsonl is no mutant row; a row is one JSON object of texts that holds its id and its test",
        TestCode.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.CompilationEnd);

    private static readonly ImmutableArray<DiagnosticDescriptor> Rules = ImmutableArray.Create(NoMark, NoConstant, Unnamed, Beside, Fixture, Gate, Twice, NoCatcher, NoRow);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => Rules;

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(Start);
    }

    private static void Start(CompilationStartAnalysisContext start)
    {
        var test = start.Compilation.GetTypeByMetadataName(TestCode.NUnitsTest);
        var failsFor = start.Compilation.GetTypeByMetadataName(World + "FailsForAttribute");
        var promises = start.Compilation.GetTypeByMetadataName(World + "Promises");
        if (test is null || failsFor is null || promises is null) return;

        var row = start.Compilation.GetTypeByMetadataName(TestCode.NUnitsTestCase);
        var holds = start.Compilation.GetTypeByMetadataName(World + "HoldsAttribute");
        var constants = promises.GetTypeMembers()
            .SelectMany(group => group.GetMembers().OfType<IFieldSymbol>())
            .Where(constant => constant.IsConst && constant.ConstantValue is string)
            .ToImmutableArray();
        var taken = new ConcurrentBag<(IFieldSymbol Promise, IMethodSymbol Test, Location Mark)>();

        start.RegisterSymbolAction(read => ReadTest(read, test, failsFor), SymbolKind.Method);
        start.RegisterSymbolAction(read => ReadFixture(read, test), SymbolKind.NamedType);
        start.RegisterOperationAction(read => ReadMark(read, test, failsFor, row, promises, taken), OperationKind.Attribute);
        if (holds is not null) start.RegisterOperationBlockAction(read => ReadGates(read, test, failsFor, holds, constants));
        start.RegisterCompilationEndAction(read => ReadEveryTest(read, promises, taken));
    }

    private static void ReadTest(SymbolAnalysisContext context, INamedTypeSymbol test, INamedTypeSymbol failsFor)
    {
        var method = (IMethodSymbol)context.Symbol;
        if (!method.GetAttributes().Any(applied => Is(applied.AttributeClass, test)) || !TestCode.RowsOf(method, test).IsEmpty) return;

        if (!method.GetAttributes().Any(applied => Is(applied.AttributeClass, failsFor)))
            context.ReportDiagnostic(Diagnostic.Create(NoMark, method.Locations[0], method.Name));
    }

    private static void ReadFixture(SymbolAnalysisContext context, INamedTypeSymbol test)
    {
        var fixture = (INamedTypeSymbol)context.Symbol;
        if (!fixture.GetMembers().OfType<IMethodSymbol>().Any(method => TestCode.IsATest(method, test))) return;

        var name = fixture.Name;
        var namedForItsSituation = name.Length > When.Length && name.StartsWith(When, StringComparison.Ordinal) && char.IsUpper(name[When.Length]);
        if (!namedForItsSituation) context.ReportDiagnostic(Diagnostic.Create(Fixture, fixture.Locations[0], name));
    }

    private static void ReadMark(
        OperationAnalysisContext context, INamedTypeSymbol test, INamedTypeSymbol failsFor, INamedTypeSymbol? row, INamedTypeSymbol promises,
        ConcurrentBag<(IFieldSymbol Promise, IMethodSymbol Test, Location Mark)> taken)
    {
        var applied = (IAttributeOperation)context.Operation;
        if (applied.Operation is not IObjectCreationOperation created) return;
        if (context.ContainingSymbol is not IMethodSymbol method || !TestCode.IsATest(method, test)) return;

        var isARow = Is(created.Constructor?.ContainingType, row);
        if (!isARow && !Is(created.Constructor?.ContainingType, failsFor)) return;

        if (!isARow && !TestCode.RowsOf(method, test).IsEmpty)
        {
            context.ReportDiagnostic(Diagnostic.Create(Beside, applied.Syntax.GetLocation(), method.Name));
            return;
        }

        var named = isARow ? FirstOfTheRow(created) : Unwrapped(created.Arguments[0].Value);
        if (named is null)
        {
            context.ReportDiagnostic(Diagnostic.Create(Unnamed, applied.Syntax.GetLocation(), method.Name));
            return;
        }

        if (named is IFieldReferenceOperation { Field: { IsConst: true } promise } && IsOf(promise, promises))
        {
            taken.Add((promise, method, applied.Syntax.GetLocation()));
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(NoConstant, named.Syntax.GetLocation(), method.Name));
    }

    private static IOperation? FirstOfTheRow(IObjectCreationOperation created)
    {
        if (created.Arguments.Length == 0) return null;

        var first = created.Arguments[0];
        var value = Unwrapped(first.Value);
        if (first.Parameter is not { IsParams: true } || value is not IArrayCreationOperation listed) return value;
        return listed.Initializer?.ElementValues.FirstOrDefault() is { } item ? Unwrapped(item) : null;
    }

    private static void ReadGates(
        OperationBlockAnalysisContext context, INamedTypeSymbol test, INamedTypeSymbol failsFor, INamedTypeSymbol holds, ImmutableArray<IFieldSymbol> constants)
    {
        if (context.OwningSymbol is not IMethodSymbol method || !TestCode.IsATest(method, test)) return;

        var carried = method.GetAttributes().Where(applied => Is(applied.AttributeClass, failsFor)).ToList();
        var values = carried.Count == 1 && carried[0].ConstructorArguments.Length == 1 ? new[] { carried[0].ConstructorArguments[0].Value } : [];
        var proven = values.Concat(TestCode.RowsOf(method, test).Select(TestCode.ArgumentsOf).Where(given => given.Length > 0).Select(given => given[0].Value))
            .OfType<string>()
            .Select(value => constants.FirstOrDefault(constant => (string)constant.ConstantValue! == value))
            .OfType<IFieldSymbol>();

        var named = new HashSet<IFieldSymbol>(
            context.OperationBlocks.SelectMany(block => block.DescendantsAndSelf()).OfType<IFieldReferenceOperation>().Select(read => read.Field),
            SymbolEqualityComparer.Default);
        var unarmed = proven.SelectMany(promise => GatesOf(promise, holds)).Where(gate => !named.Contains(gate)).Distinct((IEqualityComparer<IFieldSymbol>)SymbolEqualityComparer.Default);
        foreach (var gate in unarmed)
            context.ReportDiagnostic(Diagnostic.Create(Gate, method.Locations[0], method.Name, gate.ContainingType.Name + "." + gate.Name));
    }

    private static void ReadEveryTest(
        CompilationAnalysisContext context, INamedTypeSymbol promises, ConcurrentBag<(IFieldSymbol Promise, IMethodSymbol Test, Location Mark)> taken)
    {
        var byPromise = taken.GroupBy(carried => carried.Promise, (IEqualityComparer<IFieldSymbol>)SymbolEqualityComparer.Default)
            .ToDictionary(tests => tests.Key, tests => tests.OrderBy(carried => carried.Mark.SourceTree?.FilePath, StringComparer.Ordinal).ThenBy(carried => carried.Mark.SourceSpan.Start).ToList(), (IEqualityComparer<IFieldSymbol>)SymbolEqualityComparer.Default);

        foreach (var tests in byPromise.Values.Where(tests => tests.Count > 1))
        {
            foreach (var later in tests.Skip(1))
                context.ReportDiagnostic(Diagnostic.Create(Twice, later.Mark, later.Test.Name, NameOf(later.Promise, promises), tests[0].Test.Name));
        }

        var carriedPromises = new HashSet<string>(byPromise.Keys.Select(promise => NameOf(promise, promises)), StringComparer.Ordinal);
        foreach (var rows in context.Options.AdditionalFiles.Where(IsAMutantsFile).OrderBy(rows => rows.Path, StringComparer.Ordinal))
            ReadMutants(context, rows, promises.Name + ".", carriedPromises);
    }

    private static void ReadMutants(CompilationAnalysisContext context, AdditionalText rows, string inPromises, HashSet<string> carried)
    {
        if (rows.GetText(context.CancellationToken) is not { } text) return;

        foreach (var line in text.Lines)
        {
            var written = line.ToString();
            if (string.IsNullOrWhiteSpace(written)) continue;

            var at = Location.Create(rows.Path, line.Span, text.Lines.GetLinePositionSpan(line.Span));
            var fields = FieldsOf(written);
            if (fields is null || !fields.TryGetValue(MutantsId, out var id) || !fields.TryGetValue(MutantsTest, out var promise))
            {
                context.ReportDiagnostic(Diagnostic.Create(NoRow, at));
                continue;
            }

            if (!carried.Contains(inPromises + promise))
                context.ReportDiagnostic(Diagnostic.Create(NoCatcher, at, id, inPromises + promise));
        }
    }

    private static bool IsAMutantsFile(AdditionalText rows)
    {
        var parts = rows.Path.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 && parts[parts.Length - 1] == MutantsFile;
    }

    private static Dictionary<string, string>? FieldsOf(string written)
    {
        var at = 0;
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!Takes(written, ref at, '{')) return null;
        if (Takes(written, ref at, '}')) return Ends(written, at) ? fields : null;

        while (true)
        {
            if (TextAt(written, ref at) is not { } key || !Takes(written, ref at, ':') || TextAt(written, ref at) is not { } value || fields.ContainsKey(key)) return null;
            fields.Add(key, value);
            if (Takes(written, ref at, ',')) continue;
            return Takes(written, ref at, '}') && Ends(written, at) ? fields : null;
        }
    }

    private static bool Takes(string written, ref int at, char expected)
    {
        while (at < written.Length && char.IsWhiteSpace(written[at])) at++;
        if (at >= written.Length || written[at] != expected) return false;
        at++;
        return true;
    }

    private static bool Ends(string written, int at)
    {
        while (at < written.Length && char.IsWhiteSpace(written[at])) at++;
        return at == written.Length;
    }

    private static string? TextAt(string written, ref int at)
    {
        if (!Takes(written, ref at, '"')) return null;

        var text = new StringBuilder();
        while (at < written.Length)
        {
            var next = written[at++];
            if (next == '"') return text.ToString();
            if (next < ' ') return null;
            if (next != '\\')
            {
                text.Append(next);
                continue;
            }

            if (at >= written.Length) return null;
            var escaped = written[at++];
            switch (escaped)
            {
                case '"' or '\\' or '/': text.Append(escaped); break;
                case 'b': text.Append('\b'); break;
                case 'f': text.Append('\f'); break;
                case 'n': text.Append('\n'); break;
                case 'r': text.Append('\r'); break;
                case 't': text.Append('\t'); break;
                case 'u' when at + 4 <= written.Length && ushort.TryParse(written.Substring(at, 4), System.Globalization.NumberStyles.HexNumber, null, out var unit):
                    text.Append((char)unit);
                    at += 4;
                    break;
                default: return null;
            }
        }

        return null;
    }

    private static IEnumerable<IFieldSymbol> GatesOf(IFieldSymbol promise, INamedTypeSymbol holds)
    {
        foreach (var mark in promise.GetAttributes().Where(applied => Is(applied.AttributeClass, holds) && applied.ConstructorArguments.Length == 1))
        {
            var held = mark.ConstructorArguments[0];
            if (held.Kind != TypedConstantKind.Enum || held.Type is not INamedTypeSymbol gates) continue;

            var gate = gates.GetMembers().OfType<IFieldSymbol>().FirstOrDefault(member => member.HasConstantValue && Equals(member.ConstantValue, held.Value));
            if (gate is not null) yield return gate;
        }
    }

    private static IOperation Unwrapped(IOperation value)
    {
        while (value is IConversionOperation { IsImplicit: true } converted) value = converted.Operand;
        return value;
    }

    private static bool IsOf(IFieldSymbol constant, INamedTypeSymbol promises)
    {
        for (var holder = constant.ContainingType?.ContainingType; holder is not null; holder = holder.ContainingType)
            if (Is(holder, promises)) return true;
        return false;
    }

    private static string NameOf(IFieldSymbol promise, INamedTypeSymbol promises) => promises.Name + "." + promise.ContainingType.Name + "." + promise.Name;

    private static bool Is(ITypeSymbol? type, INamedTypeSymbol? expected) => expected is not null && SymbolEqualityComparer.Default.Equals(type, expected);
}
