#if NET48
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Renders the UI SDK tree's reactive child loader.</summary>
public static class NativeWebTreeLoaderRender
{
    /// <summary>Creates the loader to compose inside a tree with its Child builder.</summary>
    public static NativeWebTreeLoaderBuilder<TModel> NativeWebTreeLoader<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => new(plan, id);
}
#endif
