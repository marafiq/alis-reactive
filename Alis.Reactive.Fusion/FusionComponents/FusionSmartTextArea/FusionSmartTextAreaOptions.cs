using System;
using System.Collections.Generic;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// What a view sets on a smart text area it renders.
/// </summary>
public sealed class FusionSmartTextAreaOptions
{
    /// <summary>Gets or sets who is typing and why, which the suggestions are written for.</summary>
    public string UserRole { get; set; } = "";

    /// <summary>Gets or sets the phrases the person writes most, which the suggestions draw on.</summary>
    public IReadOnlyList<string> UserPhrases { get; set; } = Array.Empty<string>();

    /// <summary>Gets or sets the URL of the app's endpoint that writes the suggestion for the text the area holds.</summary>
    public string SuggestionEndpoint { get; set; } = "";

    /// <summary>Gets or sets where the area shows a suggestion.</summary>
    public FusionSmartSuggestionMode SuggestionMode { get; set; } = FusionSmartSuggestionMode.None;

    /// <summary>Gets or sets the CSS classes of the area's element, separated by spaces.</summary>
    public string CssClass { get; set; } = "";

    /// <summary>Gets or sets the number of lines of text the area shows.</summary>
    public int Rows { get; set; } = 4;
}
