using System;
using System.Linq.Expressions;
using System.Text.Json;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.RenderingAndDelivery;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.Vendors;
using static Alis.Reactive.NativeWebComponents.Components.TextMarkup;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>A single-selection control whose options are strings.</summary>
public sealed partial class NativeWebSelect : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
    /// <summary>Gets the selected key.</summary>
    public Property<string?> Value => Property<string?>();
    /// <summary>Gets the control's disabled state.</summary>
    public Property<bool> Disabled => Property<bool>();
    /// <summary>Gets the available string options.</summary>
    public Property<string[]> Items => Property<string[]>();
    /// <summary>Fires when the selection changes.</summary>
    public Event<NativeWebChange<string?>> ValueChange => Event<NativeWebChange<string?>>("valuechange");
}

/// <summary>A model-bound selection backed by remote pages of keys and labels.</summary>
public sealed class NativeWebRemoteSelect : Component, IInputComponent
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
    /// <summary>Gets the selected key, including a saved key outside the loaded options.</summary>
    public Property<string?> Value => Property<string?>();
    /// <summary>Fires when the selection changes.</summary>
    public Event<NativeWebChange<string?>> ValueChange => Event<NativeWebChange<string?>>("valuechange");
    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: ValueChange);
}

/// <summary>Configures the visible rows of a virtualized select.</summary>
public sealed class NativeWebSelectWindowBuilder
{
    internal NativeWebSelectWindowBuilder() { }
    internal int RowPixels { get; private set; } = 32;
    internal int VisibleRows { get; private set; } = 6;
    internal int ExtraRows { get; private set; } = 2;

    /// <summary>Sets the fixed height of each option in CSS pixels.</summary>
    public NativeWebSelectWindowBuilder RowHeight(int pixels)
    {
        RowPixels = pixels > 0 ? pixels : throw new ArgumentOutOfRangeException(nameof(pixels));
        return this;
    }

    /// <summary>Sets the number of rows visible in the popup.</summary>
    public NativeWebSelectWindowBuilder ViewportRows(int rows)
    {
        VisibleRows = rows > 0 ? rows : throw new ArgumentOutOfRangeException(nameof(rows));
        return this;
    }

    /// <summary>Sets how many extra rows are mounted above and below the viewport.</summary>
    public NativeWebSelectWindowBuilder Overscan(int rows)
    {
        ExtraRows = rows >= 0 ? rows : throw new ArgumentOutOfRangeException(nameof(rows));
        return this;
    }
}

/// <summary>Configures a model-bound select served by an MVC endpoint.</summary>
public sealed class NativeWebSelectBuilder<TModel>
{
    private readonly ReactivePlan<TModel> _plan;
    private readonly InputField<TModel, string?> _field;
    private readonly string _label;
    private readonly NativeWebSelectWindowBuilder _window = new();

    internal NativeWebSelectBuilder(ReactivePlan<TModel> plan, InputField<TModel, string?> field, string label)
        => (_plan, _field, _label) = (plan, field, label ?? throw new ArgumentNullException(nameof(label)));

    /// <summary>Configures the select's option viewport.</summary>
    public NativeWebSelectBuilder<TModel> Virtualize(Action<NativeWebSelectWindowBuilder> configure)
    {
        (configure ?? throw new ArgumentNullException(nameof(configure)))(_window);
        return this;
    }

    /// <summary>Loads options using the endpoint's search text and starting offset. Renders the saved label immediately.</summary>
    public Rendered<NativeWebRemoteSelect, TModel> Pages<TQuery>(string url, Expression<Func<TQuery, string>> query,
        Expression<Func<TQuery, int>> offset, string searchLabel, string placeholder, string? selectedLabel = null)
    {
        var windowId = _field.Id + "-window";
        var key = FieldMarkup.Initial(_field);
        var modelKey = JsonSerializer.Deserialize<string>(_field.ValueJson);
        var display = key is null ? placeholder : key == modelKey ? selectedLabel ?? key : key;
        var initial = key is null ? "" : $" default-value=\"{Encode(key)}\"";
        var markup = FormattableString.Invariant($"""
            <alis-native-web-select-window id="{Encode(windowId)}" data-row-height="{_window.RowPixels}" data-viewport-rows="{_window.VisibleRows}" data-overscan="{_window.ExtraRows}">
            <ui-select id="{Encode(_field.Id)}" name="{Encode(_field.Name)}" placeholder="{Encode(placeholder)}" filter="false"{initial}>
            <ui-select-label>{Encode(_label)}</ui-select-label>
            <ui-select-trigger><button type="button"><ui-select-value>{Encode(display)}</ui-select-value></button></ui-select-trigger>
            <ui-select-content><ui-select-input><input aria-label="{Encode(searchLabel)}" /></ui-select-input>
            <div class="nw-scroll"><ui-select-list><div class="nw-rows"></div></ui-select-list></div>
            <button type="button" data-retry hidden>Retry loading options</button></ui-select-content></ui-select>
            <span role="status"></span></alis-native-web-select-window>
            """);
        var window = _plan.Render<NativeWebOptionWindow>(windowId, FieldMarkup.Html(markup))
            .Reactive(w => w.PageDemand, HandlerPolicy.Replace, (demand, p) =>
                p.Get<TQuery>(url, request => request.Query(query, demand.Detail.Query).Query(offset, demand.Detail.Offset))
                    .OnSuccess(Content.Json<NativeWebSelectPage>(), (reply, p) => p.Component<NativeWebOptionWindow>(windowId).Accept(reply.Body))
                    .OnError((_, p) => p.Component<NativeWebOptionWindow>(windowId).Failed()));
        return _field.Render<NativeWebRemoteSelect>(window);
    }
}
