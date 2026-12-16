using System;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.PathsAndWire;
using Alis.Reactive.Schema;
using Alis.Reactive.TypeKnowledge;

namespace Alis.Reactive.ValuesAndSources;

internal sealed class HeldForm
{
    private readonly AppJson _json;
    private readonly JsonSerializerOptions _baseOptions;
    private static readonly Func<Expression, Expression[]> KeyedAlone = operand => [operand];

    private readonly bool _fromApp;
    private readonly Func<Expression, Expression[]> _keyArguments;
    private readonly string? _read;

    private HeldForm(AppJson json, CultureInfo rendersUnder, JsonSerializerOptions baseOptions, bool fromApp, OwnWriting? own, string? readTheAppsConverterWrites,
        Func<Expression, Expression[]> keyArguments, string? read)
    {
        _json = json;
        _baseOptions = baseOptions;
        _fromApp = fromApp;
        _keyArguments = keyArguments;
        _read = read;
        RendersUnder = rendersUnder;
        Own = own;
        ReadTheAppsConverterWrites = readTheAppsConverterWrites;
    }

    internal CultureInfo RendersUnder { get; }

    internal OwnWriting? Own { get; }

    internal string? ReadTheAppsConverterWrites { get; }

    internal HeldForm Computed => Live(_json, RendersUnder);

    internal HeldForm Base => Own is null ? this : new(_json, RendersUnder, _baseOptions, _fromApp, null, null, KeyedAlone, null);

    internal string BaseFormName => _fromApp ? "the app's options" : "JavaScript's value";

    internal Operator KeyOfADateTime => _fromApp ? Operator.WallKey : Operator.DateKey;

    internal bool IsTheAppsOwn => _fromApp && Own is null;

    internal JsonSerializerOptions DataOptions => Own is { } own ? own.Member.OwnForm() : _baseOptions;

    internal bool HoldsAListItsConverterWrites
        => Own is { Member: { HasItsOwnConverter: true } member } && member.Contract.Kind is JsonTypeInfoKind.Enumerable or JsonTypeInfoKind.Dictionary;

    internal static HeldForm Live(AppJson json, CultureInfo rendersUnder) => new(json, rendersUnder, json.LiveForm, false, own: null, null, KeyedAlone, null);

    internal static HeldForm PageText(AppJson json, CultureInfo rendersUnder, Expression read, Expression keyed, LitExpression start)
        => new(json, rendersUnder, json.LiveForm, false, own: null, null, operand => ReferenceEquals(operand, read) ? [keyed, start] : [operand], null);

    internal static HeldForm Named(AppJson json, CultureInfo rendersUnder) => new(json, rendersUnder, json.NameForm, false, own: null, null, KeyedAlone, null);

    internal static HeldForm App(AppJson json, CultureInfo rendersUnder) => new(json, rendersUnder, json.App, true, null, null, KeyedAlone, null);

    internal HeldForm Carrying(Func<JsonSerializerOptions, JsonSerializerOptions> carried) => new(_json, RendersUnder, carried(_baseOptions), _fromApp, Own, ReadTheAppsConverterWrites, _keyArguments, _read);

    internal HeldForm WrittenBy(WrittenMember member, string read) => new(_json, RendersUnder, _baseOptions, _fromApp, new OwnWriting(member, read, BaseFormName), null, KeyedAlone, read);

    internal HeldForm ReadAs(string read, Type type) => WritesByAConverterOfTheApps(type)
        ? new(_json, RendersUnder, _baseOptions, _fromApp, Own, read, KeyedAlone, read)
        : new(_json, RendersUnder, _baseOptions, _fromApp, Own, ReadTheAppsConverterWrites, _keyArguments, read);

    internal Expression[] KeyArguments(Expression operand) => _keyArguments(operand);

    internal bool WritesByAConverterOfTheApps(Type type)
    {
        var scalar = Nullable.GetUnderlyingType(type) ?? type;
        return IsTheAppsOwn && WritesAsAScalar(scalar) &&
            !ReferenceEquals(DataOptions.GetTypeInfo(scalar).Converter, PlanJson.Options.GetTypeInfo(scalar).Converter);
    }

    internal OwnWriting? WritesOtherwiseThan(HeldForm other)
    {
        var alike = Own is { } own ? other.Own is { } others && own.Member.WritesAlike(others.Member) : other.Own is null;
        return alike ? null : Own ?? other.Own;
    }

    internal bool MeetsInTheLiveForm(HeldForm partner) => Own is null && partner.Own is null && _fromApp != partner._fromApp;

    internal LitExpression Beside<TValue>(TValue value)
    {
        var written = Own is { } own ? own.Member.Written(value, typeof(TValue)) : JsonSerializer.SerializeToElement(value, DataOptions);
        Literals.RefuseBesideASource(written, DataOptions.GetTypeInfo(typeof(TValue)));
        return new(written);
    }

    internal Expression AsItHolds<TValue>(TValue value)
    {
        var written = Beside(value);
        var holdsTheLiveForm = !_fromApp && Own is null;
        return holdsTheLiveForm && LiveShapes.Converts(DataOptions.GetTypeInfo(typeof(TValue)), out var shape) ? new AsExpression(written, shape) : written;
    }

    internal LitExpression Beside(object? value, Type type)
    {
        var declared = DataOptions.GetTypeInfo(type);
        var written = Own is { } own ? own.Member.Written(value, type) : JsonSerializer.SerializeToElement(value, declared);
        Literals.RefuseBesideASource(written, declared);
        return new(written);
    }

    internal Expression IntoLive<TValue>(Expression held) => IntoLive<TValue>(held, HeldIntoLive.TakenByALiveObject);

    internal Expression IntoLive<TValue>(Expression held, WrittenOtherwise refusal) => IntoLive(typeof(TValue), held, refusal);

    internal Expression IntoLive(Type type, Expression held, WrittenOtherwise refusal) => MappedIntoLive(type, held, new HeldIntoLive(_json, _read, refusal));

    internal Expression NumbersAndDatesIntoLive<TValue>(Expression held) => MappedIntoLive(typeof(TValue), held, null);

    internal bool WritesItsNumberAsText(Type type) => ComparedTypes.IsNumber(type) && LiveShapes.Converts(DataOptions.GetTypeInfo(type), out _);

    internal Expression AsItsNumber(Type type, Expression held)
        => ComparedTypes.IsNumber(type) && LiveShapes.Converts(DataOptions.GetTypeInfo(type), out var shape) ? new AsExpression(held, shape) : held;

    private Expression MappedIntoLive(Type type, Expression held, HeldIntoLive? into)
    {
        if (Own is not { } own)
            return _fromApp && LiveShapes.Converts(DataOptions.GetTypeInfo(type), into, out var appShape) ? new AsExpression(held, appShape) : held;
        if (own.Member.HasItsOwnConverter)
            throw new InvalidOperationException($"A live object takes '{own.Read}' as JavaScript holds its type, and its own JSON converter writes it otherwise; pass the value from the server.");
        return LiveShapes.Converts(own.Member.OwnForm().GetTypeInfo(type), out var shape) ? new AsExpression(held, shape) : held;
    }

    internal void RefuseAComputation()
    {
        if (Own is not { } own) return;
        throw new InvalidOperationException($"'{own.Read}' is written by {own.Cause}, unlike {BaseFormName}, so the browser does not hold the value .NET computes with; take it whole in a Select, or compute on the server.");
    }

    internal bool WritesOwnScalar(Type type)
    {
        var scalar = Nullable.GetUnderlyingType(type) ?? type;
        return Own is not null || (_fromApp && (DataOptions.Converters.Any(converter => converter.CanConvert(type)) ||
            !ReferenceEquals(DataOptions.GetTypeInfo(scalar).Converter, PlanJson.Options.GetTypeInfo(scalar).Converter)));
    }

    internal bool WritesAsAScalar<TValue>() => WritesAsAScalar(typeof(TValue));

    internal bool WritesAsAScalar(Type type) => DataOptions.GetTypeInfo(type).Kind == JsonTypeInfoKind.None;

    internal sealed record OwnWriting(WrittenMember Member, string Read, string BaseFormName)
    {
        internal string Cause => Member.WhatWritesItsOwnForm;
    }
}
