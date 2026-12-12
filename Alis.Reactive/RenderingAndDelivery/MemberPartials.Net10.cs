#if NET10_0_OR_GREATER
using System;
using System.Linq.Expressions;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.TypeKnowledge;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Alis.Reactive.RenderingAndDelivery;

/// <summary>
/// The door of a view to a partial view rendered for a member of its model.
/// </summary>
public static class MemberPartials
{
    /// <summary>Renders the partial view named after the member's type, with its value as the model and its full binding name as the prefix.</summary>
    /// <remarks>A generic type names no view: pass the view name to the overload that takes one. ALIS049 refuses a generic member's type at build, and the view refuses it where it renders when the build does not see it.</remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="member">The member the partial renders, as a member path.</param>
    /// <returns>The partial's markup.</returns>
    public static Task<IHtmlContent> PartialFor<TModel, TMember>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TMember>> member)
        => html.PartialFor(member, ClassNames.PartialViewOf(typeof(TMember)));

    /// <summary>Renders a partial view for a member: the member's value is its model, and its inputs bind under the member's name.</summary>
    /// <remarks>
    /// A member whose JSON name differs from its C# name by more than case is refused where the view renders: the
    /// partial view's inputs send it under its C# name, which an endpoint that binds a JSON body does not read.
    /// </remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="member">The member the partial renders, as a member path.</param>
    /// <param name="viewName">The partial view's name, found where MVC finds a view by name.</param>
    /// <returns>The partial's markup.</returns>
    public static Task<IHtmlContent> PartialFor<TModel, TMember>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TMember>> member, string viewName)
    {
        var text = MvcText.Of(member);
        var name = html.ViewData.TemplateInfo.GetFullHtmlFieldName(text);
        var lambda = MemberLambda.Of(member, text, name, typeof(TModel));
        var services = html.ViewContext.HttpContext.RequestServices;
        var app = services.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;
        BoundInput.RefuseAPrefixNamedApart(lambda, app);
        BoundInput.RefuseAKeyReadAsAPosition(lambda, name, app);
        var model = services.GetRequiredService<ModelExpressionProvider>().CreateModelExpression(html.ViewData, member).Model;
        var data = new ViewDataDictionary<TMember>(html.ViewData, model);
        data.TemplateInfo.HtmlFieldPrefix = name;
        return html.PartialAsync(viewName, model, data);
    }
}
#endif
