using Alis.Reactive.Declarations;
using Alis.Reactive.Elements;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A smart paste button: EJ2's SmartPasteButton, which fills its form's fields from the text a person copied, as the
/// app's endpoint reads it.
/// </summary>
[Mirrors("@syncfusion/ej2-buttons", "SmartPasteButton")]
public sealed class FusionSmartPasteButton : FusionComponent
{
    /// <summary>Gets the caption the button shows.</summary>
    public Property<string> Content => Property<string>();

    /// <summary>Gets the CSS classes applied to the button.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>Gets the native button.</summary>
    public ChildElement Element => LiveObject<ChildElement>();

    /// <summary>Gets whether the button uses a right-to-left layout.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Gets the CSS classes of the button's icon.</summary>
    public Property<string> IconCss => Property<string>();

    /// <summary>Gets the icon's position relative to the caption.</summary>
    public Property<FusionSmartPasteButtonIconPosition> IconPosition => Property<FusionSmartPasteButtonIconPosition>();

    /// <summary>Gets whether the button is styled as the primary action.</summary>
    public Property<bool> IsPrimary => Property<bool>();

    /// <summary>Gets whether a click toggles the active marker on the button.</summary>
    /// <remarks>Enable the setting on the mounted button to attach the toggle handler.</remarks>
    public Property<bool> IsToggle => Property<bool>();

    /// <summary>Gets whether the button is disabled.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Applies pending changes to the button now.</summary>
    public void DataBind() => Method();

    /// <summary>Gets the native element returned by EJ2.</summary>
    /// <returns>The button on a mounted MVC intake form.</returns>
    public ChildElement GetRootElement() => ReturnedObject<ChildElement>();

    /// <summary>Rebuilds the button from its current settings and clears its active marker.</summary>
    public void Refresh() => Method();

    /// <summary>Clicks the button, as a person does.</summary>
    public void Click() => Method();

    /// <summary>Moves the keyboard's focus to the button.</summary>
    public void FocusIn() => Method();
}

/// <summary>
/// What a view sets on a smart paste button it renders.
/// </summary>
public sealed class FusionSmartPasteButtonOptions
{
    /// <summary>Gets or sets the button's text.</summary>
    public string Content { get; set; } = "";

    /// <summary>Gets or sets the URL of the app's endpoint that reads the copied text into the form's fields.</summary>
    /// <remarks>A button with no endpoint is refused when the view renders it.</remarks>
    public string AiAssistEndpoint { get; set; } = "";

    /// <summary>Gets or sets the CSS classes of the button's element, separated by spaces.</summary>
    public string CssClass { get; set; } = "";

    /// <summary>Gets or sets whether the button shows as the form's primary button.</summary>
    public bool IsPrimary { get; set; }
}
