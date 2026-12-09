using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.Declarations;

namespace Alis.Reactive.PlanContractGenerator;

public sealed class PlanContract
{
    private const string VersionMember = "version";
    private const string JsonValueName = "JsonValue";
    private const string JsonValueDeclaration =
        "export type JsonValue = string | number | boolean | null | readonly JsonValue[] | { readonly [key: string]: JsonValue };";

    private static readonly JsonSerializerOptions SchemaText = new()
    {
        WriteIndented = true,
        IndentSize = 2,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly JsonSerializerOptions _options;
    private readonly Type _root;
    private readonly Dictionary<Type, WrittenType> _written;
    private readonly List<string> _order = [];
    private readonly Dictionary<string, Declaration> _declarations = new(StringComparer.Ordinal);
    private readonly Dictionary<Type, string> _named = [];
    private readonly Dictionary<(Type? Union, string Text), string> _kinds = [];
    private readonly IReadOnlyDictionary<Type, IReadOnlyList<Type>> _contractUses;
    private readonly Queue<Type> _pendingContracts = [];
    private bool _isContract;
    private readonly NullabilityInfoContext _nullability = new();
    private bool _holdsJson;

    private PlanContract(JsonSerializerOptions options, Type root, IReadOnlyList<WrittenType> written, IReadOnlyDictionary<Type, IReadOnlyList<Type>> contractUses)
    {
        _options = options;
        _root = root;
        _written = written.ToDictionary(row => row.Type);
        _contractUses = contractUses;
    }

    public static PlanContract ReadCore()
    {
        var core = typeof(TypedDslExemptionAttribute).Assembly;
        var options = (JsonSerializerOptions)core.GetType("Alis.Reactive.Schema.PlanJson", throwOnError: true)!
            .GetField("Options", BindingFlags.Static | BindingFlags.NonPublic)!
            .GetValue(null)!;
        return Read(options, core.GetType("Alis.Reactive.Schema.PlanDocument", throwOnError: true)!,
            [.. PathSteps.Rows(core, options), .. ContractUses.Leaves(core)], ContractUses.Edges(core));
    }

    public static PlanContract Read(JsonSerializerOptions options, Type root, IReadOnlyList<WrittenType> written)
        => Read(options, root, written, new Dictionary<Type, IReadOnlyList<Type>>());

    public static PlanContract Read(JsonSerializerOptions options, Type root, IReadOnlyList<WrittenType> written, IReadOnlyDictionary<Type, IReadOnlyList<Type>> contractUses)
    {
        var contract = new PlanContract(options, root, written, contractUses);
        contract.Visit(root, root.Name);
        contract._isContract = true;
        while (contract._pendingContracts.TryDequeue(out var used)) contract.Visit(used, used.Name);
        return contract;
    }

    public string TypeScript()
    {
        var declarations = _order.Select(name => _declarations[name].TypeScript);
        var all = _holdsJson ? declarations.Prepend(JsonValueDeclaration) : declarations;
        return string.Join("\n\n", all) + "\n";
    }

    public string Schema()
    {
        var definitions = new JsonObject();
        foreach (var name in _order) definitions[name] = _declarations[name].Schema.DeepClone();
        var schema = new JsonObject
        {
            ["$schema"] = "https://json-schema.org/draft/2020-12/schema",
            ["$ref"] = "#/$defs/" + _root.Name,
            ["$defs"] = definitions,
        };
        return schema.ToJsonString(SchemaText) + "\n";
    }

    private Reference Visit(Type type, string holder)
    {
        if (type == typeof(string)) return new Reference("string", Typed("string"));
        if (type == typeof(int) || type == typeof(long)) return new Reference("number", Typed("integer"));
        if (type == typeof(bool)) return new Reference("boolean", Typed("boolean"));
        if (type == typeof(JsonElement)) return AnyJson();
        if (_written.TryGetValue(type, out var row)) return Named(Written(row));

        var info = _options.GetTypeInfo(type);
        return info.Kind switch
        {
            JsonTypeInfoKind.Enumerable => ListOf(Visit(info.ElementType!, holder)),
            JsonTypeInfoKind.Dictionary => MapOf(Visit(info.ElementType!, holder)),
            JsonTypeInfoKind.Object when info.PolymorphismOptions is { } polymorphism => Named(Union(type, polymorphism)),
            JsonTypeInfoKind.Object => Named(WrittenByItsClass(type, holder) ?? Node(type, info, kind: null)),
            _ => Named(Choice(type, holder)),
        };
    }

    private Reference AnyJson()
    {
        _holdsJson = true;
        return new Reference(JsonValueName, new JsonObject());
    }

    private static Reference ListOf(Reference item)
    {
        var element = item.TypeScript.Contains(' ') ? "(" + item.TypeScript + ")" : item.TypeScript;
        return new Reference("readonly " + element + "[]", new JsonObject { ["type"] = "array", ["items"] = item.Schema });
    }

    private static Reference MapOf(Reference value)
        => new("Readonly<Record<string, " + value.TypeScript + ">>", new JsonObject { ["type"] = "object", ["additionalProperties"] = value.Schema });

    private static Reference Named(string name) => new(name, new JsonObject { ["$ref"] = "#/$defs/" + name });

    private static JsonObject Typed(string type) => new() { ["type"] = type };

    private string Written(WrittenType row)
    {
        if (_named.TryGetValue(row.Type, out var known)) return known;
        var name = Reserve(row.Type);
        foreach (var kind in row.Kinds) Claim(kind, name);
        foreach (var used in row.Uses) Visit(used, name);
        _declarations[name] = new Declaration(row.TypeScript, row.Schema);
        return name;
    }

    private string Union(Type type, JsonPolymorphismOptions polymorphism)
    {
        if (_named.TryGetValue(type, out var known)) return known;
        var name = Reserve(type);
        var kinds = new List<string>();
        foreach (var derived in polymorphism.DerivedTypes)
        {
            var info = _options.GetTypeInfo(derived.DerivedType);
            var isProperty = derived.TypeDiscriminator == null;
            var property = isProperty
                ? info.Properties.SingleOrDefault(candidate => candidate.Name == polymorphism.TypeDiscriminatorPropertyName || (candidate.AttributeProvider is MemberInfo member && member.Name == polymorphism.TypeDiscriminatorPropertyName))
                : null;
            var kind = isProperty
                ? property?.PropertyType == typeof(string) ? property.Get?.Invoke(RuntimeHelpers.GetUninitializedObject(derived.DerivedType)) as string : null
                : derived.TypeDiscriminator as string;
            if (string.IsNullOrEmpty(kind))
                throw new GrammarRefusedException($"{derived.DerivedType.Name} is a kind of {name} with no text for its kind.");
            var owner = _isContract ? DeclaringUnion(derived.DerivedType, type) : type;
            var expected = char.ToUpperInvariant(kind[0]) + kind.Substring(1) + owner.Name;
            if (derived.DerivedType.Name != expected)
                throw new GrammarRefusedException($"{derived.DerivedType.Name} writes the kind '{kind}' of {name}; the class of that kind is named {expected}.");
            Claim(kind, derived.DerivedType.Name, _isContract ? type : null);
            kinds.Add(Node(derived.DerivedType, info, new Kind(isProperty ? property!.Name : polymorphism.TypeDiscriminatorPropertyName, kind, isProperty)));
        }

        _declarations[name] = new Declaration(
            "export type " + name + " = " + string.Join(" | ", kinds) + ";",
            new JsonObject { ["oneOf"] = new JsonArray(kinds.Select(kind => (JsonNode)new JsonObject { ["$ref"] = "#/$defs/" + kind }).ToArray()) });
        return name;
    }

    private Type DeclaringUnion(Type type, Type visited)
    {
        for (var union = type.BaseType; union != null && union != visited; union = union.BaseType)
        {
            if (_options.GetTypeInfo(union).PolymorphismOptions?.DerivedTypes.Any(derived => derived.DerivedType == type) == true)
                return union;
        }

        return visited;
    }

    private string? WrittenByItsClass(Type type, string holder)
    {
        for (var union = type.BaseType; union != null && union != typeof(object); union = union.BaseType)
        {
            var registrations = _options.GetTypeInfo(union).PolymorphismOptions?.DerivedTypes.Where(derived => derived.DerivedType == type).ToList() ?? [];
            if (registrations.Count == 0) continue;
            if (registrations[0].TypeDiscriminator != null)
                throw new GrammarRefusedException($"{holder} is typed as {type.Name}, a kind of {union.Name}, so the plan would write it without its kind; type the member as {union.Name}, or have {type.Name} write its kind as its own property.");
            Visit(union, holder);
            return type.Name;
        }

        return null;
    }

    private string Node(Type type, JsonTypeInfo info, Kind? kind)
    {
        if (_named.TryGetValue(type, out var known)) return known;
        var name = Reserve(type);
        if (!type.IsSealed) throw new GrammarRefusedException($"{name} is a node of the plan and is not sealed.");

        var members = new List<(string Name, Reference Reference)>();
        var cases = new List<Case>();
        if (kind is { IsProperty: false }) members.Add((kind.Member, Constant(kind.Text)));

        foreach (var property in info.Properties)
        {
            var member = name + "." + property.Name;
            if (HoldsNull(NullabilityOf(property)))
                throw new GrammarRefusedException($"{member} is nullable; every field of a node is required and none holds null as a state.");
            var isThePlansVersion = type == _root && property.Name == VersionMember;
            var isTheContractsKind = kind is { IsProperty: true } && property.Name == kind.Member;
            members.Add((property.Name, isTheContractsKind ? Constant(kind!.Text)
                : isThePlansVersion ? Constant(property.Get!(RuntimeHelpers.GetUninitializedObject(type))!) : Limited(Visit(property.PropertyType, member), property, member)));
            cases.AddRange(CasesOf(property, info, member));
        }

        _declarations[name] = cases.Count == 0
            ? new Declaration("export interface " + name + " " + Body(members), ObjectSchema(members))
            : ByCase(name, members, cases);
        return name;
    }

    private IEnumerable<Case> CasesOf(JsonPropertyInfo property, JsonTypeInfo info, string member)
    {
        if (property.AttributeProvider is not MemberInfo declared) yield break;
        foreach (var limit in declared.GetCustomAttributes(inherit: false).Where(limit => limit.GetType().FullName == "Alis.Reactive.Schema.ArgumentsWhenAttribute"))
        {
            var on = (string)LimitOf(limit, "On");
            var chosen = info.Properties.SingleOrDefault(candidate => candidate.AttributeProvider is MemberInfo candidateMember && candidateMember.Name == on)
                ?? throw new GrammarRefusedException($"{member} takes its arguments by {on}, which its node does not hold.");
            var arguments = ((Type[])LimitOf(limit, "Arguments")).Select(argument => Visit(argument, member)).ToList();
            yield return new Case(chosen.Name, (string)LimitOf(limit, "Chosen"), property.Name, arguments);
        }
    }

    private Declaration ByCase(string name, IReadOnlyList<(string Name, Reference Reference)> members, IReadOnlyList<Case> cases)
    {
        var on = cases[0].On;
        var chosen = members.Single(member => member.Name == on).Reference;
        var texts = cases.Select(@case => @case.Chosen).ToList();
        if (_declarations.TryGetValue(chosen.TypeScript, out var choice) && choice.Schema["enum"] is JsonArray written)
        {
            var missing = texts.FirstOrDefault(text => !written.Any(case_ => case_?.GetValue<string>() == text));
            if (missing is not null) throw new GrammarRefusedException($"{name}.{on} has no case '{missing}' to take its arguments by.");
        }

        var variants = cases.Select(@case => (IReadOnlyList<(string Name, Reference Reference)>)members.Select(member =>
            member.Name == on ? (member.Name, Constant(@case.Chosen)) : member.Name == @case.Arguments ? (member.Name, Tuple(@case.Types)) : member).ToList()).ToList();
        var other = new Reference("Exclude<" + chosen.TypeScript + ", " + string.Join(" | ", texts.Select(text => JsonSerializer.Serialize(text))) + ">",
            new JsonObject { ["allOf"] = new JsonArray(chosen.Schema.DeepClone(), new JsonObject { ["not"] = new JsonObject { ["enum"] = new JsonArray(texts.Select(text => (JsonNode)text).ToArray()) } }) });
        variants.Add(members.Select(member => member.Name == on ? (member.Name, other) : member).ToList());
        return new Declaration(
            "export type " + name + " = " + string.Join(" | ", variants.Select(Body)) + ";",
            new JsonObject { ["oneOf"] = new JsonArray(variants.Select(variant => (JsonNode)ObjectSchema(variant)).ToArray()) });
    }

    private static Reference Tuple(IReadOnlyList<Reference> items)
        => new("readonly [" + string.Join(", ", items.Select(item => item.TypeScript)) + "]", new JsonObject
        {
            ["type"] = "array",
            ["prefixItems"] = new JsonArray(items.Select(item => item.Schema.DeepClone()).ToArray()),
            ["items"] = false,
            ["minItems"] = items.Count,
        });

    private static string Body(IReadOnlyList<(string Name, Reference Reference)> members)
    {
        var body = new StringBuilder("{\n");
        foreach (var (member, reference) in members) body.Append("  readonly ").Append(member).Append(": ").Append(reference.TypeScript).Append(";\n");
        return body.Append('}').ToString();
    }

    private static JsonObject ObjectSchema(IReadOnlyList<(string Name, Reference Reference)> members)
    {
        var properties = new JsonObject();
        var required = new JsonArray();
        foreach (var (member, reference) in members)
        {
            properties[member] = reference.Schema.DeepClone();
            required.Add(member);
        }

        return new JsonObject { ["type"] = "object", ["properties"] = properties, ["required"] = required, ["additionalProperties"] = false };
    }

    private Reference Limited(Reference reference, JsonPropertyInfo property, string member)
    {
        if (property.AttributeProvider is not MemberInfo declared) return reference;
        foreach (var limit in declared.GetCustomAttributes(inherit: false))
        {
            reference = limit.GetType().FullName switch
            {
                "Alis.Reactive.Schema.NotOfKindAttribute" => NotOfKind(reference, (Type)LimitOf(limit, "Kind"), member),
                "Alis.Reactive.Schema.WholeNumberFromAttribute" => new Reference(
                    string.Join(" | ", Enumerable.Range((int)LimitOf(limit, "Least"), (int)LimitOf(limit, "Most") - (int)LimitOf(limit, "Least") + 1)),
                    new JsonObject { ["type"] = "integer", ["minimum"] = (int)LimitOf(limit, "Least"), ["maximum"] = (int)LimitOf(limit, "Most") }),
                "Alis.Reactive.Schema.AtMostOneAttribute" => AtMostOne(Visit(_options.GetTypeInfo(property.PropertyType).ElementType
                    ?? throw new GrammarRefusedException($"{member} holds at most one item and is no list."), member)),
                "Alis.Reactive.Schema.ScalarJsonAttribute" => new Reference("string | number | boolean",
                    new JsonObject { ["type"] = new JsonArray("string", "number", "boolean") }),
                _ => reference,
            };
        }

        return reference;
    }

    private Reference NotOfKind(Reference reference, Type kind, string member)
    {
        if (!_named.TryGetValue(kind, out var name))
            throw new GrammarRefusedException($"{member} holds no kind {kind.Name} of {reference.TypeScript}.");
        return new Reference("Exclude<" + reference.TypeScript + ", " + name + ">",
            new JsonObject { ["allOf"] = new JsonArray(reference.Schema, new JsonObject { ["not"] = new JsonObject { ["$ref"] = "#/$defs/" + name } }) });
    }

    private static Reference AtMostOne(Reference item)
        => new("readonly [] | readonly [" + item.TypeScript + "]", new JsonObject { ["type"] = "array", ["items"] = item.Schema, ["maxItems"] = 1 });

    private static object LimitOf(object limit, string name)
        => limit.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(limit)!;

    private static Reference Constant(object value)
        => new(JsonSerializer.Serialize(value), new JsonObject { ["const"] = JsonSerializer.SerializeToNode(value) });

    private NullabilityInfo NullabilityOf(JsonPropertyInfo property)
        => property.AttributeProvider is FieldInfo field ? _nullability.Create(field) : _nullability.Create((PropertyInfo)property.AttributeProvider!);

    private static bool HoldsNull(NullabilityInfo member)
        => member.ReadState == NullabilityState.Nullable
           || (member.ElementType != null && HoldsNull(member.ElementType))
           || member.GenericTypeArguments.Any(HoldsNull);

    private string Choice(Type type, string holder)
    {
        if (_named.TryGetValue(type, out var known)) return known;
        var cases = type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(field => field.FieldType == type && field.IsInitOnly)
            .ToList();
        var isAChoice = type.IsClass && cases.Count > 0;
        if (!isAChoice) throw new GrammarRefusedException($"{holder} is a {type.FullName}; the plan's contract has no row for it.");

        var name = Reserve(type);
        var canBeMadeOutside = !type.IsSealed
            || type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Any(constructor => !constructor.IsPrivate);
        if (canBeMadeOutside)
            throw new GrammarRefusedException($"{name} is a closed choice and a case of it can be made outside it; seal it and make its constructor private.");

        var texts = new List<string>();
        foreach (var field in cases)
        {
            var written = JsonSerializer.SerializeToElement(field.GetValue(null), type, _options);
            if (written.ValueKind != JsonValueKind.String)
                throw new GrammarRefusedException($"{name}.{field.Name} is written as {written.GetRawText()}; a case of a closed choice is written as its text.");
            var text = written.GetString()!;
            if (texts.Contains(text))
                throw new GrammarRefusedException($"{name}.{field.Name} is written as \"{text}\", the text of another case of {name}.");
            texts.Add(text);
        }

        _declarations[name] = new Declaration(
            "export type " + name + " = " + string.Join(" | ", texts.Select(text => JsonSerializer.Serialize(text))) + ";",
            new JsonObject { ["enum"] = new JsonArray(texts.Select(text => (JsonNode)text).ToArray()) });
        return name;
    }

    private string Reserve(Type type)
    {
        var name = type.Name;
        if (_order.Contains(name))
            throw new GrammarRefusedException($"{type.FullName} is the second type of the plan named {name}; a name of the contract is one type.");
        _named[type] = name;
        _order.Add(name);
        if (_contractUses.TryGetValue(type, out var uses))
            foreach (var used in uses) _pendingContracts.Enqueue(used);
        return name;
    }

    private void Claim(string kind, string name, Type? union = null)
    {
        if (_kinds.TryGetValue((union, kind), out var first))
            throw new GrammarRefusedException($"{name} and {first} both write the kind '{kind}'; a kind is one name across {union?.Name ?? "the plan"}.");
        _kinds[(union, kind)] = name;
    }

    private sealed record Kind(string Member, string Text, bool IsProperty);

    private sealed record Case(string On, string Chosen, string Arguments, IReadOnlyList<Reference> Types);

    private sealed record Reference(string TypeScript, JsonNode Schema);

    private sealed record Declaration(string TypeScript, JsonNode Schema);
}
