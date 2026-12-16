using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A stepper: EJ2's Stepper, the steps of a process and which one a person is on.
/// </summary>
[Mirrors("@syncfusion/ej2-navigations", "Stepper")]
public sealed class FusionStepper : FusionComponent
{
    /// <summary>Defines the current step index of the Stepper.</summary>
    public Property<int> ActiveStep => Property<int>();

    /// <summary>Defines the step progress animation of the Stepper.</summary>
    public StepperAnimationSettingsModel Animation => LiveObject<StepperAnimationSettingsModel>();

    /// <summary>Event triggers before rendering each step.</summary>
    public Event<StepperRenderingEventArgs> BeforeStepRender => Event<StepperRenderingEventArgs>();

    /// <summary>Defines the CSS class to customize the Stepper appearance.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroy the stepper control.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Defines the label position in the Stepper.</summary>
    public Property<FusionStepperStepLabelPosition> LabelPosition => Property<FusionStepperStepLabelPosition>();

    /// <summary>Defines whether allows to complete one step in order to move to the next or not.</summary>
    public Property<bool> Linear => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Move to next step from current step in Stepper.</summary>
    public void NextStep() => Method();

    /// <summary>Defines the orientation type of the Stepper.</summary>
    public Property<FusionStepperStepperOrientation> Orientation => Property<FusionStepperStepperOrientation>();

    /// <summary>Move to previous step from current step in Stepper.</summary>
    public void PreviousStep() => Method();

    /// <summary>Defines whether the read-only mode is enabled for a Stepper control, which means that the user will not be able to interact with it.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Refreshes the position of the progress bar programmatically when the dimensions of the parent container are changed.</summary>
    public void RefreshProgressbar() => Method();

    /// <summary>Reset the state of the Stepper and move to the first step.</summary>
    public void Reset() => Method();

    /// <summary>Defines a value that defines whether to show tooltip or not on each step.</summary>
    public Property<bool> ShowTooltip => Property<bool>();

    /// <summary>Event triggers after active step changed.</summary>
    public Event<StepperChangedEventArgs> StepChanged => Event<StepperChangedEventArgs>();

    /// <summary>Event triggers before active step change.</summary>
    public Event<StepperChangingEventArgs> StepChanging => Event<StepperChangingEventArgs>();

    /// <summary>Event triggers when clicked on step.</summary>
    public Event<StepperClickEventArgs> StepClick => Event<StepperClickEventArgs>();

    /// <summary>Defines whether steps are display with only indicator, only labels or combination of both.</summary>
    public Property<FusionStepperStepType> StepType => Property<FusionStepperStepType>();

    /// <summary>Defines the list of steps.</summary>
    public LiveObjects<StepModel> Steps => LiveObjects<StepModel>();

    /// <summary>Defines the template content for each step.</summary>
    public WriteOnly<string> Template => WriteOnly<string>();

    /// <summary>Defines the template content for each step. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template");

    /// <summary>Defines the template content for the tooltip.</summary>
    public WriteOnly<string> TooltipTemplate => WriteOnly<string>();

    /// <summary>Defines the template content for the tooltip. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TooltipTemplateArgs, string> TooltipTemplateCallback => Callback<TooltipTemplateArgs, string>(name: "tooltipTemplate");

    /// <summary>Interface for a class StepperAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "StepperAnimationSettingsModel")]
    public sealed class StepperAnimationSettingsModel : JsObject
    {
        /// <summary>delay in milliseconds.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>duration in milliseconds.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Defines whether a animation is enabled or disabled.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);
    }

    /// <summary>Provides information about beforeStepRender event callback.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "StepperRenderingEventArgs")]
    public sealed class StepperRenderingEventArgs : JsObject
    {
        /// <summary>Provides the stepper element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the index of the current step.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>The HTMLElement interface represents any HTML element.</summary>
    [Mirrors("lib.dom", "HTMLElement")]
    public sealed class HTMLElement : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/blur).</summary>
        public void Blur() => Method();

        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The HTMLElement.click() method simulates a mouse click on an element.</summary>
        public void Click() => Method();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus).</summary>
        public void Focus() => Method();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The innerText property of the HTMLElement interface represents the rendered text content of a node and its descendants.</summary>
        public Property<string> InnerText => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The offsetHeight read-only property of the HTMLElement interface returns the height of an element, including vertical padding and borders, as an integer.</summary>
        public ReadOnly<double> OffsetHeight => ReadOnly<double>();

        /// <summary>The offsetLeft read-only property of the HTMLElement interface returns the number of pixels that the upper left corner of the current element is offset to the left within the HTMLElement.offsetParent node.</summary>
        public ReadOnly<double> OffsetLeft => ReadOnly<double>();

        /// <summary>The offsetTop read-only property of the HTMLElement interface returns the distance from the outer border of the current element (including its margin) to the top padding edge of the offsetParent, the closest positioned ancestor element.</summary>
        public ReadOnly<double> OffsetTop => ReadOnly<double>();

        /// <summary>The offsetWidth read-only property of the HTMLElement interface returns the layout width of an element as an integer.</summary>
        public ReadOnly<double> OffsetWidth => ReadOnly<double>();

        /// <summary>The scrollHeight read-only property of the Element interface is a measurement of the height of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollHeight => ReadOnly<double>();

        /// <summary>The scrollLeft property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its left edge.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>The scrollTop property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its top edge.</summary>
        public Property<double> ScrollTop => Property<double>();

        /// <summary>The scrollWidth read-only property of the Element interface is a measurement of the width of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollWidth => ReadOnly<double>();

        /// <summary>The tagName read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent).</summary>
        public Property<string> TextContent => Property<string>();

        /// <summary>The HTMLElement.title property represents the title of the element: the text usually displayed in a 'tooltip' popup when the mouse is over the node.</summary>
        public Property<string> Title => Property<string>();
    }

    /// <summary>Provides information about stepChanged event callback.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "StepperChangedEventArgs")]
    public sealed class StepperChangedEventArgs : JsObject
    {
        /// <summary>Provides the index of the current step.</summary>
        public Property<int> ActiveStep => Property<int>();

        /// <summary>Provides the stepper element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Provides whether the change is triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Provides the index of the previous step.</summary>
        public Property<double> PreviousStep => Property<double>();
    }

    /// <summary>Provides information about stepChanging event callback.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "StepperChangingEventArgs")]
    public sealed class StepperChangingEventArgs : JsObject
    {
        /// <summary>Provides the index of the current step.</summary>
        public Property<int> ActiveStep => Property<int>();

        /// <summary>Provides whether the change has been prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Provides the stepper element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Provides whether the change is triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Provides the index of the previous step.</summary>
        public Property<double> PreviousStep => Property<double>();
    }

    /// <summary>Provides information about stepClick event callback.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "StepperClickEventArgs")]
    public sealed class StepperClickEventArgs : JsObject
    {
        /// <summary>Provides the index of the current step.</summary>
        public Property<int> ActiveStep => Property<int>();

        /// <summary>Provides the stepper element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Provides the index of the previous step.</summary>
        public Property<double> PreviousStep => Property<double>();
    }

    /// <summary>Interface for a class Step.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "StepModel")]
    public sealed class StepModel : JsObject
    {
        /// <summary>Defines the CSS class to customize the step appearance.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether a step is enabled or disabled.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines the icon content of the step.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines the state whether it is valid completion or not.</summary>
        public Property<bool?> IsValid => Property<bool?>(optional: true);

        /// <summary>Defines the label content of the step.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Defines whether the step is optionally to skip completion or not.</summary>
        public Property<bool> Optional => Property<bool>(optional: true);

        /// <summary>Defines the status of the step.</summary>
        public Property<FusionStepperStepStatus> Status => Property<FusionStepperStepStatus>(optional: true);

        /// <summary>Defines the text content of the step.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Stepper.template.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Stepper.template")]
    public sealed class TemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets currentStep, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CurrentStep => Property<double>();

        /// <summary>Gets step, which EJ2 passes here at run time (seen by the probe).</summary>
        public TemplateArgsStep Step => LiveObject<TemplateArgsStep>();
    }

    /// <summary>What EJ2 passes or holds as Stepper.tooltipTemplate.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Stepper.tooltipTemplate")]
    public sealed class TooltipTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public TooltipTemplateArgsValue Value => LiveObject<TooltipTemplateArgsValue>();
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as Stepper.template.step.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Stepper.template.step")]
    public sealed class TemplateArgsStep : JsObject
    {
        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets disabled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Disabled => Property<bool>();

        /// <summary>Gets iconCss, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> IconCss => Property<string>();

        /// <summary>Gets label, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Label => Property<string>();

        /// <summary>Gets optional, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Optional => Property<bool>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Stepper.tooltipTemplate.value.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Stepper.tooltipTemplate.value")]
    public sealed class TooltipTemplateArgsValue : JsObject
    {
        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets disabled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Disabled => Property<bool>();

        /// <summary>Gets iconCss, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> IconCss => Property<string>();

        /// <summary>Gets label, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Label => Property<string>();

        /// <summary>Gets optional, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Optional => Property<bool>();

        /// <summary>Gets status, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();
    }
}

/// <summary>Defines the label position in the Stepper.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStepperStepLabelPosition>))]
public enum FusionStepperStepLabelPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's End.</summary>
    [JsonStringEnumMemberName("End")]
    End,

    /// <summary>EJ2's Start.</summary>
    [JsonStringEnumMemberName("Start")]
    Start,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>Defines the status of the step.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStepperStepStatus>))]
public enum FusionStepperStepStatus
{
    /// <summary>EJ2's Completed.</summary>
    [JsonStringEnumMemberName("Completed")]
    Completed,

    /// <summary>EJ2's InProgress.</summary>
    [JsonStringEnumMemberName("InProgress")]
    InProgress,

    /// <summary>EJ2's NotStarted.</summary>
    [JsonStringEnumMemberName("NotStarted")]
    NotStarted,
}

/// <summary>Defines whether steps are display with only indicator, only labels or combination of both.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStepperStepType>))]
public enum FusionStepperStepType
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Indicator.</summary>
    [JsonStringEnumMemberName("Indicator")]
    Indicator,

    /// <summary>EJ2's Label.</summary>
    [JsonStringEnumMemberName("Label")]
    Label,
}

/// <summary>Defines the orientation type of the Stepper.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStepperStepperOrientation>))]
public enum FusionStepperStepperOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}
