#if NET10_0_OR_GREATER
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Schedule;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionRecurrenceEditorHtml
{
    private static partial RecurrenceEditorBuilder RecurrenceEditorOf<TModel>(InputField<TModel, string> field) => field.Html.EJS().RecurrenceEditor(field.Id);

    private static partial Rendered<FusionRecurrenceEditor, TModel> RenderedEditor<TModel>(InputField<TModel, string> field, RecurrenceEditorBuilder editor)
        => field.Render<FusionRecurrenceEditor>(editor.Render());
}
#endif
