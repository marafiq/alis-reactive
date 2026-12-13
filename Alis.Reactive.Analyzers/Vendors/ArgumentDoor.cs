using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Alis.Reactive.Analyzers.TypeKnowledge;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.Vendors;

internal sealed class ArgumentDoor
{
    private ArgumentDoor(string member, int position, string receiver, ITypeSymbol value, Location positionLocation, Location valueLocation, bool handed, Held held, bool readsNull)
    {
        Member = member;
        Position = position;
        Receiver = receiver;
        Value = value;
        PositionLocation = positionLocation;
        ValueLocation = valueLocation;
        Handed = handed;
        Held = held;
        ReadsNull = readsNull;
    }

    internal string Member { get; }
    internal int Position { get; }
    internal string Receiver { get; }
    internal ITypeSymbol Value { get; }
    internal Location PositionLocation { get; }
    internal Location ValueLocation { get; }
    internal bool Handed { get; }
    internal Held Held { get; }
    internal bool ReadsNull { get; }

    internal static void Register(CompilationStartAnalysisContext start, Action<CompilationAnalysisContext, ArgumentDoor> read)
    {
        var declarations = start.Compilation.GetTypeByMetadataName(DeclarationDoor.Declarations);
        if (declarations is null || VendorContract.Read(start.Options, start.CancellationToken) is not { } table) return;
        var reads = declarations.GetMembers("Argument").OfType<IMethodSymbol>().ToImmutableHashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
        var hands = declarations.GetMembers("Event").Concat(declarations.GetMembers("Callback")).OfType<IMethodSymbol>().Where(method => method.IsGenericMethod)
            .ToImmutableHashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
        var answers = declarations.GetMembers("Answer").OfType<IMethodSymbol>().ToImmutableHashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
        var handings = new ConcurrentBag<(INamedTypeSymbol Receiver, SyntaxNode? Call)>();
        var known = new ConcurrentDictionary<SyntaxNode, Source>();
        var calls = new ConcurrentBag<(INamedTypeSymbol Receiver, string Member, int Position, ITypeSymbol Value, Location PositionLocation, Location ValueLocation)>();
        RootMemberDoor.Register(start, (_, door) =>
        {
            if (door.Door is not ("Event" or "Callback")) return;
            var signatures = door.Vendor is { Kind: "property" or "readonly", Callable: true, HasSignatures: true } member ? member.Signatures : ImmutableArray<ImmutableArray<VendorContract.Parameter>>.Empty;
            var seen = table.TryArguments(door.Path, door.Name, out var arguments) ? arguments : null;
            if (!signatures.IsDefaultOrEmpty || seen is not null) known.TryAdd(door.Syntax, new Source(signatures.IsDefault ? [] : signatures, seen));
        });
        start.RegisterOperationAction(context =>
        {
            var call = (IInvocationOperation)context.Operation;
            var method = call.TargetMethod.OriginalDefinition;
            if (hands.Contains(method) && call.TargetMethod.TypeArguments[0] is INamedTypeSymbol handed)
            {
                handings.Add((handed.OriginalDefinition, call.Syntax));
            }
            else if (answers.Contains(method) && call.TargetMethod.TypeArguments[0] is INamedTypeSymbol answered)
            {
                handings.Add((answered.OriginalDefinition, null));
            }
            else if (reads.Contains(method) && call.Arguments.Length == 1 && call.Arguments[0].Value.ConstantValue is { HasValue: true, Value: int position }
                && context.ContainingSymbol.ContainingType is { } receiver && call.Syntax is InvocationExpressionSyntax invocation)
            {
                var value = invocation.Expression is GenericNameSyntax generic ? generic.TypeArgumentList.Arguments[0].GetLocation()
                    : invocation.Expression is MemberAccessExpressionSyntax { Name: GenericNameSyntax named } ? named.TypeArgumentList.Arguments[0].GetLocation() : invocation.GetLocation();
                calls.Add((receiver.OriginalDefinition, DeclarationDoor.Named(context.ContainingSymbol), position, call.TargetMethod.TypeArguments[0], call.Arguments[0].Value.Syntax.GetLocation(), value));
            }
        }, OperationKind.Invocation);
        start.RegisterCompilationEndAction(context =>
        {
            var sources = new Dictionary<INamedTypeSymbol, List<Source?>>(SymbolEqualityComparer.Default);
            foreach (var handing in handings)
            {
                if (!sources.TryGetValue(handing.Receiver, out var list)) sources[handing.Receiver] = list = [];
                list.Add(handing.Call is not null && known.TryGetValue(handing.Call, out var source) ? source : null);
            }

            foreach (var call in calls)
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                if (!sources.TryGetValue(call.Receiver, out var list) || list.Any(source => source is null)) continue;
                var held = new Held(Kinds.None, Kinds.None);
                var readsNull = false;
                var handed = false;
                foreach (var source in list)
                {
                    foreach (var at in source!.At(call.Position))
                    {
                        handed = true;
                        held = held.With(at.Held);
                        readsNull |= at.ReadsNull;
                    }
                }

                read(context, new ArgumentDoor(call.Member, call.Position, call.Receiver.Name, call.Value, call.PositionLocation, call.ValueLocation, handed, held, readsNull));
            }
        });
    }

    private sealed class Source(ImmutableArray<ImmutableArray<VendorContract.Parameter>> signatures, IReadOnlyDictionary<int, (Held Held, bool ReadsNull)>? seen)
    {
        internal IEnumerable<(Held Held, bool ReadsNull)> At(int position)
        {
            foreach (var parameter in signatures.SelectMany(signature => signature))
            {
                if (parameter.Position == position || parameter.Rest && parameter.Position <= position) yield return (parameter.Held, parameter.ReadsNull);
            }

            if (seen is not null && seen.TryGetValue(position, out var argument)) yield return argument;
        }
    }
}
