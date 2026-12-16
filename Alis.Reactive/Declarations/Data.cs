using System;
using System.Linq.Expressions;
using System.Text.Json;
using Alis.Reactive.Execution;
using Alis.Reactive.Schema;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Declarations;

/// <summary>
/// Plain data a handler receives, such as the payload of an app event: a source of the whole value whose members
/// are read with <c>Read</c>.
/// </summary>
/// <remarks>
/// A member the data lacks reads the value the app's JSON gives it in a new object of its class, and data that
/// holds nothing reads nothing. A member of a server-pushed message reads as the app's JSON wrote it, as a response
/// body's member does, and is converted where a comparison, a choice or a live object takes it. In other data, a
/// number, a boolean, an enum written as its number and a date read as their type, whether the data holds them as
/// JSON writes them or as text. The payload of an app event, handed on whole, holds each such member but a date as its
/// type too, so a payload markup raised sends what Dispatch of it sends.
/// </remarks>
/// <typeparam name="T">The class of the data, as the app's JSON writes it.</typeparam>
public sealed class Data<T> : TypedSource<T>
{
    private readonly BlockWriter _writer;
    private readonly Schema.Expression _received;

    internal Data(BlockWriter writer)
        : this(writer, HeldForm.Live(writer.Content.Json, writer.Content.RendersUnder))
    {
        if (PayloadShapes.Whole(writer.Content.Json.LiveForm.GetTypeInfo(typeof(T))) is { } whole) Expression = new AsExpression(_received, new NullableShape(whole));
    }

    internal Data(BlockWriter writer, HeldForm form)
    {
        _writer = writer;
        _received = new Received(writer).Target;
        Expression = _received;
        Form = form;
    }

    internal override Schema.Expression Expression { get; }

    internal override HeldForm Form { get; }

    /// <summary>Reads a member of the data, as <c>x =&gt; x.Pager.Number</c>.</summary>
    /// <typeparam name="TResult">The type of the member.</typeparam>
    /// <param name="path">The member, as a member path.</param>
    /// <returns>A source of the member's value.</returns>
    public TypedSource<TResult> Read<TResult>(Expression<Func<T, TResult>> path)
    {
        if (Form.IsTheAppsOwn) return DataReads.Past<TResult>(_received, Form, path, Form.DataOptions);
        var live = _writer.Content.Json.LiveForm;
        var read = DataReads.Past<TResult>(_received, Form, path, live);
        var writtenByItsOwnConverter = read.Form.Own is { Member.HasItsOwnConverter: true };
        if (writtenByItsOwnConverter) return read;
        var member = live.GetTypeInfo(typeof(TResult));
        var shape = PayloadShapes.ReadAs(member) ?? PayloadShapes.WrittenAsANumber(JsonSerializer.SerializeToElement(default(TResult), member), member);
        return shape is null ? read : new Computed<TResult>(new AsExpression(read.Expression, shape), Form);
    }
}
