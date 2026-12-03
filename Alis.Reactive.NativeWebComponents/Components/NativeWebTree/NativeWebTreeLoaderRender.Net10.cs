#if NET10_0_OR_GREATER
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Renders the UI SDK tree's reactive child loader.</summary>
public static class NativeWebTreeLoaderRender
{
    /// <summary>Creates the loader to compose inside a tree with its Child builder.</summary>
    public static NativeWebTreeLoaderBuilder<TModel> NativeWebTreeLoader<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => new(plan, id);
}
#endif
