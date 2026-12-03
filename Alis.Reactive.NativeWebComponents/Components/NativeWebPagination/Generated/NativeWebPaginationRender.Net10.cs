#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using static Alis.Reactive.NativeWebComponents.Components.TextMarkup;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The Razor helpers for a UI SDK pagination.</summary>
public static class NativeWebPaginationRender
{
    /// <summary>Renders navigation for the supplied number of pages.</summary>
    public static Rendered<NativeWebPagination, TModel> NativeWebPagination<TModel>(this IHtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, string id, int pageCount, string label)
    {
        if (pageCount < 1) throw new ArgumentOutOfRangeException(nameof(pageCount));
        var markup = FormattableString.Invariant($"""
            <ui-pagination id="{Encode(id)}" aria-label="{Encode(label)}" page-count="{pageCount}">
            <ui-pagination-list>
            <ui-pagination-item><ui-pagination-previous><button type="button">Previous</button></ui-pagination-previous></ui-pagination-item>
            <template><ui-pagination-item><ui-pagination-link><button type="button"></button></ui-pagination-link></ui-pagination-item></template>
            <ui-pagination-item><ui-pagination-next><button type="button">Next</button></ui-pagination-next></ui-pagination-item>
            </ui-pagination-list></ui-pagination>
            """);
        return plan.Render<NativeWebPagination>(id, FieldMarkup.Html(markup));
    }
}
#endif
