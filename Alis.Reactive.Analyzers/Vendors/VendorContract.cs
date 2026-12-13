using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Alis.Reactive.Analyzers.Vendors;

internal sealed class VendorContract
{
    private readonly ImmutableDictionary<(string Module, string Name), int> _types;

    private readonly ImmutableDictionary<(string Module, string Name), (Table Table, string Id)> _roots;

    private readonly ImmutableDictionary<string, Probe> _probes;

    private VendorContract(ImmutableDictionary<(string Module, string Name), int> types, ImmutableDictionary<(string Module, string Name), (Table Table, string Id)> roots, ImmutableDictionary<string, Probe> probes)
    {
        _types = types;
        _roots = roots;
        _probes = probes;
    }

    internal bool TryMember(string module, string type, string name, string path, CancellationToken cancellationToken, out Member? member)
    {
        member = null;
        if (Count(module, type, path) != 1) return false;
        _probes.TryGetValue(Folder(path), out var probe);
        var hasRoot = _roots.TryGetValue((module, type), out var root);
        if (hasRoot) member = root.Table.Find(root.Id, name, new HashSet<string>(StringComparer.Ordinal), cancellationToken);
        Member? seen = null;
        if (probe is not null && probe.Members.TryGetValue((module, type), out var observed)) observed.TryGetValue(name, out seen);
        if (member is not null && seen?.Seen is { } kinds) member = member.Seeing(kinds);
        if (member is null && seen is not null) member = hasRoot && root.Table.Conceals(root.Id, name, new HashSet<string>(StringComparer.Ordinal), cancellationToken) ? seen.Concealing() : seen;
        if (member is not null && probe is not null && probe.TakesNull.Contains((module, type, name))) member = member.TakingNull();
        return true;
    }

    internal bool DeclaresEvent(string module, string type, string name, CancellationToken cancellationToken)
    {
        if (!_types.TryGetValue((module, type), out var count) || count != 1 || !_roots.TryGetValue((module, type), out var root)) return false;
        return root.Table.DeclaresEvent(root.Id, name, cancellationToken);
    }

    internal bool TryArguments(string path, string name, out IReadOnlyDictionary<int, (Held Held, bool ReadsNull)> arguments)
    {
        arguments = new Dictionary<int, (Held Held, bool ReadsNull)>();
        if (!_probes.TryGetValue(Folder(path), out var probe) || !probe.Arguments.TryGetValue(name, out var seen)) return false;
        arguments = seen;
        return true;
    }

    internal sealed class Parameter(int position, bool rest, Held held, bool readsNull)
    {
        internal int Position { get; } = position;
        internal bool Rest { get; } = rest;
        internal Held Held { get; } = held;
        internal bool ReadsNull { get; } = readsNull;
    }

    internal sealed class Member
    {
        internal Member(string kind, bool callable, bool hasSignatures, bool returnsPromise, bool optional, bool readsNull, bool writesNull, bool resultReadsNull, bool? callbackTakesNull, (string Module, string Location)? documentedNull, ImmutableArray<(string Kind, string Value)> events, bool returnsNonFunction, string? eventAnswer, bool holdsPromise)
        {
            HoldsPromise = holdsPromise;
            Kind = kind;
            Callable = callable;
            HasSignatures = hasSignatures;
            ReturnsPromise = returnsPromise;
            Optional = optional;
            ReadsNull = readsNull;
            WritesNull = writesNull;
            ResultReadsNull = resultReadsNull;
            CallbackTakesNull = callbackTakesNull;
            DocumentedNull = documentedNull;
            Events = events;
            ReturnsNonFunction = returnsNonFunction;
            EventAnswer = eventAnswer;
        }

        internal bool HoldsPromise { get; private set; }

        internal Held? Read { get; private set; }

        internal Held? Write { get; private set; }

        internal Held? Returns { get; private set; }

        internal Held? Seen { get; private set; }

        internal bool Concealed { get; private set; }

        internal ImmutableArray<ImmutableArray<Parameter>> Signatures { get; private set; } = [];

        internal Member TakingNull()
        {
            var copy = Copy();
            copy.WritesNull = true;
            return copy;
        }

        internal Member Holding(Held? read, Held? write, Held? returns, ImmutableArray<ImmutableArray<Parameter>> signatures)
        {
            var copy = Copy();
            copy.Read = read;
            copy.Write = write;
            copy.Returns = returns;
            copy.Signatures = signatures;
            return copy;
        }

        internal Member Seeing(Held seen)
        {
            var copy = Copy();
            copy.Seen = seen;
            copy.Read = Read?.With(seen) ?? seen;
            copy.Write = Write?.With(seen) ?? seen;
            copy.HoldsPromise = HoldsPromise || seen.Kinds.HasFlag(Kinds.Promise);
            return copy;
        }

        internal Member Concealing()
        {
            var copy = Copy();
            copy.Concealed = true;
            return copy;
        }

        private Member Copy() => (Member)MemberwiseClone();
        internal ImmutableArray<(string Kind, string Value)> Events { get; }
        internal bool ReturnsNonFunction { get; }
        internal string? EventAnswer { get; }
        internal string Kind { get; }
        internal bool Callable { get; }
        internal bool HasSignatures { get; }
        internal bool ReturnsPromise { get; }
        internal bool Optional { get; }
        internal bool ReadsNull { get; }
        internal bool WritesNull { get; private set; }
        internal bool ResultReadsNull { get; }
        internal bool? CallbackTakesNull { get; }
        internal (string Module, string Location)? DocumentedNull { get; }
    }

    private sealed class Table
    {
        private readonly ImmutableDictionary<(string Type, string Name), Member> _members;
        private readonly ImmutableDictionary<string, ImmutableArray<string>> _bases;
        private readonly ImmutableDictionary<string, ImmutableArray<(string Name, Member Member)>> _byType;
        private readonly ImmutableHashSet<(string Type, string Name)> _concealed;

        internal Table(ImmutableDictionary<(string Type, string Name), Member> members, ImmutableDictionary<string, ImmutableArray<string>> bases, ImmutableHashSet<(string Type, string Name)> concealed)
        {
            _members = members;
            _bases = bases;
            _concealed = concealed;
            _byType = members.GroupBy(pair => pair.Key.Type).ToImmutableDictionary(group => group.Key, group => group.Select(pair => (pair.Key.Name, pair.Value)).ToImmutableArray());
        }

        internal bool DeclaresEvent(string type, string name, CancellationToken cancellationToken)
        {
            if (Find(type, name, new HashSet<string>(StringComparer.Ordinal), cancellationToken) is { Kind: "property" or "readonly", Callable: true }) return true;
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var member in Members(type, new HashSet<string>(StringComparer.Ordinal), cancellationToken))
            {
                if (!names.Add(member.Name) || member.Member.Kind != "method") continue;
                foreach (var selector in member.Member.Events)
                {
                    if (selector.Kind == "name" && selector.Value == name) return true;
                    if (selector.Kind == "keys" && Find(selector.Value, name, new HashSet<string>(StringComparer.Ordinal), cancellationToken) is not null) return true;
                }
            }

            return false;
        }

        private IEnumerable<(string Name, Member Member)> Members(string type, HashSet<string> visited, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!visited.Add(type)) yield break;
            if (_byType.TryGetValue(type, out var members))
                foreach (var member in members) yield return member;
            if (!_bases.TryGetValue(type, out var bases)) yield break;
            foreach (var parent in bases)
                foreach (var member in Members(parent, visited, cancellationToken)) yield return member;
        }

        internal bool Conceals(string type, string name, HashSet<string> visited, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!visited.Add(type)) return false;
            if (_concealed.Contains((type, name))) return true;
            return _bases.TryGetValue(type, out var bases) && bases.Any(parent => Conceals(parent, name, visited, cancellationToken));
        }

        internal Member? Find(string type, string name, HashSet<string> visited, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!visited.Add(type)) return null;
            if (_members.TryGetValue((type, name), out var member)) return member;
            if (!_bases.TryGetValue(type, out var bases)) return null;
            foreach (var parent in bases)
            {
                if (Find(parent, name, visited, cancellationToken) is { } inherited) return inherited;
            }

            return null;
        }
    }

    internal int Count(string module, string name, string path)
    {
        var declared = _types.TryGetValue((module, name), out var count) ? count : 0;
        return declared == 0 && _probes.TryGetValue(Folder(path), out var probe) && probe.Types.Contains((module, name)) ? 1 : declared;
    }

    private static string Folder(string path)
    {
        var normal = path.Replace('\\', '/');
        return normal.Substring(0, normal.LastIndexOf('/') + 1);
    }

    internal static bool IsProbe(string path)
    {
        var normal = path.Replace('\\', '/');
        return normal.EndsWith(".probe.tsv", StringComparison.Ordinal);
    }

    internal static bool IsTable(string path)
    {
        var normal = path.Replace('\\', '/');
        return string.Equals(normal.Substring(normal.LastIndexOf('/') + 1), "vendor-contract.tsv", StringComparison.Ordinal);
    }

    internal static VendorContract? Read(AnalyzerOptions options, CancellationToken cancellationToken)
    {
        var types = ImmutableDictionary.CreateBuilder<(string Module, string Name), int>();
        var roots = ImmutableDictionary.CreateBuilder<(string Module, string Name), (Table Table, string Id)>();
        var read = false;
        var probes = new Dictionary<string, (HashSet<(string Module, string Name)> Types, Dictionary<(string Module, string Name), Dictionary<string, Member>> Members, HashSet<(string Module, string Type, string Name)> TakesNull, Dictionary<string, Dictionary<int, (Held Held, bool ReadsNull)>> Arguments)>(StringComparer.Ordinal);
        foreach (var file in options.AdditionalFiles)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (IsProbe(file.Path))
            {
                var folder = Folder(file.Path);
                if (!probes.TryGetValue(folder, out var probe)) probes[folder] = probe = (new HashSet<(string Module, string Name)>(), new Dictionary<(string Module, string Name), Dictionary<string, Member>>(), new HashSet<(string Module, string Type, string Name)>(), new Dictionary<string, Dictionary<int, (Held Held, bool ReadsNull)>>(StringComparer.Ordinal));
                ReadProbe(file.GetText(cancellationToken), probe.Types, probe.Members, probe.TakesNull, probe.Arguments, cancellationToken);
                continue;
            }

            if (!IsTable(file.Path)) continue;
            var text = file.GetText(cancellationToken);
            if (text is null || text.Lines[0].ToString() != "format\t1") continue;
            read = true;
            var declarations = new List<(string Module, string Name, string Id)>();
            var members = new List<string[]>();
            var bases = new Dictionary<string, SortedDictionary<int, string>>(StringComparer.Ordinal);
            var signatures = new Dictionary<string, List<(string Id, string PromiseMode, bool ReadsNull, bool TakesUndefined)>>(StringComparer.Ordinal);
            var events = new Dictionary<string, List<(string Kind, string Value)>>(StringComparer.Ordinal);
            var results = new Dictionary<string, List<(string Kind, string Reference, string Text)>>(StringComparer.Ordinal);
            var returnTypes = new Dictionary<string, string>(StringComparer.Ordinal);
            var resultNulls = new Dictionary<string, bool>(StringComparer.Ordinal);
            var defaultNulls = new Dictionary<string, (string Module, string Location)>(StringComparer.Ordinal);
            var promised = new HashSet<string>(StringComparer.Ordinal);
            var holdings = new Dictionary<(string Owner, string Slot), Held>();
            var parameters = new Dictionary<string, List<(string Id, int Position, bool IsRest)>>(StringComparer.Ordinal);
            var parameterNulls = new HashSet<string>(StringComparer.Ordinal);
            var concealed = ImmutableHashSet.CreateBuilder<(string Type, string Name)>();
            foreach (var line in text.Lines)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var columns = line.ToString().Split('\t');
                switch (columns[0])
                {
                    case "type" when columns.Length == 6 && columns[4] is "class" or "interface" or "alias" or "function" or "enum":
                        var module = Unescape(columns[2]);
                        var name = Unescape(columns[3]);
                        types.TryGetValue((module, name), out var count);
                        types[(module, name)] = count + 1;
                        declarations.Add((module, name, Unescape(columns[1])));
                        break;
                    case "member" when columns.Length == 9 && columns[4] is "method" or "property" or "readonly" or "writeonly":
                        members.Add(columns);
                        break;
                    case "event" when columns.Length == 6 && columns[3] is "name" or "keys":
                        var eventMember = Unescape(columns[1]);
                        if (!events.TryGetValue(eventMember, out var selectors)) events[eventMember] = selectors = [];
                        selectors.Add((columns[3], Unescape(columns[4])));
                        break;
                    case "base" when columns.Length == 4 && int.TryParse(columns[2], NumberStyles.None, CultureInfo.InvariantCulture, out var ordinal):
                        var owner = Unescape(columns[1]);
                        if (!bases.TryGetValue(owner, out var parents)) bases[owner] = parents = new SortedDictionary<int, string>();
                        parents[ordinal] = Unescape(columns[3]);
                        break;
                    case "signature" when columns.Length == 8 && columns[2] == "member" && columns[5] is "none" or "promise" or "mixed":
                        var id = Unescape(columns[3]);
                        if (!signatures.TryGetValue(id, out var overloads)) signatures[id] = overloads = [];
                        overloads.Add((Unescape(columns[1]), columns[5], columns[6] == "true", columns[7] == "true"));
                        break;
                    case "return-type" when columns.Length == 3:
                        returnTypes[Unescape(columns[1])] = Unescape(columns[2]);
                        break;
                    case "holds" when columns.Length == 9 && (columns[2], columns[4]) is ("member", "read" or "write") or ("parameter", "value"):
                        var slot = (Unescape(columns[3]), columns[4]);
                        var part = Held.FromContract(columns[6], Unescape(columns[7]), Unescape(columns[8]));
                        holdings[slot] = holdings.TryGetValue(slot, out var before) ? before.With(part) : part;
                        if (columns[2] == "parameter" && (columns[6] is "null" or "undefined" || part.Kinds.HasFlag(Kinds.Any))) parameterNulls.Add(slot.Item1);
                        break;
                    case "parameter" when columns.Length == 6 && int.TryParse(columns[3], NumberStyles.None, CultureInfo.InvariantCulture, out var position):
                        var owning = Unescape(columns[2]);
                        if (!parameters.TryGetValue(owning, out var positions)) parameters[owning] = positions = [];
                        positions.Add((Unescape(columns[1]), position, columns[5] == "true"));
                        break;
                    case "concealed" when columns.Length == 4:
                        concealed.Add((Unescape(columns[2]), Unescape(columns[3])));
                        break;
                    case "holds" when columns.Length == 9 && columns[2] == "signature" && columns[4] == "returns":
                        var signature = Unescape(columns[3]);
                        if (!results.TryGetValue(signature, out var returned)) results[signature] = returned = [];
                        returned.Add((columns[6], Unescape(columns[7]), Unescape(columns[8])));
                        resultNulls.TryGetValue(signature, out var takesNull);
                        resultNulls[signature] = takesNull || columns[6] == "null" || columns[6] == "other" && columns[8] is "any" or "unknown";
                        break;
                    case "holds-promise" when columns.Length == 2:
                        promised.Add(Unescape(columns[1]));
                        break;
                    case "default-null" when columns.Length == 7 && columns[5] == "true":
                        defaultNulls[Unescape(columns[1])] = (Unescape(columns[2]), Unescape(columns[3]) + ":" + columns[4]);
                        break;
                }
            }

            var publicMembers = ImmutableDictionary.CreateBuilder<(string Type, string Name), Member>();
            foreach (var member in members)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var id = Unescape(member[1]);
                signatures.TryGetValue(id, out var overloads);
                var hasSignatures = overloads is { Count: > 0 };
                var returnsPromise = overloads?.Any(signature => signature.PromiseMode is "promise" or "mixed") == true;
                var resultReadsNull = overloads?.Any(signature => signature.ReadsNull) == true;
                bool? callbackTakesNull = !hasSignatures ? null
                    : overloads!.Any(signature => signature.PromiseMode == "promise" || resultNulls.TryGetValue(signature.Id, out var takesNull) && !takesNull) ? false
                    : overloads.All(signature => signature.PromiseMode == "none" && resultNulls.ContainsKey(signature.Id)) ? true : null;
                var returnsNonFunction = overloads?.Any(signature => results.TryGetValue(signature.Id, out var held) && held.Any(value => value.Kind is not ("function" or "null" or "undefined"))) == true;
                string? eventAnswer = null;
                foreach (var signature in overloads ?? [])
                {
                    if (signature.TakesUndefined && signature.PromiseMode != "promise" || !returnTypes.TryGetValue(signature.Id, out var answer)) continue;
                    eventAnswer = answer;
                    break;
                }

                events.TryGetValue(id, out var memberEvents);
                var documentedNull = defaultNulls.TryGetValue(id, out var tag) ? tag : ((string Module, string Location)?)null;
                Held? returns = null;
                var signed = ImmutableArray.CreateBuilder<ImmutableArray<Parameter>>();
                foreach (var signature in overloads ?? [])
                {
                    if (results.TryGetValue(signature.Id, out var values))
                    {
                        foreach (var value in values)
                        {
                            var part = Held.FromContract(value.Kind, value.Reference, value.Text);
                            returns = returns?.With(part) ?? part;
                        }
                    }

                    parameters.TryGetValue(signature.Id, out var listed);
                    signed.Add((listed ?? []).Select(parameter => new Parameter(parameter.Position, parameter.IsRest, holdings.TryGetValue((parameter.Id, "value"), out var value) ? value : new Held(Kinds.Any, Kinds.None), parameterNulls.Contains(parameter.Id))).ToImmutableArray());
                }

                publicMembers[(Unescape(member[2]), Unescape(member[3]))] = new Member(member[4], member[8] == "true", hasSignatures, returnsPromise,
                    member[5] == "true", member[6] == "true", member[7] == "true", resultReadsNull, callbackTakesNull, documentedNull, memberEvents?.ToImmutableArray() ?? [], returnsNonFunction, eventAnswer, promised.Contains(id))
                    .Holding(holdings.TryGetValue((id, "read"), out var readHeld) ? readHeld : null, holdings.TryGetValue((id, "write"), out var writeHeld) ? writeHeld : null, returns, signed.ToImmutable());
            }

            var table = new Table(publicMembers.ToImmutable(), bases.ToImmutableDictionary(pair => pair.Key, pair => pair.Value.Values.ToImmutableArray()), concealed.ToImmutable());
            foreach (var declaration in declarations) roots[(declaration.Module, declaration.Name)] = (table, declaration.Id);
        }

        if (!read) return null;
        return new VendorContract(types.ToImmutable(), roots.ToImmutable(), probes.ToImmutableDictionary(pair => pair.Key, pair => new Probe(pair.Value.Types.ToImmutableHashSet(), pair.Value.Members.ToImmutableDictionary(owner => owner.Key, owner => owner.Value.ToImmutableDictionary(StringComparer.Ordinal)), pair.Value.TakesNull.ToImmutableHashSet(), pair.Value.Arguments.ToImmutableDictionary(named => named.Key, named => (IReadOnlyDictionary<int, (Held Held, bool ReadsNull)>)named.Value, StringComparer.Ordinal)), StringComparer.Ordinal));
    }

    private static void ReadProbe(SourceText? text, HashSet<(string Module, string Name)> types, Dictionary<(string Module, string Name), Dictionary<string, Member>> members, HashSet<(string Module, string Type, string Name)> takesNull, Dictionary<string, Dictionary<int, (Held Held, bool ReadsNull)>> arguments, CancellationToken cancellationToken)
    {
        if (text is null || text.Lines.Count == 0 || !text.Lines[0].ToString().StartsWith("probe\t1\t", StringComparison.Ordinal)) return;
        foreach (var line in text.Lines)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var columns = line.ToString().Split('\t');
            switch (columns[0])
            {
                case "type" when columns.Length >= 3:
                    types.Add((Unescape(columns[1]), Unescape(columns[2])));
                    break;
                case "takes-null" when columns.Length >= 4:
                    takesNull.Add((Unescape(columns[1]), Unescape(columns[2]), Unescape(columns[3])));
                    break;
                case "member" when columns.Length >= 8 && columns[4] is "property" or "readonly" or "method":
                    var owner = (Unescape(columns[1]), Unescape(columns[2]));
                    if (!members.TryGetValue(owner, out var named)) members[owner] = named = new Dictionary<string, Member>(StringComparer.Ordinal);
                    var readsNull = columns[6] == "true";
                    var seen = new Member(columns[4], columns[7] == "true", false, false, columns[5] == "true", readsNull, readsNull, false, null, null, [], false, null, false);
                    named[Unescape(columns[3])] = columns.Length >= 9 ? seen.Seeing(Held.FromProbe(Unescape(columns[8]))) : seen;
                    break;
                case "argument" when columns.Length >= 5 && int.TryParse(columns[2], NumberStyles.None, CultureInfo.InvariantCulture, out var position):
                    var name = Unescape(columns[1]);
                    if (!arguments.TryGetValue(name, out var positions)) arguments[name] = positions = new Dictionary<int, (Held Held, bool ReadsNull)>();
                    var argument = Held.FromProbe(Unescape(columns[3]));
                    var nullable = columns[4] == "true";
                    positions[position] = positions.TryGetValue(position, out var before) ? (before.Held.With(argument), before.ReadsNull || nullable) : (argument, nullable);
                    break;
            }
        }
    }

    private sealed class Probe(ImmutableHashSet<(string Module, string Name)> types, ImmutableDictionary<(string Module, string Name), ImmutableDictionary<string, Member>> members, ImmutableHashSet<(string Module, string Type, string Name)> takesNull, ImmutableDictionary<string, IReadOnlyDictionary<int, (Held Held, bool ReadsNull)>> arguments)
    {
        internal ImmutableDictionary<string, IReadOnlyDictionary<int, (Held Held, bool ReadsNull)>> Arguments { get; } = arguments;

        internal ImmutableHashSet<(string Module, string Name)> Types { get; } = types;

        internal ImmutableDictionary<(string Module, string Name), ImmutableDictionary<string, Member>> Members { get; } = members;

        internal ImmutableHashSet<(string Module, string Type, string Name)> TakesNull { get; } = takesNull;
    }

    private static string Unescape(string text)
    {
        if (text.IndexOf('\\') < 0) return text;
        var result = new StringBuilder(text.Length);
        for (var at = 0; at < text.Length; at++)
        {
            var character = text[at];
            if (character == '\\' && at + 1 < text.Length)
            {
                character = text[++at] switch
                {
                    't' => '\t',
                    'r' => '\r',
                    'n' => '\n',
                    var escaped => escaped,
                };
            }

            result.Append(character);
        }

        return result.ToString();
    }
}
