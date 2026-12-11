using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// An image editor: EJ2's ImageEditor, a picture a person crops, turns, annotates, filters and saves.
/// </summary>
[Mirrors("@syncfusion/ej2-image-editor", "ImageEditor")]
public sealed class FusionImageEditor : FusionComponent
{
    /// <summary>Specifies a boolean value whether enable undo/redo operations in the image editor.</summary>
    public Property<bool> AllowUndoRedo => Property<bool>();

    /// <summary>Applies the operations performed in the Image Editor, such as annotation drawings.</summary>
    public void Apply() => Method();

    /// <summary>Filtering an image with the given type of filters.</summary>
    public void ApplyImageFilter(Arg<FusionImageEditorImageFilterOption> filterOption) => Method([filterOption]);

    /// <summary>Event callback that is raised before an image is saved.</summary>
    public Event<BeforeSaveEventArgs> BeforeSave => Event<BeforeSaveEventArgs>();

    /// <summary>Moves a shape to ahead of one shape based on the given shape id.</summary>
    public void BringForward(Arg<string> shapeId) => Method([shapeId]);

    /// <summary>Moves a shape to the front of all other shapes based on the given shape id.</summary>
    public void BringToFront(Arg<string> shapeId) => Method([shapeId]);

    /// <summary>Specifies if it's possible to redo the last recent action made in an Image Editor.</summary>
    public MethodResult<bool> CanRedo() => Method<bool>();

    /// <summary>Specifies if it's possible to undo the last recent action made in an Image Editor.</summary>
    public MethodResult<bool> CanUndo() => Method<bool>();

    /// <summary>Clears the loaded image in the Image Editor.</summary>
    public void ClearImage() => Method();

    /// <summary>Clears the current selection performed in the image editor.</summary>
    public void ClearSelection(Arg<bool> resetCrop) => Method([resetCrop]);

    /// <summary>Clears the current selection performed in the image editor.</summary>
    public void ClearSelection() => Method();

    /// <summary>Event callback that is raised while clicking on an image in the Image Editor.</summary>
    public Event<ImageEditorClickEventArgs> Click => Event<ImageEditorClickEventArgs>();

    /// <summary>Duplicates a shape based on the given shape ID in the ImageEditor.</summary>
    public MethodResult<bool> CloneShape(Arg<string> shapeId) => Method<bool>([shapeId]);

    /// <summary>Crops an image based on the selection done in the image editor.</summary>
    public MethodResult<bool> Crop() => Method<bool>();

    /// <summary>Event callback that is raised while cropping an image.</summary>
    public Event<CropEventArgs> Cropping => Event<CropEventArgs>();

    /// <summary>Defines one or more CSS classes that can be used to customize the appearance of an Image Editor component.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Deletes a redaction based on the given shape id.</summary>
    public void DeleteRedact(Arg<string> id) => Method([id]);

    /// <summary>Deletes a shape based on the given shape id.</summary>
    public void DeleteShape(Arg<string> id) => Method([id]);

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Event callback that is raised once the component is destroyed with its elements and bound events.</summary>
    public Event<EventObject> Destroyed => Event<EventObject>();

    /// <summary>Defines whether an Image Editor component is enabled or disabled.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Discards the operations performed in the Image Editor, such as annotation drawings.</summary>
    public void Discard() => Method();

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<FusionImageEditorArrowheadType> arrowStart, Arg<FusionImageEditorArrowheadType> arrowEnd, Arg<bool> isSelected) => Method<bool>([startX, startY, endX, endY, strokeWidth, strokeColor, arrowStart, arrowEnd, isSelected]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<FusionImageEditorArrowheadType> arrowStart, Arg<FusionImageEditorArrowheadType> arrowEnd) => Method<bool>([startX, startY, endX, endY, strokeWidth, strokeColor, arrowStart, arrowEnd]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<FusionImageEditorArrowheadType> arrowStart) => Method<bool>([startX, startY, endX, endY, strokeWidth, strokeColor, arrowStart]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY, Arg<double> strokeWidth, Arg<string> strokeColor) => Method<bool>([startX, startY, endX, endY, strokeWidth, strokeColor]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY, Arg<double> strokeWidth) => Method<bool>([startX, startY, endX, endY, strokeWidth]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY) => Method<bool>([startX, startY, endX, endY]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX, Arg<double> startY, Arg<double> endX) => Method<bool>([startX, startY, endX]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX, Arg<double> startY) => Method<bool>([startX, startY]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow(Arg<double> startX) => Method<bool>([startX]);

    /// <summary>Draw arrow on an image.</summary>
    public MethodResult<bool> DrawArrow() => Method<bool>();

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x, Arg<double> y, Arg<double> radiusX, Arg<double> radiusY, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<string> fillColor, Arg<double> degree, Arg<bool> isSelected) => Method<bool>([x, y, radiusX, radiusY, strokeWidth, strokeColor, fillColor, degree, isSelected]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x, Arg<double> y, Arg<double> radiusX, Arg<double> radiusY, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<string> fillColor, Arg<double> degree) => Method<bool>([x, y, radiusX, radiusY, strokeWidth, strokeColor, fillColor, degree]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x, Arg<double> y, Arg<double> radiusX, Arg<double> radiusY, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<string> fillColor) => Method<bool>([x, y, radiusX, radiusY, strokeWidth, strokeColor, fillColor]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x, Arg<double> y, Arg<double> radiusX, Arg<double> radiusY, Arg<double> strokeWidth, Arg<string> strokeColor) => Method<bool>([x, y, radiusX, radiusY, strokeWidth, strokeColor]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x, Arg<double> y, Arg<double> radiusX, Arg<double> radiusY, Arg<double> strokeWidth) => Method<bool>([x, y, radiusX, radiusY, strokeWidth]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x, Arg<double> y, Arg<double> radiusX, Arg<double> radiusY) => Method<bool>([x, y, radiusX, radiusY]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x, Arg<double> y, Arg<double> radiusX) => Method<bool>([x, y, radiusX]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x, Arg<double> y) => Method<bool>([x, y]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse(Arg<double> x) => Method<bool>([x]);

    /// <summary>Draw ellipse on an image.</summary>
    public MethodResult<bool> DrawEllipse() => Method<bool>();

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType, Arg<string> color, Arg<string> gradientColor, Arg<double> size, Arg<double> inset, Arg<double> offset, Arg<double> borderRadius, Arg<FusionImageEditorFrameLineStyle> frameLineStyle, Arg<int> lineCount) => Method<bool>([frameType, color, gradientColor, size, inset, offset, borderRadius, frameLineStyle, lineCount]);

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType, Arg<string> color, Arg<string> gradientColor, Arg<double> size, Arg<double> inset, Arg<double> offset, Arg<double> borderRadius, Arg<FusionImageEditorFrameLineStyle> frameLineStyle) => Method<bool>([frameType, color, gradientColor, size, inset, offset, borderRadius, frameLineStyle]);

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType, Arg<string> color, Arg<string> gradientColor, Arg<double> size, Arg<double> inset, Arg<double> offset, Arg<double> borderRadius) => Method<bool>([frameType, color, gradientColor, size, inset, offset, borderRadius]);

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType, Arg<string> color, Arg<string> gradientColor, Arg<double> size, Arg<double> inset, Arg<double> offset) => Method<bool>([frameType, color, gradientColor, size, inset, offset]);

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType, Arg<string> color, Arg<string> gradientColor, Arg<double> size, Arg<double> inset) => Method<bool>([frameType, color, gradientColor, size, inset]);

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType, Arg<string> color, Arg<string> gradientColor, Arg<double> size) => Method<bool>([frameType, color, gradientColor, size]);

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType, Arg<string> color, Arg<string> gradientColor) => Method<bool>([frameType, color, gradientColor]);

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType, Arg<string> color) => Method<bool>([frameType, color]);

    /// <summary>Draw a frame on an image.</summary>
    public MethodResult<bool> DrawFrame(Arg<FusionImageEditorFrameType> frameType) => Method<bool>([frameType]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data, Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<bool> isAspectRatio, Arg<double> degree, Arg<double> opacity, Arg<bool> isSelected) => Method<bool>([data, x, y, width, height, isAspectRatio, degree, opacity, isSelected]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data, Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<bool> isAspectRatio, Arg<double> degree, Arg<double> opacity) => Method<bool>([data, x, y, width, height, isAspectRatio, degree, opacity]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data, Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<bool> isAspectRatio, Arg<double> degree) => Method<bool>([data, x, y, width, height, isAspectRatio, degree]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data, Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<bool> isAspectRatio) => Method<bool>([data, x, y, width, height, isAspectRatio]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data, Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height) => Method<bool>([data, x, y, width, height]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data, Arg<double> x, Arg<double> y, Arg<double> width) => Method<bool>([data, x, y, width]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data, Arg<double> x, Arg<double> y) => Method<bool>([data, x, y]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data, Arg<double> x) => Method<bool>([data, x]);

    /// <summary>Draw an image as annotation on an image.</summary>
    public MethodResult<bool> DrawImage(Arg<string> data) => Method<bool>([data]);

    /// <summary>Draw line on an image.</summary>
    public MethodResult<bool> DrawLine(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<bool> isSelected) => Method<bool>([startX, startY, endX, endY, strokeWidth, strokeColor, isSelected]);

    /// <summary>Draw line on an image.</summary>
    public MethodResult<bool> DrawLine(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY, Arg<double> strokeWidth, Arg<string> strokeColor) => Method<bool>([startX, startY, endX, endY, strokeWidth, strokeColor]);

    /// <summary>Draw line on an image.</summary>
    public MethodResult<bool> DrawLine(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY, Arg<double> strokeWidth) => Method<bool>([startX, startY, endX, endY, strokeWidth]);

    /// <summary>Draw line on an image.</summary>
    public MethodResult<bool> DrawLine(Arg<double> startX, Arg<double> startY, Arg<double> endX, Arg<double> endY) => Method<bool>([startX, startY, endX, endY]);

    /// <summary>Draw line on an image.</summary>
    public MethodResult<bool> DrawLine(Arg<double> startX, Arg<double> startY, Arg<double> endX) => Method<bool>([startX, startY, endX]);

    /// <summary>Draw line on an image.</summary>
    public MethodResult<bool> DrawLine(Arg<double> startX, Arg<double> startY) => Method<bool>([startX, startY]);

    /// <summary>Draw line on an image.</summary>
    public MethodResult<bool> DrawLine(Arg<double> startX) => Method<bool>([startX]);

    /// <summary>Draw line on an image.</summary>
    public MethodResult<bool> DrawLine() => Method<bool>();

    /// <summary>Draw path on an image.</summary>
    public MethodResult<bool> DrawPath(Arg<IReadOnlyList<FusionImageEditorPoint>> pointColl, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<bool> isSelected) => Method<bool>([pointColl, strokeWidth, strokeColor, isSelected]);

    /// <summary>Draw path on an image.</summary>
    public MethodResult<bool> DrawPath(Arg<IReadOnlyList<FusionImageEditorPoint>> pointColl, Arg<double> strokeWidth, Arg<string> strokeColor) => Method<bool>([pointColl, strokeWidth, strokeColor]);

    /// <summary>Draw path on an image.</summary>
    public MethodResult<bool> DrawPath(Arg<IReadOnlyList<FusionImageEditorPoint>> pointColl, Arg<double> strokeWidth) => Method<bool>([pointColl, strokeWidth]);

    /// <summary>Draw path on an image.</summary>
    public MethodResult<bool> DrawPath(Arg<IReadOnlyList<FusionImageEditorPoint>> pointColl) => Method<bool>([pointColl]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<string> fillColor, Arg<double> degree, Arg<bool> isSelected, Arg<double> borderRadius) => Method<bool>([x, y, width, height, strokeWidth, strokeColor, fillColor, degree, isSelected, borderRadius]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<string> fillColor, Arg<double> degree, Arg<bool> isSelected) => Method<bool>([x, y, width, height, strokeWidth, strokeColor, fillColor, degree, isSelected]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<string> fillColor, Arg<double> degree) => Method<bool>([x, y, width, height, strokeWidth, strokeColor, fillColor, degree]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<double> strokeWidth, Arg<string> strokeColor, Arg<string> fillColor) => Method<bool>([x, y, width, height, strokeWidth, strokeColor, fillColor]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<double> strokeWidth, Arg<string> strokeColor) => Method<bool>([x, y, width, height, strokeWidth, strokeColor]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<double> strokeWidth) => Method<bool>([x, y, width, height, strokeWidth]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height) => Method<bool>([x, y, width, height]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y, Arg<double> width) => Method<bool>([x, y, width]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x, Arg<double> y) => Method<bool>([x, y]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle(Arg<double> x) => Method<bool>([x]);

    /// <summary>Draw a rectangle on an image.</summary>
    public MethodResult<bool> DrawRectangle() => Method<bool>();

    /// <summary>Draw a redaction on an image.</summary>
    public MethodResult<bool> DrawRedact(Arg<FusionImageEditorRedactType> type, Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height, Arg<double> value) => Method<bool>([type, x, y, width, height, value]);

    /// <summary>Draw a redaction on an image.</summary>
    public MethodResult<bool> DrawRedact(Arg<FusionImageEditorRedactType> type, Arg<double> x, Arg<double> y, Arg<double> width, Arg<double> height) => Method<bool>([type, x, y, width, height]);

    /// <summary>Draw a redaction on an image.</summary>
    public MethodResult<bool> DrawRedact(Arg<FusionImageEditorRedactType> type, Arg<double> x, Arg<double> y, Arg<double> width) => Method<bool>([type, x, y, width]);

    /// <summary>Draw a redaction on an image.</summary>
    public MethodResult<bool> DrawRedact(Arg<FusionImageEditorRedactType> type, Arg<double> x, Arg<double> y) => Method<bool>([type, x, y]);

    /// <summary>Draw a redaction on an image.</summary>
    public MethodResult<bool> DrawRedact(Arg<FusionImageEditorRedactType> type, Arg<double> x) => Method<bool>([type, x]);

    /// <summary>Draw a redaction on an image.</summary>
    public MethodResult<bool> DrawRedact(Arg<FusionImageEditorRedactType> type) => Method<bool>([type]);

    /// <summary>Draw a redaction on an image.</summary>
    public MethodResult<bool> DrawRedact() => Method<bool>();

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color, Arg<bool> isSelected, Arg<double> degree, Arg<string> fillColor, Arg<string> strokeColor, Arg<double> strokeWidth, Arg<IReadOnlyList<FusionImageEditorTransformationCollection>> transformCollection, Arg<bool> underline, Arg<bool> strikethrough) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color, isSelected, degree, fillColor, strokeColor, strokeWidth, transformCollection, underline, strikethrough]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color, Arg<bool> isSelected, Arg<double> degree, Arg<string> fillColor, Arg<string> strokeColor, Arg<double> strokeWidth, Arg<IReadOnlyList<FusionImageEditorTransformationCollection>> transformCollection, Arg<bool> underline) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color, isSelected, degree, fillColor, strokeColor, strokeWidth, transformCollection, underline]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color, Arg<bool> isSelected, Arg<double> degree, Arg<string> fillColor, Arg<string> strokeColor, Arg<double> strokeWidth, Arg<IReadOnlyList<FusionImageEditorTransformationCollection>> transformCollection) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color, isSelected, degree, fillColor, strokeColor, strokeWidth, transformCollection]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color, Arg<bool> isSelected, Arg<double> degree, Arg<string> fillColor, Arg<string> strokeColor, Arg<double> strokeWidth) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color, isSelected, degree, fillColor, strokeColor, strokeWidth]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color, Arg<bool> isSelected, Arg<double> degree, Arg<string> fillColor, Arg<string> strokeColor) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color, isSelected, degree, fillColor, strokeColor]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color, Arg<bool> isSelected, Arg<double> degree, Arg<string> fillColor) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color, isSelected, degree, fillColor]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color, Arg<bool> isSelected, Arg<double> degree) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color, isSelected, degree]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color, Arg<bool> isSelected) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color, isSelected]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic, Arg<string> color) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic, color]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold, Arg<bool> italic) => Method<bool>([x, y, text, fontFamily, fontSize, bold, italic]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize, Arg<bool> bold) => Method<bool>([x, y, text, fontFamily, fontSize, bold]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily, Arg<double> fontSize) => Method<bool>([x, y, text, fontFamily, fontSize]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text, Arg<string> fontFamily) => Method<bool>([x, y, text, fontFamily]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y, Arg<string> text) => Method<bool>([x, y, text]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x, Arg<double> y) => Method<bool>([x, y]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText(Arg<double> x) => Method<bool>([x]);

    /// <summary>Draw a text on an image.</summary>
    public MethodResult<bool> DrawText() => Method<bool>();

    /// <summary>Event callback that is triggered after the completion of an editing action in the image editor.</summary>
    public Event<EditCompleteEventArgs> EditComplete => Event<EditCompleteEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLDivElement Element => LiveObject<HTMLDivElement>();

    /// <summary>Enable or disable a shape drawing option in an Image Editor.</summary>
    public void EnableShapeDrawing(Arg<FusionImageEditorShapeType> shapeType, Arg<bool> isEnabled) => Method([shapeType, isEnabled]);

    /// <summary>Enable text area editing in the ImageEditor.</summary>
    public void EnableTextEditing() => Method();

    /// <summary>Export an image using the specified file name and the extension.</summary>
    public void Export(Arg<string> type, Arg<string> fileName, Arg<double> imageQuality) => Method([type, fileName, imageQuality]);

    /// <summary>Export an image using the specified file name and the extension.</summary>
    public void Export(Arg<string> type, Arg<string> fileName) => Method([type, fileName]);

    /// <summary>Export an image using the specified file name and the extension.</summary>
    public void Export(Arg<string> type) => Method([type]);

    /// <summary>Export an image using the specified file name and the extension.</summary>
    public void Export() => Method();

    /// <summary>Event callback that is raised once an image is opened in an Image Editor.</summary>
    public Event<OpenEventArgs> FileOpened => Event<OpenEventArgs>();

    /// <summary>Finetuning an image with the given type of finetune and its value in the image editor.</summary>
    public void FinetuneImage(Arg<FusionImageEditorImageFinetuneOption> finetuneOption, Arg<double> value) => Method([finetuneOption, value]);

    /// <summary>Specifies the finetune settings option which can be used to perform color adjustments in the image editor control.</summary>
    public FinetuneSettingsModel FinetuneSettings => LiveObject<FinetuneSettingsModel>();

    /// <summary>Event callback that is raised when applying fine tune to an image.</summary>
    public Event<FinetuneEventArgs> FinetuneValueChanging => Event<FinetuneEventArgs>();

    /// <summary>Flips an image by horizontally or vertically in the image editor.</summary>
    public void Flip(Arg<FusionImageEditorDirection> direction) => Method([direction]);

    /// <summary>Event callback that is raised while flipping an image.</summary>
    public Event<FlipEventArgs> Flipping => Event<FlipEventArgs>();

    /// <summary>Predefine the font families that populate in font family dropdown list from the toolbar.</summary>
    public FontFamilyModel FontFamily => LiveObject<FontFamilyModel>();

    /// <summary>Event callback that is raised while applying frames on an image.</summary>
    public Event<FrameChangeEventArgs> FrameChange => Event<FrameChangeEventArgs>();

    /// <summary>Enable or disable a freehand drawing in an Image Editor.</summary>
    public void FreehandDraw(Arg<bool> value) => Method([value]);

    /// <summary>Returns an image as ImageData to load it in to a canvas.</summary>
    public void GetImageData(Arg<bool> includeAnnotations) => Method([includeAnnotations]);

    /// <summary>Returns an image as ImageData to load it in to a canvas.</summary>
    public void GetImageData() => Method();

    /// <summary>Get the dimension of an image in the image editor such as x, y, width, and height.</summary>
    public MethodResult<FusionImageEditorDimension> GetImageDimension() => Method<FusionImageEditorDimension>();

    /// <summary>Update filter to the canvas in the ImageEditor.</summary>
    public MethodResult<string> GetImageFilter(Arg<FusionImageEditorImageFilterOption> filterOption) => Method<string>([filterOption]);

    /// <summary>Get all the shapes details which is drawn on an image editor.</summary>
    public MethodResult<IReadOnlyList<FusionImageEditorRedactSettings>> GetRedacts() => Method<IReadOnlyList<FusionImageEditorRedactSettings>>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Get particular shapes details based on id of the shape which is drawn on an image editor.</summary>
    public MethodResult<FusionImageEditorShapeSettings> GetShapeSetting(Arg<string> id) => Method<FusionImageEditorShapeSettings>([id]);

    /// <summary>Get all the shapes details which is drawn on an image editor.</summary>
    public MethodResult<IReadOnlyList<FusionImageEditorShapeSettings>> GetShapeSettings() => Method<IReadOnlyList<FusionImageEditorShapeSettings>>();

    /// <summary>Specifies the height of the Image Editor.</summary>
    public Property<string> Height => Property<string>();

    /// <summary>Event callback that is raised when applying filter to an image.</summary>
    public Event<ImageFilterEventArgs> ImageFiltering => Event<ImageFilterEventArgs>();

    /// <summary>Determines whether high-quality images should be smoothed when rendered.</summary>
    public Property<bool> ImageSmoothingEnabled => Property<bool>();

    /// <summary>Mirrors EJ2's initialize.</summary>
    public void Initialize() => Method();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Opens an image as URL or ImageData for editing in an image editor.</summary>
    public void Open(Arg<string> data, Arg<bool> resetChanges, Arg<FusionImageEditorImageSettings> imageSettings) => Method([data, resetChanges, imageSettings]);

    /// <summary>Opens an image as URL or ImageData for editing in an image editor.</summary>
    public void Open(Arg<string> data, Arg<bool> resetChanges) => Method([data, resetChanges]);

    /// <summary>Opens an image as URL or ImageData for editing in an image editor.</summary>
    public void Open(Arg<string> data) => Method([data]);

    /// <summary>Enable or disable a panning on the Image Editor.</summary>
    public void Pan(Arg<bool> value, Arg<double> x, Arg<double> y) => Method([value, x, y]);

    /// <summary>Enable or disable a panning on the Image Editor.</summary>
    public void Pan(Arg<bool> value, Arg<double> x) => Method([value, x]);

    /// <summary>Enable or disable a panning on the Image Editor.</summary>
    public void Pan(Arg<bool> value) => Method([value]);

    /// <summary>Event callback that is raised while panning an image.</summary>
    public Event<PanEventArgsObject> Panning => Event<PanEventArgsObject>();

    /// <summary>Event callback that is raised once the quick access toolbar item is clicked.</summary>
    public Event<ClickEventArgs> QuickAccessToolbarItemClick => Event<ClickEventArgs>();

    /// <summary>Event callback that is raised when opening the quick access toolbar.</summary>
    public Event<QuickAccessToolbarEventArgs> QuickAccessToolbarOpen => Event<QuickAccessToolbarEventArgs>();

    /// <summary>Specifies a template for the quick access toolbar.</summary>
    public WriteOnly<string> QuickAccessToolbarTemplate => WriteOnly<string>();

    /// <summary>Specifies a template for the quick access toolbar. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<QuickAccessToolbarTemplateArgs, string> QuickAccessToolbarTemplateCallback => Callback<QuickAccessToolbarTemplateArgs, string>(name: "quickAccessToolbarTemplate");

    /// <summary>Redo the last user action that was undone by the user or undo method.</summary>
    public void Redo() => Method();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Reset all the changes done in an image editor and revert to original image.</summary>
    public void Reset() => Method();

    /// <summary>Resize an image by changing its width and height.</summary>
    public MethodResult<bool> Resize(Arg<double> width, Arg<double> height, Arg<bool> isAspectRatio) => Method<bool>([width, height, isAspectRatio]);

    /// <summary>Resize an image by changing its width and height.</summary>
    public MethodResult<bool> Resize(Arg<double> width, Arg<double> height) => Method<bool>([width, height]);

    /// <summary>Event callback that is raised while resizing an image.</summary>
    public Event<ResizeEventArgs> Resizing => Event<ResizeEventArgs>();

    /// <summary>Rotate an image to clockwise and anti-clockwise.</summary>
    public MethodResult<bool> Rotate(Arg<double> degree) => Method<bool>([degree]);

    /// <summary>Event callback that is raised while rotating an image.</summary>
    public Event<RotateEventArgs> Rotating => Event<RotateEventArgs>();

    /// <summary>Event callback that is raised once an image is saved.</summary>
    public Event<SaveEventArgs> Saved => Event<SaveEventArgs>();

    /// <summary>Perform selection in an image editor.</summary>
    public void Select(Arg<string> type, Arg<double> startX, Arg<double> startY, Arg<double> width, Arg<double> height) => Method([type, startX, startY, width, height]);

    /// <summary>Perform selection in an image editor.</summary>
    public void Select(Arg<string> type, Arg<double> startX, Arg<double> startY, Arg<double> width) => Method([type, startX, startY, width]);

    /// <summary>Perform selection in an image editor.</summary>
    public void Select(Arg<string> type, Arg<double> startX, Arg<double> startY) => Method([type, startX, startY]);

    /// <summary>Perform selection in an image editor.</summary>
    public void Select(Arg<string> type, Arg<double> startX) => Method([type, startX]);

    /// <summary>Perform selection in an image editor.</summary>
    public void Select(Arg<string> type) => Method([type]);

    /// <summary>Select a redaction based on the given redaction id.</summary>
    public MethodResult<bool> SelectRedact(Arg<string> id) => Method<bool>([id]);

    /// <summary>Select a shape based on the given shape id.</summary>
    public MethodResult<bool> SelectShape(Arg<string> id) => Method<bool>([id]);

    /// <summary>Event callback that is raised while changing selection in an Image Editor.</summary>
    public Event<SelectionChangeEventArgs> SelectionChanging => Event<SelectionChangeEventArgs>();

    /// <summary>Specifies the selection settings to customize selection.</summary>
    public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>();

    /// <summary>Moves a shape to behind one shape based on the given shape id.</summary>
    public void SendBackward(Arg<string> shapeId) => Method([shapeId]);

    /// <summary>Moves a shape to behind all other shapes based on the given shape id.</summary>
    public void SendToBack(Arg<string> shapeId) => Method([shapeId]);

    /// <summary>Event callback that is raised after shape changing action is performed in an image editor.</summary>
    public Event<ShapeChangeEventArgs> ShapeChange => Event<ShapeChangeEventArgs>();

    /// <summary>Event callback that is raised while changing shapes in an Image Editor.</summary>
    public Event<ShapeChangeEventArgs> ShapeChanging => Event<ShapeChangeEventArgs>();

    /// <summary>Specifies whether to show/hide the quick access toolbar.</summary>
    public Property<bool> ShowQuickAccessToolbar => Property<bool>();

    /// <summary>Straightens an image by rotating it clockwise or counterclockwise.</summary>
    public MethodResult<bool> StraightenImage(Arg<double> degree) => Method<bool>([degree]);

    /// <summary>Specifies the theme of the Image Editor.</summary>
    public Property<FusionImageEditorTheme> Theme => Property<FusionImageEditorTheme>();

    /// <summary>Specifies the toolbar items to perform UI interactions.</summary>
    public Property<IReadOnlyList<string>?> Toolbar => Property<IReadOnlyList<string>?>();

    /// <summary>Specifies the toolbar items to perform UI interactions.</summary>
    public LiveObjects<ItemModel> ToolbarObjects => LiveObjects<ItemModel>(name: "toolbar", nullable: true);

    /// <summary>Event callback that is raised once the toolbar is created.</summary>
    public Event<ToolbarEventArgs> ToolbarCreated => Event<ToolbarEventArgs>();

    /// <summary>Event callback that is raised once the toolbar item is clicked.</summary>
    public Event<ClickEventArgs> ToolbarItemClicked => Event<ClickEventArgs>();

    /// <summary>Specifies a custom template for the toolbar of an image editor control.</summary>
    public WriteOnly<string> ToolbarTemplate => WriteOnly<string>();

    /// <summary>Specifies a custom template for the toolbar of an image editor control. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<ToolbarTemplateArgs, string> ToolbarTemplateCallback => Callback<ToolbarTemplateArgs, string>(name: "toolbarTemplate");

    /// <summary>Event callback that is raised while updating/refreshing the toolbar {% codeBlock src='image-editor/toolbarUpdating/index.md' %}{% endcodeBlock %}.</summary>
    public Event<ToolbarEventArgs> ToolbarUpdating => Event<ToolbarEventArgs>();

    /// <summary>Mirrors EJ2's triggerEditCompleteEvent.</summary>
    public void TriggerEditCompleteEvent(TypedSource<EditCompleteEventArgs> args) => Method([(Arg<EditCompleteEventArgs>)args]);

    /// <summary>Reverse the last action which performed by the user in the Image Editor.</summary>
    public void Undo() => Method();

    /// <summary>To refresh the Canvas Wrapper.</summary>
    public void Update() => Method();

    /// <summary>This method is used to update the existing redacts by changing its height, width, blur, and pixel size in the component.</summary>
    public MethodResult<bool> UpdateRedact(Arg<FusionImageEditorRedactSettings> setting, Arg<bool> isSelected) => Method<bool>([setting, isSelected]);

    /// <summary>This method is used to update the existing redacts by changing its height, width, blur, and pixel size in the component.</summary>
    public MethodResult<bool> UpdateRedact(Arg<FusionImageEditorRedactSettings> setting) => Method<bool>([setting]);

    /// <summary>This method is used to update the existing shapes by changing its height, width, color, and font styles in the component.</summary>
    public MethodResult<bool> UpdateShape(Arg<FusionImageEditorShapeSettings> setting, Arg<bool> isSelected) => Method<bool>([setting, isSelected]);

    /// <summary>This method is used to update the existing shapes by changing its height, width, color, and font styles in the component.</summary>
    public MethodResult<bool> UpdateShape(Arg<FusionImageEditorShapeSettings> setting) => Method<bool>([setting]);

    /// <summary>Represents the settings for configuring image uploads.</summary>
    public UploadSettingsModel UploadSettings => LiveObject<UploadSettingsModel>();

    /// <summary>Specifies the width of an Image Editor.</summary>
    public Property<string> Width => Property<string>();

    /// <summary>Zoom in or out on a point in the image editor.</summary>
    public void Zoom(Arg<double> zoomFactor, Arg<FusionImageEditorPoint> zoomPoint) => Method([zoomFactor, zoomPoint]);

    /// <summary>Zoom in or out on a point in the image editor.</summary>
    public void Zoom(Arg<double> zoomFactor) => Method([zoomFactor]);

    /// <summary>Specifies the zoom settings to perform zooming action.</summary>
    public ZoomSettingsModel ZoomSettings => LiveObject<ZoomSettingsModel>();

    /// <summary>Event callback that is raised while zooming an image.</summary>
    public Event<ZoomEventArgs> Zooming => Event<ZoomEventArgs>();

    /// <summary>The Interface which contains the properties for before saving the canvas as image.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "BeforeSaveEventArgs")]
    public sealed class BeforeSaveEventArgs : JsObject
    {
        /// <summary>Defines whether the to cancel the saving action in the image editor.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the file name for an image.</summary>
        public Property<string> FileName => Property<string>();

        /// <summary>Returns the file type for an image.</summary>
        public Property<FusionImageEditorFileType> FileType => Property<FusionImageEditorFileType>();

        /// <summary>Returns the Quality of an image.</summary>
        public ReadOnly<double?> ImageQuality => ReadOnly<double?>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface that provides information to the click event in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditorClickEventArgs")]
    public sealed class ImageEditorClickEventArgs : JsObject
    {
        /// <summary>Returns the x and y coordinates of the mouse or touch action which performed in the Image Editor.</summary>
        public Point Point => LiveObject<Point>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Interface which contains the properties for crop transition occurs in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "CropEventArgs")]
    public sealed class CropEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the cropping action of image editor.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the end point of the crop region.</summary>
        public Point EndPoint => LiveObject<Point>();

        /// <summary>Specifies whether to prevent scale-based cropping in the image editor.</summary>
        public Property<bool> PreventScaling => Property<bool>(optional: true);

        /// <summary>Returns the start point of the crop region.</summary>
        public Point StartPoint => LiveObject<Point>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The stopImmediatePropagation() method of the Event interface prevents other listeners of the same event from being called.</summary>
        public void StopImmediatePropagation() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The read-only target property of the Event interface is a reference to the object onto which the event was dispatched.</summary>
        public EventTarget Target => LiveObject<EventTarget>(nullable: true);

        /// <summary>The timeStamp read-only property of the Event interface returns the time (in milliseconds) at which the event was created.</summary>
        public ReadOnly<double> TimeStamp => ReadOnly<double>();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>Defines the properties related to actions performed within the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "EditCompleteEventArgs")]
    public sealed class EditCompleteEventArgs : JsObject
    {
        /// <summary>Represents an action performed within the Image Editor.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Gets actionEventArgs, which EJ2 passes here at run time (seen by the probe).</summary>
        public EditCompleteEventArgsActionEventArgs ActionEventArgs => LiveObject<EditCompleteEventArgsActionEventArgs>(nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The HTMLDivElement interface provides special properties (beyond the regular HTMLElement interface it also has available to it by inheritance) for manipulating elements.</summary>
    [Mirrors("lib.dom", "HTMLDivElement")]
    public sealed class HTMLDivElement : JsObject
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

    /// <summary>The Interface which contains the properties for opening the image.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "OpenEventArgs")]
    public sealed class OpenEventArgs : JsObject
    {
        /// <summary>Returns the file name of an image.</summary>
        public Property<string> FileName => Property<string>();

        /// <summary>Returns the file type of an image.</summary>
        public Property<FusionImageEditorFileType> FileType => Property<FusionImageEditorFileType>();

        /// <summary>Returns whether the loaded file is valid in the image editor.</summary>
        public Property<bool> IsValidImage => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class FinetuneSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "FinetuneSettingsModel")]
    public sealed class FinetuneSettingsModel : JsObject
    {
        /// <summary>Represents a finetune setting for adjusting the blur of an image.</summary>
        public ImageFinetuneValue Blur => LiveObject<ImageFinetuneValue>(optional: true, nullable: true);

        /// <summary>Represents a finetune setting for adjusting the brightness of an image.</summary>
        public ImageFinetuneValue Brightness => LiveObject<ImageFinetuneValue>(optional: true, nullable: true);

        /// <summary>Represents a finetune setting for adjusting the contrast of an image.</summary>
        public ImageFinetuneValue Contrast => LiveObject<ImageFinetuneValue>(optional: true, nullable: true);

        /// <summary>Represents a finetune setting for adjusting the exposure of an image.</summary>
        public ImageFinetuneValue Exposure => LiveObject<ImageFinetuneValue>(optional: true, nullable: true);

        /// <summary>Represents a finetune setting for adjusting the hue of an image.</summary>
        public ImageFinetuneValue Hue => LiveObject<ImageFinetuneValue>(optional: true, nullable: true);

        /// <summary>Represents a finetune setting for adjusting the opacity of an image.</summary>
        public ImageFinetuneValue Opacity => LiveObject<ImageFinetuneValue>(optional: true, nullable: true);

        /// <summary>Represents a finetune setting for adjusting the saturation of an image.</summary>
        public ImageFinetuneValue Saturation => LiveObject<ImageFinetuneValue>(optional: true, nullable: true);
    }

    /// <summary>The interface which contains the properties for fine tunes option for the image.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "FinetuneEventArgs")]
    public sealed class FinetuneEventArgs : JsObject
    {
        /// <summary>Defines the cancel option to cancel the fine tunes action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the type of fine tunes.</summary>
        public Property<FusionImageEditorImageFinetuneOption> Finetune => Property<FusionImageEditorImageFinetuneOption>();

        /// <summary>Specifies the value of the fine tunes.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Interface which contains the properties for flip transition in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "FlipEventArgs")]
    public sealed class FlipEventArgs : JsObject
    {
        /// <summary>Defines the cancel option to cancel the flip action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the direction(Horizontal and vertical) to be flipped.</summary>
        public Property<string> Direction => Property<string>();

        /// <summary>Returns the previous flipped direction of image.</summary>
        public Property<string> PreviousDirection => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class FontFamily.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "FontFamilyModel")]
    public sealed class FontFamilyModel : JsObject
    {
        /// <summary>Specifies default font family selection.</summary>
        public Property<string> Default => Property<string>(optional: true);

        /// <summary>Specifies default font family items.</summary>
        public LiveObjects<ItemModelObject> Items => LiveObjects<ItemModelObject>(optional: true, nullable: true);
    }

    /// <summary>The Interface which contains the properties for frame action in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "FrameChangeEventArgs")]
    public sealed class FrameChangeEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the frame changing action of image editor.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current frame settings to be applied on the image.</summary>
        public FrameSettings CurrentFrameSetting => LiveObject<FrameSettings>();

        /// <summary>Returns the previous frame settings applied on the image.</summary>
        public FrameSettings PreviousFrameSetting => LiveObject<FrameSettings>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>The interface which contains the properties for filter option for the image.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageFilterEventArgs")]
    public sealed class ImageFilterEventArgs : JsObject
    {
        /// <summary>Defines the cancel option to cancel the filter action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the when applying filter to an image.</summary>
        public Property<FusionImageEditorImageFilterOption> Filter => Property<FusionImageEditorImageFilterOption>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Interface which contains the properties for pan transition occur in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "PanEventArgs")]
    public sealed class PanEventArgsObject : JsObject
    {
        /// <summary>Defines whether to cancel the panning action of image editor.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the (x, y) point to be panning ended.</summary>
        public Point EndPoint => LiveObject<Point>();

        /// <summary>Returns the (x, y) point of panning started.</summary>
        public Point StartPoint => LiveObject<Point>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>An interface that holds options to control the toolbar clicked action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ClickEventArgs")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current Toolbar Item Object.</summary>
        public ItemModel Item => LiveObject<ItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current Event arguments.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>();
    }

    /// <summary>Interface for quick access toolbar for the image.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "QuickAccessToolbarEventArgs")]
    public sealed class QuickAccessToolbarEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the quick access toolbar the opening action.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the type of shape to be selected such as Rectangle, Text, Line, Ellipse, Arrow, Path, Image, or Freehand draw.</summary>
        public Property<string> Shape => Property<string>(optional: true);

        /// <summary>Specifies the collection of toolbar items to be rendered in a quick access toolbar.</summary>
        public Property<IReadOnlyList<string>> ToolbarItems => Property<IReadOnlyList<string>>();

        /// <summary>Specifies the collection of toolbar items to be rendered in a quick access toolbar.</summary>
        public LiveObjects<ItemModel> ToolbarItemsObjects => LiveObjects<ItemModel>(name: "toolbarItems");

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.quickAccessToolbarTemplate.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.quickAccessToolbarTemplate")]
    public sealed class QuickAccessToolbarTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>The Interface which contains the properties for resize action in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ResizeEventArgs")]
    public sealed class ResizeEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the resizing action of image editor.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the height of the image after resizing can be performed.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Returns whether the resizing action should be an aspect ratio resizing or not.</summary>
        public Property<bool> IsAspectRatio => Property<bool>();

        /// <summary>Returns the height of the image before resizing can be performed.</summary>
        public Property<double> PreviousHeight => Property<double>();

        /// <summary>Returns the width of the image before resizing can be performed.</summary>
        public Property<double> PreviousWidth => Property<double>();

        /// <summary>Returns the width of the image after resizing can be performed.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Interface which contains the properties for rotate transition in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "RotateEventArgs")]
    public sealed class RotateEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the rotating action of image editor.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the current degree to be rotated.</summary>
        public Property<double> CurrentDegree => Property<double>();

        /// <summary>Returns the previous degree of rotated image.</summary>
        public Property<double> PreviousDegree => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Interface which contains the properties for saving the canvas as image.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "SaveEventArgs")]
    public sealed class SaveEventArgs : JsObject
    {
        /// <summary>Returns the file name of an image.</summary>
        public Property<string> FileName => Property<string>();

        /// <summary>Returns the file type of an image.</summary>
        public Property<FusionImageEditorFileType> FileType => Property<FusionImageEditorFileType>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Interface which contains the properties for selection change in Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "SelectionChangeEventArgs")]
    public sealed class SelectionChangeEventArgs : JsObject
    {
        /// <summary>Returns the name of the action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Returns the object of selection which is inserted or deleted or resized or customized the UI.</summary>
        public CropSelectionSettings CurrentSelectionSettings => LiveObject<CropSelectionSettings>(optional: true);

        /// <summary>Returns the object of selection before resized, or customized the UI.</summary>
        public CropSelectionSettings PreviousSelectionSettings => LiveObject<CropSelectionSettings>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "SelectionSettingsModel")]
    public sealed class SelectionSettingsModel : JsObject
    {
        /// <summary>Represents fill color of circle selection in the image editor.</summary>
        public Property<string?> FillColor => Property<string?>(optional: true);

        /// <summary>Specifies a boolean value whether to show circle on selection in the image editor.</summary>
        public Property<bool> ShowCircle => Property<bool>(optional: true);

        /// <summary>Represents stroke color of circle selection in the image editor.</summary>
        public Property<string?> StrokeColor => Property<string?>(optional: true);
    }

    /// <summary>The Interface which contains the properties for shape change in Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ShapeChangeEventArgs")]
    public sealed class ShapeChangeEventArgs : JsObject
    {
        /// <summary>Returns the name of the action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Prevents shapes from being dragged outside the image boundary.</summary>
        public Property<bool> AllowShapeOverflow => Property<bool>(optional: true);

        /// <summary>Defines the cancel option to cancel the shape change action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the object of shape which is inserted or moved or deleted or resized or customized the UI.</summary>
        public ShapeSettings CurrentShapeSettings => LiveObject<ShapeSettings>(optional: true);

        /// <summary>Returns the object of shape before moved, resized, or customized the UI.</summary>
        public ShapeSettings PreviousShapeSettings => LiveObject<ShapeSettings>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionImageEditorItemAlign> Align => Property<FusionImageEditorItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionImageEditorOverflowOption> Overflow => Property<FusionImageEditorOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionImageEditorDisplayMode> ShowTextOn => Property<FusionImageEditorDisplayMode>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> SuffixIcon => Property<string>(optional: true);

        /// <summary>Specifies the tab order of the Toolbar items.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the HTML element/element ID as a string that can be added as a Toolbar command.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the text to be displayed on hovering the Toolbar button.</summary>
        public Property<string> TooltipText => Property<string>(optional: true);

        /// <summary>Specifies the types of command to be rendered in the Toolbar.</summary>
        public Property<FusionImageEditorItemType> Type => Property<FusionImageEditorItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>The Interface which contains the properties for Toolbar events.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ToolbarEventArgs")]
    public sealed class ToolbarEventArgs : JsObject
    {
        /// <summary>Defines whether the to cancel the toolbar updating/refreshing action in the image editor.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the current toolbar item.</summary>
        public ItemModel Item => LiveObject<ItemModel>(optional: true);

        /// <summary>Specifies the toolbar item collection to be rendered as contextual toolbar.</summary>
        public Property<IReadOnlyList<string>> ToolbarItems => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the toolbar item collection to be rendered as contextual toolbar.</summary>
        public LiveObjects<ItemModel> ToolbarItemsObjects => LiveObjects<ItemModel>(name: "toolbarItems", optional: true, nullable: true);

        /// <summary>Returns the current toolbar type.</summary>
        public Property<string> ToolbarType => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.toolbarTemplate.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.toolbarTemplate")]
    public sealed class ToolbarTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Interface for a class UploadSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "UploadSettingsModel")]
    public sealed class UploadSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed file extensions for uploaded images.</summary>
        public Property<string?> AllowedExtensions => Property<string?>(optional: true);

        /// <summary>Specifies the maximum size (in bytes) for the uploaded image.</summary>
        public Property<double?> MaxFileSize => Property<double?>(optional: true);

        /// <summary>Specifies the minimum size (in bytes) for the uploaded image.</summary>
        public Property<double?> MinFileSize => Property<double?>(optional: true);
    }

    /// <summary>Interface for a class ZoomSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ZoomSettingsModel")]
    public sealed class ZoomSettingsModel : JsObject
    {
        /// <summary>Specifies the maximum zooming level to limit the zooming.</summary>
        public Property<double> MaxZoomFactor => Property<double>(optional: true);

        /// <summary>Specifies the minimum zooming level to limit the zooming.</summary>
        public Property<double> MinZoomFactor => Property<double>(optional: true);

        /// <summary>Specifies the default zoom factor to be applied on initial loading of image.</summary>
        public Property<double> ZoomFactor => Property<double>(optional: true);

        /// <summary>Specifies the point in which the zooming has been performed in the image editor.</summary>
        public Point ZoomPoint => LiveObject<Point>(optional: true);

        /// <summary>Specifies the available options for zooming in an image editor control.</summary>
        public Property<FusionImageEditorZoomTrigger?> ZoomTrigger => Property<FusionImageEditorZoomTrigger?>(optional: true);
    }

    /// <summary>The Interface which contains the properties for zoom transition occur in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ZoomEventArgs")]
    public sealed class ZoomEventArgs : JsObject
    {
        /// <summary>Specifies a value that indicates whether the zooming action can be canceled in image editor.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the current zoomed level, in which the loaded image is enlarged in the image editor.</summary>
        public Property<double> CurrentZoomFactor => Property<double>();

        /// <summary>Returns the previous zoom factor that already had before this current zooming action.</summary>
        public Property<double> PreviousZoomFactor => Property<double>();

        /// <summary>Returns the point in which the zooming action was performed.</summary>
        public Point ZoomPoint => LiveObject<Point>();

        /// <summary>Returns the type of zooming performed in the image editor.</summary>
        public Property<string> ZoomTrigger => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Interface which contains the properties for Point Object in the image editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "Point")]
    public sealed class Point : JsObject
    {
        /// <summary>Returns the x position in the canvas.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Returns y position in the canvas.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.EditCompleteEventArgs.actionEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.EditCompleteEventArgs.actionEventArgs")]
    public sealed class EditCompleteEventArgsActionEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets currentDegree, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CurrentDegree => Property<double>(optional: true);

        /// <summary>Gets currentSelectionSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public EditCompleteEventArgsActionEventArgsCurrentSelectionSettings CurrentSelectionSettings => LiveObject<EditCompleteEventArgsActionEventArgsCurrentSelectionSettings>(optional: true);

        /// <summary>Gets currentShapeSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public EditCompleteEventArgsActionEventArgsCurrentShapeSettings CurrentShapeSettings => LiveObject<EditCompleteEventArgsActionEventArgsCurrentShapeSettings>(optional: true);

        /// <summary>Gets currentZoomFactor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CurrentZoomFactor => Property<double>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets endPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public EditCompleteEventArgsActionEventArgsEndPoint EndPoint => LiveObject<EditCompleteEventArgsActionEventArgsEndPoint>(optional: true);

        /// <summary>Gets fileName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Gets fileType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FileType => Property<string>(optional: true);

        /// <summary>Gets isValidImage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsValidImage => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets preventScaling, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PreventScaling => Property<bool>(optional: true);

        /// <summary>Gets previousDegree, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PreviousDegree => Property<double>(optional: true);

        /// <summary>Gets previousDirection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PreviousDirection => Property<string>(optional: true);

        /// <summary>Gets previousSelectionSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public EditCompleteEventArgsActionEventArgsPreviousSelectionSettings PreviousSelectionSettings => LiveObject<EditCompleteEventArgsActionEventArgsPreviousSelectionSettings>(optional: true);

        /// <summary>Gets previousShapeSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public EditCompleteEventArgsActionEventArgsPreviousShapeSettings PreviousShapeSettings => LiveObject<EditCompleteEventArgsActionEventArgsPreviousShapeSettings>(optional: true);

        /// <summary>Gets previousZoomFactor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PreviousZoomFactor => Property<double>(optional: true);

        /// <summary>Gets startPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public EditCompleteEventArgsActionEventArgsStartPoint StartPoint => LiveObject<EditCompleteEventArgsActionEventArgsStartPoint>(optional: true);

        /// <summary>Gets zoomPoint, which EJ2 passes here at run time (seen by the probe).</summary>
        public EditCompleteEventArgsActionEventArgsZoomPoint ZoomPoint => LiveObject<EditCompleteEventArgsActionEventArgsZoomPoint>(optional: true);

        /// <summary>Gets zoomTrigger, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ZoomTrigger => Property<string>(optional: true);
    }

    /// <summary>This interface is used to specify settings for image finetuning operations, including minimum and maximum values, as well as default values.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageFinetuneValue")]
    public sealed class ImageFinetuneValue : JsObject
    {
        /// <summary>Specifies the default value of finetune option.</summary>
        public Property<double?> DefaultValue => Property<double?>();

        /// <summary>Specifies the maximum value of finetune option.</summary>
        public Property<double?> Max => Property<double?>();

        /// <summary>Specifies the minimum value of finetune option.</summary>
        public Property<double?> Min => Property<double?>();
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "ItemModel")]
    public sealed class ItemModelObject : JsObject
    {
        /// <summary>Used to enable or disable the item.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the item that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the id for item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies separator between the items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies text for item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>Interface for a class FrameSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "FrameSettings")]
    public sealed class FrameSettings : JsObject
    {
        /// <summary>Specifies the radius value for line-type frame.</summary>
        public Property<double> BorderRadius => Property<double>();

        /// <summary>Specifies the color of a frame.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Specifies the type of line to be drawn for line-type frame.</summary>
        public Property<FusionImageEditorFrameLineStyle> FrameLineStyle => Property<FusionImageEditorFrameLineStyle>();

        /// <summary>Specifies the color of a frame.</summary>
        public Property<string> GradientColor => Property<string>();

        /// <summary>Specifies the inset value of a frame.</summary>
        public Property<double> Inset => Property<double>();

        /// <summary>Specifies the number of lines to be drawn for line-type frame.</summary>
        public Property<int> LineCount => Property<int>();

        /// <summary>Specifies the offset value of a frame.</summary>
        public Property<double> Offset => Property<double>();

        /// <summary>Specifies the size of a frame.</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Specifies the frame option such as None, Mat, Bevel, Line, Inset, and Hook.</summary>
        public Property<FusionImageEditorFrameType> Type => Property<FusionImageEditorFrameType>();
    }

    /// <summary>Interface for CropSelectionSettings in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "CropSelectionSettings")]
    public sealed class CropSelectionSettings : JsObject
    {
        /// <summary>Returns the height of the selection.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Returns the start x position of the selection.</summary>
        public Property<double> StartX => Property<double>();

        /// <summary>Returns the start y position of the selection.</summary>
        public Property<double> StartY => Property<double>();

        /// <summary>Returns the type of the selection.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Returns the width of the selection.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for ShapeSettings in the Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ShapeSettings")]
    public sealed class ShapeSettings : JsObject
    {
        /// <summary>Returns the head type of an arrow.</summary>
        public Property<FusionImageEditorArrowheadType> ArrowHead => Property<FusionImageEditorArrowheadType>(optional: true);

        /// <summary>Returns the tail type of an arrow.</summary>
        public Property<FusionImageEditorArrowheadType> ArrowTail => Property<FusionImageEditorArrowheadType>(optional: true);

        /// <summary>Returns the border radius of the rectangle annotation.</summary>
        public Property<double> BorderRadius => Property<double>(optional: true);

        /// <summary>Returns the font color of the text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Returns the degree of rotated shape.</summary>
        public Property<double> Degree => Property<double>(optional: true);

        /// <summary>Returns the end x position of line and arrow.</summary>
        public Property<double> EndX => Property<double>(optional: true);

        /// <summary>Returns the end y position of line and arrow.</summary>
        public Property<double> EndY => Property<double>(optional: true);

        /// <summary>Returns the fill color of the shape.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>Returns the font family of the text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Returns the font size of the text.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Returns the font style of the text.</summary>
        public Property<IReadOnlyList<string>> FontStyle => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Returns the height of the shape.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Returns the id of the shape.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Returns the order of the annotation in which it is placed on the image.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Returns the length of the line or arrow shape.</summary>
        public Property<int> Length => Property<int>(optional: true);

        /// <summary>Returns the opacity value of the shape.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Returns the points collection of freehand drawing and path annotation.</summary>
        public LiveObjects<Point> Points => LiveObjects<Point>(optional: true);

        /// <summary>Returns the radius of the ellipse shape.</summary>
        public Property<double> Radius => Property<double>(optional: true);

        /// <summary>Returns the width radius of the ellipse shape.</summary>
        public Property<double> RadiusX => Property<double>(optional: true);

        /// <summary>Returns the height radius of the ellipse shape.</summary>
        public Property<double> RadiusY => Property<double>(optional: true);

        /// <summary>Returns the start x position of the shape.</summary>
        public Property<double> StartX => Property<double>();

        /// <summary>Returns the start y position of the shape.</summary>
        public Property<double> StartY => Property<double>();

        /// <summary>Returns the stroke color of the shape.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>Returns the stroke width of the shape.</summary>
        public Property<double> StrokeWidth => Property<double>(optional: true);

        /// <summary>Returns the text content of the text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Returns the transform collection of the annotations.</summary>
        public LiveObjects<TransformationCollection> TransformCollection => LiveObjects<TransformationCollection>(optional: true);

        /// <summary>Returns the type of the shape.</summary>
        public Property<FusionImageEditorShapeType> Type => Property<FusionImageEditorShapeType>();

        /// <summary>Returns the width of the shape.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.EditCompleteEventArgs.actionEventArgs.currentSelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.EditCompleteEventArgs.actionEventArgs.currentSelectionSettings")]
    public sealed class EditCompleteEventArgsActionEventArgsCurrentSelectionSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.EditCompleteEventArgs.actionEventArgs.currentShapeSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.EditCompleteEventArgs.actionEventArgs.currentShapeSettings")]
    public sealed class EditCompleteEventArgsActionEventArgsCurrentShapeSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.EditCompleteEventArgs.actionEventArgs.endPoint.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.EditCompleteEventArgs.actionEventArgs.endPoint")]
    public sealed class EditCompleteEventArgsActionEventArgsEndPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.EditCompleteEventArgs.actionEventArgs.previousSelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.EditCompleteEventArgs.actionEventArgs.previousSelectionSettings")]
    public sealed class EditCompleteEventArgsActionEventArgsPreviousSelectionSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.EditCompleteEventArgs.actionEventArgs.previousShapeSettings.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.EditCompleteEventArgs.actionEventArgs.previousShapeSettings")]
    public sealed class EditCompleteEventArgsActionEventArgsPreviousShapeSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.EditCompleteEventArgs.actionEventArgs.startPoint.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.EditCompleteEventArgs.actionEventArgs.startPoint")]
    public sealed class EditCompleteEventArgsActionEventArgsStartPoint : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ImageEditor.EditCompleteEventArgs.actionEventArgs.zoomPoint.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "ImageEditor.EditCompleteEventArgs.actionEventArgs.zoomPoint")]
    public sealed class EditCompleteEventArgsActionEventArgsZoomPoint : JsObject
    {
    }

    /// <summary>The Interface which contains the tranformation collection of annotation in Image Editor.</summary>
    [Mirrors("@syncfusion/ej2-image-editor", "TransformationCollection")]
    public sealed class TransformationCollection : JsObject
    {
        /// <summary>Returns the transformed degree of annotation.</summary>
        public Property<double> Degree => Property<double>(optional: true);

        /// <summary>Returns the transformed flip state of annotation.</summary>
        public Property<FusionImageEditorDirection> Flip => Property<FusionImageEditorDirection>(optional: true);
    }
}

/// <summary>Interface for Dimension calculation in the imageEditor.</summary>
[Mirrors("@syncfusion/ej2-image-editor", "Dimension")]
public sealed class FusionImageEditorDimension
{
    /// <summary>Gets height of the image.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Gets width of the image.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }

    /// <summary>Gets x position from the canvas.</summary>
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>Gets y position from the canvas.</summary>
    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }
}

/// <summary>The Interface which contains the properties for loading an image into Image Editor.</summary>
[Mirrors("@syncfusion/ej2-image-editor", "ImageSettings")]
public sealed class FusionImageEditorImageSettings
{
    /// <summary>Specifies the background color of an image.</summary>
    [JsonPropertyName("backgroundColor")]
    public required string BackgroundColor { get; init; }

    /// <summary>Specifies the target height at which the image should be rendered on the canvas.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Indicates whether to maintain the original aspect ratio when scaling the image.</summary>
    [JsonPropertyName("isAspectRatio")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsAspectRatio { get; init; }

    /// <summary>Specifies the target width at which the image should be rendered on the canvas.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>The Interface which contains the properties for Point Object in the image editor.</summary>
[Mirrors("@syncfusion/ej2-image-editor", "Point")]
public sealed class FusionImageEditorPoint
{
    /// <summary>Returns the x position in the canvas.</summary>
    [JsonPropertyName("x")]
    public required double X { get; init; }

    /// <summary>Returns y position in the canvas.</summary>
    [JsonPropertyName("y")]
    public required double Y { get; init; }
}

/// <summary>Interface for RedactSettings in the Image Editor.</summary>
[Mirrors("@syncfusion/ej2-image-editor", "RedactSettings")]
public sealed class FusionImageEditorRedactSettings
{
    /// <summary>Returns the intensity of the blur effect used in blur-type redactions within the image editor.</summary>
    [JsonPropertyName("blurIntensity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlurIntensity { get; init; }

    /// <summary>Returns the height of the redaction.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Returns the type of the shape.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Returns the pixel size for the pixelate-type redaction within the image editor.</summary>
    [JsonPropertyName("pixelSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PixelSize { get; init; }

    /// <summary>Returns the start x position of the redaction.</summary>
    [JsonPropertyName("startX")]
    public required double StartX { get; init; }

    /// <summary>Returns the start y position of the redaction.</summary>
    [JsonPropertyName("startY")]
    public required double StartY { get; init; }

    /// <summary>Returns the id of the shape.</summary>
    [JsonPropertyName("type")]
    public required FusionImageEditorRedactType Type { get; init; }

    /// <summary>Returns the width of the redaction.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>Interface for ShapeSettings in the Image Editor.</summary>
[Mirrors("@syncfusion/ej2-image-editor", "ShapeSettings")]
public sealed class FusionImageEditorShapeSettings
{
    /// <summary>Returns the head type of an arrow.</summary>
    [JsonPropertyName("arrowHead")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionImageEditorArrowheadType? ArrowHead { get; init; }

    /// <summary>Returns the tail type of an arrow.</summary>
    [JsonPropertyName("arrowTail")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionImageEditorArrowheadType? ArrowTail { get; init; }

    /// <summary>Returns the border radius of the rectangle annotation.</summary>
    [JsonPropertyName("borderRadius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BorderRadius { get; init; }

    /// <summary>Returns the font color of the text.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Returns the degree of rotated shape.</summary>
    [JsonPropertyName("degree")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Degree { get; init; }

    /// <summary>Returns the end x position of line and arrow.</summary>
    [JsonPropertyName("endX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? EndX { get; init; }

    /// <summary>Returns the end y position of line and arrow.</summary>
    [JsonPropertyName("endY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? EndY { get; init; }

    /// <summary>Returns the fill color of the shape.</summary>
    [JsonPropertyName("fillColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FillColor { get; init; }

    /// <summary>Returns the font family of the text.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Returns the font size of the text.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Returns the font style of the text.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? FontStyle { get; init; }

    /// <summary>Returns the height of the shape.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Returns the id of the shape.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Returns the order of the annotation in which it is placed on the image.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>Returns the length of the line or arrow shape.</summary>
    [JsonPropertyName("length")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Length { get; init; }

    /// <summary>Returns the opacity value of the shape.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Returns the points collection of freehand drawing and path annotation.</summary>
    [JsonPropertyName("points")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionImageEditorPoint>? Points { get; init; }

    /// <summary>Returns the radius of the ellipse shape.</summary>
    [JsonPropertyName("radius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Radius { get; init; }

    /// <summary>Returns the width radius of the ellipse shape.</summary>
    [JsonPropertyName("radiusX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RadiusX { get; init; }

    /// <summary>Returns the height radius of the ellipse shape.</summary>
    [JsonPropertyName("radiusY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RadiusY { get; init; }

    /// <summary>Returns the start x position of the shape.</summary>
    [JsonPropertyName("startX")]
    public required double StartX { get; init; }

    /// <summary>Returns the start y position of the shape.</summary>
    [JsonPropertyName("startY")]
    public required double StartY { get; init; }

    /// <summary>Returns the stroke color of the shape.</summary>
    [JsonPropertyName("strokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeColor { get; init; }

    /// <summary>Returns the stroke width of the shape.</summary>
    [JsonPropertyName("strokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StrokeWidth { get; init; }

    /// <summary>Returns the text content of the text.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Returns the transform collection of the annotations.</summary>
    [JsonPropertyName("transformCollection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionImageEditorTransformationCollection>? TransformCollection { get; init; }

    /// <summary>Returns the type of the shape.</summary>
    [JsonPropertyName("type")]
    public required FusionImageEditorShapeType Type { get; init; }

    /// <summary>Returns the width of the shape.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>The Interface which contains the tranformation collection of annotation in Image Editor.</summary>
[Mirrors("@syncfusion/ej2-image-editor", "TransformationCollection")]
public sealed class FusionImageEditorTransformationCollection
{
    /// <summary>Returns the transformed degree of annotation.</summary>
    [JsonPropertyName("degree")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Degree { get; init; }

    /// <summary>Returns the transformed flip state of annotation.</summary>
    [JsonPropertyName("flip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionImageEditorDirection? Flip { get; init; }
}

/// <summary>Specifies the type of arrowhead should be drawn.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorArrowheadType>))]
public enum FusionImageEditorArrowheadType
{
    /// <summary>EJ2's Arrow.</summary>
    [JsonStringEnumMemberName("Arrow")]
    Arrow,

    /// <summary>EJ2's Bar.</summary>
    [JsonStringEnumMemberName("Bar")]
    Bar,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SolidArrow.</summary>
    [JsonStringEnumMemberName("SolidArrow")]
    SolidArrow,

    /// <summary>EJ2's SolidCircle.</summary>
    [JsonStringEnumMemberName("SolidCircle")]
    SolidCircle,

    /// <summary>EJ2's SolidSquare.</summary>
    [JsonStringEnumMemberName("SolidSquare")]
    SolidSquare,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,
}

/// <summary>An enumeration representing the direction of an image editor operation.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorDirection>))]
public enum FusionImageEditorDirection
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorDisplayMode>))]
public enum FusionImageEditorDisplayMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Overflow.</summary>
    [JsonStringEnumMemberName("Overflow")]
    Overflow,

    /// <summary>EJ2's Toolbar.</summary>
    [JsonStringEnumMemberName("Toolbar")]
    Toolbar,
}

/// <summary>An enum representing the file types supported by the image editor.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorFileType>))]
public enum FusionImageEditorFileType
{
    /// <summary>EJ2's Bmp.</summary>
    [JsonStringEnumMemberName("Bmp")]
    Bmp,

    /// <summary>EJ2's Jpeg.</summary>
    [JsonStringEnumMemberName("Jpeg")]
    Jpeg,

    /// <summary>EJ2's Png.</summary>
    [JsonStringEnumMemberName("Png")]
    Png,

    /// <summary>EJ2's Svg.</summary>
    [JsonStringEnumMemberName("Svg")]
    Svg,

    /// <summary>EJ2's WebP.</summary>
    [JsonStringEnumMemberName("WebP")]
    WebP,
}

/// <summary>An enumeration of available line options.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorFrameLineStyle>))]
public enum FusionImageEditorFrameLineStyle
{
    /// <summary>EJ2's Dashed.</summary>
    [JsonStringEnumMemberName("Dashed")]
    Dashed,

    /// <summary>EJ2's Dotted.</summary>
    [JsonStringEnumMemberName("Dotted")]
    Dotted,

    /// <summary>EJ2's Solid.</summary>
    [JsonStringEnumMemberName("Solid")]
    Solid,
}

/// <summary>An enumeration of available frame options.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorFrameType>))]
public enum FusionImageEditorFrameType
{
    /// <summary>EJ2's Bevel.</summary>
    [JsonStringEnumMemberName("Bevel")]
    Bevel,

    /// <summary>EJ2's Hook.</summary>
    [JsonStringEnumMemberName("Hook")]
    Hook,

    /// <summary>EJ2's Inset.</summary>
    [JsonStringEnumMemberName("Inset")]
    Inset,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's Mat.</summary>
    [JsonStringEnumMemberName("Mat")]
    Mat,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>An enumeration of available image filter options.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorImageFilterOption>))]
public enum FusionImageEditorImageFilterOption
{
    /// <summary>EJ2's Chrome.</summary>
    [JsonStringEnumMemberName("Chrome")]
    Chrome,

    /// <summary>EJ2's Cold.</summary>
    [JsonStringEnumMemberName("Cold")]
    Cold,

    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Grayscale.</summary>
    [JsonStringEnumMemberName("Grayscale")]
    Grayscale,

    /// <summary>EJ2's Invert.</summary>
    [JsonStringEnumMemberName("Invert")]
    Invert,

    /// <summary>EJ2's Sepia.</summary>
    [JsonStringEnumMemberName("Sepia")]
    Sepia,

    /// <summary>EJ2's Warm.</summary>
    [JsonStringEnumMemberName("Warm")]
    Warm,
}

/// <summary>An enumeration of available image finetune options.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorImageFinetuneOption>))]
public enum FusionImageEditorImageFinetuneOption
{
    /// <summary>EJ2's Blur.</summary>
    [JsonStringEnumMemberName("Blur")]
    Blur,

    /// <summary>EJ2's Brightness.</summary>
    [JsonStringEnumMemberName("Brightness")]
    Brightness,

    /// <summary>EJ2's Contrast.</summary>
    [JsonStringEnumMemberName("Contrast")]
    Contrast,

    /// <summary>EJ2's Exposure.</summary>
    [JsonStringEnumMemberName("Exposure")]
    Exposure,

    /// <summary>EJ2's Hue.</summary>
    [JsonStringEnumMemberName("Hue")]
    Hue,

    /// <summary>EJ2's Opacity.</summary>
    [JsonStringEnumMemberName("Opacity")]
    Opacity,

    /// <summary>EJ2's Saturation.</summary>
    [JsonStringEnumMemberName("Saturation")]
    Saturation,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorItemAlign>))]
public enum FusionImageEditorItemAlign
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorItemType>))]
public enum FusionImageEditorItemType
{
    /// <summary>EJ2's Button.</summary>
    [JsonStringEnumMemberName("Button")]
    Button,

    /// <summary>EJ2's Input.</summary>
    [JsonStringEnumMemberName("Input")]
    Input,

    /// <summary>EJ2's Separator.</summary>
    [JsonStringEnumMemberName("Separator")]
    Separator,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorOverflowOption>))]
public enum FusionImageEditorOverflowOption
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Show.</summary>
    [JsonStringEnumMemberName("Show")]
    Show,
}

/// <summary>An enumeration representing the type of redaction to be added in the image editor.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorRedactType>))]
public enum FusionImageEditorRedactType
{
    /// <summary>EJ2's Blur.</summary>
    [JsonStringEnumMemberName("Blur")]
    Blur,

    /// <summary>EJ2's Pixelate.</summary>
    [JsonStringEnumMemberName("Pixelate")]
    Pixelate,
}

/// <summary>An enumeration representing the type of shape to be added in the image editor.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorShapeType>))]
public enum FusionImageEditorShapeType
{
    /// <summary>EJ2's Arrow.</summary>
    [JsonStringEnumMemberName("Arrow")]
    Arrow,

    /// <summary>EJ2's Ellipse.</summary>
    [JsonStringEnumMemberName("Ellipse")]
    Ellipse,

    /// <summary>EJ2's FreehandDraw.</summary>
    [JsonStringEnumMemberName("FreehandDraw")]
    FreehandDraw,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's Path.</summary>
    [JsonStringEnumMemberName("Path")]
    Path,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,
}

/// <summary>An enum representing the available themes in the image editor.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionImageEditorTheme>))]
public enum FusionImageEditorTheme
{
    /// <summary>EJ2's Bootstrap.</summary>
    [JsonStringEnumMemberName("Bootstrap")]
    Bootstrap,

    /// <summary>EJ2's Bootstrap4.</summary>
    [JsonStringEnumMemberName("Bootstrap4")]
    Bootstrap4,

    /// <summary>EJ2's Bootstrap5.</summary>
    [JsonStringEnumMemberName("Bootstrap5")]
    Bootstrap5,

    /// <summary>EJ2's Bootstrap5Dark.</summary>
    [JsonStringEnumMemberName("Bootstrap5Dark")]
    Bootstrap5Dark,

    /// <summary>EJ2's BootstrapDark.</summary>
    [JsonStringEnumMemberName("BootstrapDark")]
    BootstrapDark,

    /// <summary>EJ2's Fabric.</summary>
    [JsonStringEnumMemberName("Fabric")]
    Fabric,

    /// <summary>EJ2's FabricDark.</summary>
    [JsonStringEnumMemberName("FabricDark")]
    FabricDark,

    /// <summary>EJ2's Fluent.</summary>
    [JsonStringEnumMemberName("Fluent")]
    Fluent,

    /// <summary>EJ2's Fluent2.</summary>
    [JsonStringEnumMemberName("Fluent2")]
    Fluent2,

    /// <summary>EJ2's Fluent2Dark.</summary>
    [JsonStringEnumMemberName("Fluent2Dark")]
    Fluent2Dark,

    /// <summary>EJ2's FluentDark.</summary>
    [JsonStringEnumMemberName("FluentDark")]
    FluentDark,

    /// <summary>EJ2's Highcontrast.</summary>
    [JsonStringEnumMemberName("Highcontrast")]
    Highcontrast,

    /// <summary>EJ2's Material.</summary>
    [JsonStringEnumMemberName("Material")]
    Material,

    /// <summary>EJ2's MaterialDark.</summary>
    [JsonStringEnumMemberName("MaterialDark")]
    MaterialDark,

    /// <summary>EJ2's Tailwind.</summary>
    [JsonStringEnumMemberName("Tailwind")]
    Tailwind,

    /// <summary>EJ2's Tailwind3.</summary>
    [JsonStringEnumMemberName("Tailwind3")]
    Tailwind3,

    /// <summary>EJ2's Tailwind3Dark.</summary>
    [JsonStringEnumMemberName("Tailwind3Dark")]
    Tailwind3Dark,

    /// <summary>EJ2's TailwindDark.</summary>
    [JsonStringEnumMemberName("TailwindDark")]
    TailwindDark,
}

/// <summary>An enumeration representing the different ways to trigger zooming in the image editor.</summary>
public enum FusionImageEditorZoomTrigger
{
    /// <summary>EJ2's 4.</summary>
    Commands = 4,

    /// <summary>EJ2's 1.</summary>
    MouseWheel = 1,

    /// <summary>EJ2's 2.</summary>
    Pinch = 2,

    /// <summary>EJ2's 8.</summary>
    Toolbar = 8,
}
