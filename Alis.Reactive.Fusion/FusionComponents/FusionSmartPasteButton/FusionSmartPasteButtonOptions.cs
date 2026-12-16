namespace Alis.Reactive.Fusion.FusionComponents;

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
