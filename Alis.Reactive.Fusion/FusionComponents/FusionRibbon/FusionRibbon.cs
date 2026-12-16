using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A ribbon: EJ2's Ribbon, tabs of grouped commands a person presses.
/// </summary>
[Mirrors("@syncfusion/ej2-ribbon", "Ribbon")]
public sealed class FusionRibbon : FusionComponent
{
    /// <summary>Specifies the active layout of the ribbon.</summary>
    public Property<FusionRibbonRibbonLayout> ActiveLayout => Property<FusionRibbonRibbonLayout>();

    /// <summary>adds the ribbon collection.</summary>
    public void AddCollection(Arg<string> groupId, Arg<FusionRibbonRibbonCollectionModel> collection, Arg<string> targetId, Arg<bool> isAfter) => Method([groupId, collection, targetId, isAfter]);

    /// <summary>adds the ribbon collection.</summary>
    public void AddCollection(Arg<string> groupId, Arg<FusionRibbonRibbonCollectionModel> collection, Arg<string> targetId) => Method([groupId, collection, targetId]);

    /// <summary>adds the ribbon collection.</summary>
    public void AddCollection(Arg<string> groupId, Arg<FusionRibbonRibbonCollectionModel> collection) => Method([groupId, collection]);

    /// <summary>Adds the ribbon group.</summary>
    public void AddGroup(Arg<string> tabId, Arg<FusionRibbonRibbonGroupModel> group, Arg<string> targetId, Arg<bool> isAfter) => Method([tabId, group, targetId, isAfter]);

    /// <summary>Adds the ribbon group.</summary>
    public void AddGroup(Arg<string> tabId, Arg<FusionRibbonRibbonGroupModel> group, Arg<string> targetId) => Method([tabId, group, targetId]);

    /// <summary>Adds the ribbon group.</summary>
    public void AddGroup(Arg<string> tabId, Arg<FusionRibbonRibbonGroupModel> group) => Method([tabId, group]);

    /// <summary>Adds ribbon item.</summary>
    public void AddItem(Arg<string> collectionId, TypedSource<RibbonItemModel> item, Arg<string> targetId, Arg<bool> isAfter) => Method([collectionId, (Arg<RibbonItemModel>)item, targetId, isAfter]);

    /// <summary>Adds ribbon item.</summary>
    public void AddItem(Arg<string> collectionId, TypedSource<RibbonItemModel> item, Arg<string> targetId) => Method([collectionId, (Arg<RibbonItemModel>)item, targetId]);

    /// <summary>Adds ribbon item.</summary>
    public void AddItem(Arg<string> collectionId, TypedSource<RibbonItemModel> item) => Method([collectionId, (Arg<RibbonItemModel>)item]);

    /// <summary>Adds the ribbon tab.</summary>
    public void AddTab(Arg<FusionRibbonRibbonTabModel> tab, Arg<string> targetId, Arg<bool> isAfter) => Method([tab, targetId, isAfter]);

    /// <summary>Adds the ribbon tab.</summary>
    public void AddTab(Arg<FusionRibbonRibbonTabModel> tab, Arg<string> targetId) => Method([tab, targetId]);

    /// <summary>Adds the ribbon tab.</summary>
    public void AddTab(Arg<FusionRibbonRibbonTabModel> tab) => Method([tab]);

    /// <summary>Defines the properties of ribbon backstage.</summary>
    public BackStageMenuModel BackStageMenu => LiveObject<BackStageMenuModel>();

    /// <summary>Defines the properties of ribbon contextual tab.</summary>
    public LiveObjects<RibbonContextualTabSettingsModel> ContextualTabs => LiveObjects<RibbonContextualTabSettingsModel>();

    /// <summary>Defines one or more CSS classes to customize the appearance of ribbon.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Disables a specific group within a ribbon tab.</summary>
    public void DisableGroup(Arg<string> groupID) => Method([groupID]);

    /// <summary>Disables ribbon item.</summary>
    public void DisableItem(Arg<string> itemId) => Method([itemId]);

    /// <summary>Disables a specific tab in the ribbon.</summary>
    public void DisableTab(Arg<string> tabId) => Method([tabId]);

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enables a specific group within a ribbon tab.</summary>
    public void EnableGroup(Arg<string> groupID) => Method([groupID]);

    /// <summary>Enables ribbon item.</summary>
    public void EnableItem(Arg<string> itemId) => Method([itemId]);

    /// <summary>Defines whether to enable the key tip or not.</summary>
    public Property<bool> EnableKeyTips => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables a specific tab in the ribbon.</summary>
    public void EnableTab(Arg<string> tabId) => Method([tabId]);

    /// <summary>Defines the properties of ribbon file menu.</summary>
    public FileMenuSettingsModel FileMenu => LiveObject<FileMenuSettingsModel>();

    /// <summary>Gets the Ribbon item model associated with the specified item ID.</summary>
    public RibbonItemModel GetItem(Arg<string> itemId) => ReturnedObject<RibbonItemModel>([itemId]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the template content for the help pane of ribbon.</summary>
    public WriteOnly<string> HelpPaneTemplate => WriteOnly<string>();

    /// <summary>Specifies the template content for the help pane of ribbon. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<HelpPaneTemplateArgs, string> HelpPaneTemplateCallback => Callback<HelpPaneTemplateArgs, string>(name: "helpPaneTemplate");

    /// <summary>Hides a specific group within a ribbon tab.</summary>
    public void HideGroup(Arg<string> groupID) => Method([groupID]);

    /// <summary>Hides a specific ribbon item.</summary>
    public void HideItem(Arg<string> itemId) => Method([itemId]);

    /// <summary>Defines whether to show the layout switcher button or not.</summary>
    public Property<bool> HideLayoutSwitcher => Property<bool>();

    /// <summary>Hides a specific tab in the ribbon.</summary>
    public void HideTab(Arg<string> tabId, Arg<bool> isContextual) => Method([tabId, isContextual]);

    /// <summary>Hides a specific tab in the ribbon.</summary>
    public void HideTab(Arg<string> tabId) => Method([tabId]);

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies whether the ribbon is minimized or not.</summary>
    public Property<bool> IsMinimized => Property<bool>();

    /// <summary>Event triggers when the launcher icon of the group is clicked.</summary>
    public Event<LauncherClickEventArgs> LauncherIconClick => Event<LauncherClickEventArgs>();

    /// <summary>Defines the icon CSS for the launcher icon button in group header.</summary>
    public Property<string> LauncherIconCss => Property<string>();

    /// <summary>Defines the key tip text for the layoutSwitcher icon.</summary>
    public Property<string> LayoutSwitcherKeyTip => Property<string>();

    /// <summary>Provides the localization value for the controls present in ribbon items.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Event triggers when the overflow popup closes.</summary>
    public Event<OverflowPopupEventArgs> OverflowPopupClose => Event<OverflowPopupEventArgs>();

    /// <summary>Event triggers when the overflow popup opens.</summary>
    public Event<OverflowPopupEventArgs> OverflowPopupOpen => Event<OverflowPopupEventArgs>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Refreshes the layout.</summary>
    public void RefreshLayout() => Method();

    /// <summary>Removes the ribbon collection.</summary>
    public void RemoveCollection(Arg<string> collectionId) => Method([collectionId]);

    /// <summary>Removes the ribbon group.</summary>
    public void RemoveGroup(Arg<string> groupId) => Method([groupId]);

    /// <summary>Removes ribbon item.</summary>
    public void RemoveItem(Arg<string> itemId) => Method([itemId]);

    /// <summary>Removes the ribbon tab.</summary>
    public void RemoveTab(Arg<string> tabId) => Method([tabId]);

    /// <summary>The ribbonBackstageModule is used to create and manipulate the ribbon backstage.</summary>
    public RibbonBackstage RibbonBackstageModule => LiveObject<RibbonBackstage>();

    /// <summary>The ribbonButtonModule is used to create and manipulate buttons in ribbon item.</summary>
    public RibbonButton RibbonButtonModule => LiveObject<RibbonButton>();

    /// <summary>The ribbonCheckBoxModule is used to create and manipulate checkbox in ribbon item.</summary>
    public RibbonCheckBox RibbonCheckBoxModule => LiveObject<RibbonCheckBox>();

    /// <summary>Event triggers before collapsing the ribbon.</summary>
    public Event<ExpandCollapseEventArgs> RibbonCollapsing => Event<ExpandCollapseEventArgs>();

    /// <summary>The ribbonColorPickerModule is used to create and manipulate color picker in ribbon item.</summary>
    public RibbonColorPicker RibbonColorPickerModule => LiveObject<RibbonColorPicker>();

    /// <summary>The ribbonComboBoxModule is used to create and manipulate combobox in ribbon item.</summary>
    public RibbonComboBox RibbonComboBoxModule => LiveObject<RibbonComboBox>();

    /// <summary>The ribbonContextualTabModule is used to create and manipulate group button in ribbon item.</summary>
    public RibbonContextualTab RibbonContextualTabModule => LiveObject<RibbonContextualTab>();

    /// <summary>The ribbonDropDownModule is used to create and manipulate dropdown buttons in ribbon item.</summary>
    public RibbonDropDown RibbonDropDownModule => LiveObject<RibbonDropDown>();

    /// <summary>Event triggers before expanding the ribbon.</summary>
    public Event<ExpandCollapseEventArgs> RibbonExpanding => Event<ExpandCollapseEventArgs>();

    /// <summary>The ribbonFileMenuModule is used to create and manipulate the ribbon file menu.</summary>
    public RibbonFileMenu RibbonFileMenuModule => LiveObject<RibbonFileMenu>();

    /// <summary>The ribbonGalleryModule is used to create and manipulate gallery in ribbon item.</summary>
    public RibbonGallery RibbonGalleryModule => LiveObject<RibbonGallery>();

    /// <summary>The ribbonGroupButtonModule is used to create and manipulate group button in ribbon item.</summary>
    public RibbonGroupButton RibbonGroupButtonModule => LiveObject<RibbonGroupButton>();

    /// <summary>The ribbonKeytipModule is used to create and manipulate the ribbon keytip.</summary>
    public RibbonKeyTip RibbonKeyTipModule => LiveObject<RibbonKeyTip>();

    /// <summary>Event triggers when the ribbon layout is switched.</summary>
    public Event<LayoutSwitchedEventArgs> RibbonLayoutSwitched => Event<LayoutSwitchedEventArgs>();

    /// <summary>The ribbonSplitButtonModule is used to create and manipulate split buttons in ribbon item.</summary>
    public RibbonSplitButton RibbonSplitButtonModule => LiveObject<RibbonSplitButton>();

    /// <summary>Selects the tab.</summary>
    public void SelectTab(Arg<string> tabId) => Method([tabId]);

    /// <summary>Specifies the index of the current active tab.</summary>
    public Property<double> SelectedTab => Property<double>();

    /// <summary>Shows a specific group within a ribbon tab.</summary>
    public void ShowGroup(Arg<string> groupID) => Method([groupID]);

    /// <summary>Shows a specific ribbon item.</summary>
    public void ShowItem(Arg<string> itemId) => Method([itemId]);

    /// <summary>Shows a specific tab in the ribbon.</summary>
    public void ShowTab(Arg<string> tabId, Arg<bool> isContextual) => Method([tabId, isContextual]);

    /// <summary>Shows a specific tab in the ribbon.</summary>
    public void ShowTab(Arg<string> tabId) => Method([tabId]);

    /// <summary>Specifies the animation configuration settings for showing the content of the Ribbon Tab.</summary>
    public TabAnimationSettingsModel TabAnimation => LiveObject<TabAnimationSettingsModel>();

    /// <summary>Event triggers after selecting the tab item.</summary>
    public Event<TabSelectedEventArgs> TabSelected => Event<TabSelectedEventArgs>();

    /// <summary>Event triggers before selecting the tab item.</summary>
    public Event<TabSelectingEventArgs> TabSelecting => Event<TabSelectingEventArgs>();

    /// <summary>Defines the list of ribbon tabs.</summary>
    public LiveObjects<RibbonTabModel> Tabs => LiveObjects<RibbonTabModel>();

    /// <summary>collection - Gets the ribbon collection to be updated.</summary>
    public void UpdateCollection(Arg<FusionRibbonRibbonCollectionModel> collection) => Method([collection]);

    /// <summary>group - Gets the ribbon group to be updated.</summary>
    public void UpdateGroup(Arg<FusionRibbonRibbonGroupModel> group) => Method([group]);

    /// <summary>item - Gets the ribbon item to be updated.</summary>
    public void UpdateItem(TypedSource<RibbonItemModel> item) => Method([(Arg<RibbonItemModel>)item]);

    /// <summary>tab - Gets the ribbon tab to be updated.</summary>
    public void UpdateTab(Arg<FusionRibbonRibbonTabModel> tab) => Method([tab]);

    /// <summary>Specifies the width of the ribbon.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the ribbon.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Interface for a class RibbonItem.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonItemModel")]
    public sealed class RibbonItemModel : JsObject
    {
        /// <summary>Defines the active size of the ribbon item.</summary>
        public Property<FusionRibbonRibbonItemSize> ActiveSize => Property<FusionRibbonRibbonItemSize>(optional: true);

        /// <summary>Defines the sizes that are allowed for the ribbon item on ribbon resize.</summary>
        public Property<FusionRibbonRibbonItemSize?> AllowedSizes => Property<FusionRibbonRibbonItemSize?>(optional: true);

        /// <summary>Defines the settings for the ribbon button.</summary>
        public RibbonButtonSettingsModel ButtonSettings => LiveObject<RibbonButtonSettingsModel>(optional: true);

        /// <summary>Defines the settings for the ribbon checkbox.</summary>
        public RibbonCheckBoxSettingsModel CheckBoxSettings => LiveObject<RibbonCheckBoxSettingsModel>(optional: true);

        /// <summary>Defines the settings for the ribbon color picker.</summary>
        public RibbonColorPickerSettingsModel ColorPickerSettings => LiveObject<RibbonColorPickerSettingsModel>(optional: true);

        /// <summary>Defines the settings for the ribbon combobox.</summary>
        public RibbonComboBoxSettingsModel ComboBoxSettings => LiveObject<RibbonComboBoxSettingsModel>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of item.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether the item is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines the display options for the ribbon item.</summary>
        public Property<FusionRibbonDisplayMode> DisplayOptions => Property<FusionRibbonDisplayMode>(optional: true);

        /// <summary>Defines the settings for the ribbon dropdown button.</summary>
        public RibbonDropDownSettingsModel DropDownSettings => LiveObject<RibbonDropDownSettingsModel>(optional: true);

        /// <summary>Defines the properties of the gallery view in Ribbon.</summary>
        public RibbonGallerySettingsModel GallerySettings => LiveObject<RibbonGallerySettingsModel>(optional: true);

        /// <summary>Defines the properties for group button in Ribbon.</summary>
        public RibbonGroupButtonSettingsModel GroupButtonSettings => LiveObject<RibbonGroupButtonSettingsModel>(optional: true);

        /// <summary>Defines a unique identifier for the item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the template content for the ribbon item.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the key tip text to be accessed for specified Ribbon item.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Defines the settings for the tooltip of the item.</summary>
        public RibbonTooltipModel RibbonTooltipSettings => LiveObject<RibbonTooltipModel>(optional: true);

        /// <summary>Defines the settings for the ribbon split button.</summary>
        public RibbonSplitButtonSettingsModel SplitButtonSettings => LiveObject<RibbonSplitButtonSettingsModel>(optional: true);

        /// <summary>Defines the type of control to be added as the Ribbon Item.</summary>
        public Property<FusionRibbonRibbonItemType> Type => Property<FusionRibbonRibbonItemType>(optional: true);

        /// <summary>Defines the settings for the ribbon button.</summary>
        public ReadOnly<RibbonButtonSettingsModel?> ButtonSettingsSource => ReadOnly<RibbonButtonSettingsModel?>(name: "buttonSettings", optional: true);

        /// <summary>Defines the settings for the ribbon checkbox.</summary>
        public ReadOnly<RibbonCheckBoxSettingsModel?> CheckBoxSettingsSource => ReadOnly<RibbonCheckBoxSettingsModel?>(name: "checkBoxSettings", optional: true);

        /// <summary>Defines the settings for the ribbon color picker.</summary>
        public ReadOnly<RibbonColorPickerSettingsModel?> ColorPickerSettingsSource => ReadOnly<RibbonColorPickerSettingsModel?>(name: "colorPickerSettings", optional: true);

        /// <summary>Defines the settings for the ribbon combobox.</summary>
        public ReadOnly<RibbonComboBoxSettingsModel?> ComboBoxSettingsSource => ReadOnly<RibbonComboBoxSettingsModel?>(name: "comboBoxSettings", optional: true);

        /// <summary>Defines the settings for the ribbon dropdown button.</summary>
        public ReadOnly<RibbonDropDownSettingsModel?> DropDownSettingsSource => ReadOnly<RibbonDropDownSettingsModel?>(name: "dropDownSettings", optional: true);

        /// <summary>Defines the settings for the ribbon split button.</summary>
        public ReadOnly<RibbonSplitButtonSettingsModel?> SplitButtonSettingsSource => ReadOnly<RibbonSplitButtonSettingsModel?>(name: "splitButtonSettings", optional: true);
    }

    /// <summary>Interface for a class BackStageMenu.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "BackStageMenuModel")]
    public sealed class BackStageMenuModel : JsObject
    {
        /// <summary>Defines the properties of ribbon backstage back button.</summary>
        public BackstageBackButtonModel BackButton => LiveObject<BackstageBackButtonModel>(optional: true);

        /// <summary>Defines the height of the backstage menu.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>Defines the properties of ribbon backstage back button.</summary>
        public LiveObjects<BackstageItemModel> Items => LiveObjects<BackstageItemModel>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Specifies the tooltip settings for the file menu button.</summary>
        public RibbonTooltipModel RibbonTooltipSettings => LiveObject<RibbonTooltipModel>(optional: true);

        /// <summary>Defines the selector that points to the element in which backstage will be positioned.</summary>
        public Property<string?> Target => Property<string?>(optional: true);

        /// <summary>Defines the selector that points to the element in which backstage will be positioned.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true, nullable: true);

        /// <summary>Defines the template for Backstage content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the text content of backstage menu button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines whether to show the backstage menu button.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the width of the backstage menu.</summary>
        public Property<string> Width => Property<string>(optional: true);

        /// <summary>Defines the selector that points to the element in which backstage will be positioned.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class RibbonContextualTabSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonContextualTabSettingsModel")]
    public sealed class RibbonContextualTabSettingsModel : JsObject
    {
        /// <summary>Specifies whether the contextual tab is selected.</summary>
        public Property<bool> IsSelected => Property<bool>(optional: true);

        /// <summary>Defines the tab groups to be rendered in ribbon.</summary>
        public LiveObjects<RibbonTabModel> Tabs => LiveObjects<RibbonTabModel>(optional: true);

        /// <summary>Specifies whether the contextual tab is visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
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

    /// <summary>Interface for a class FileMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "FileMenuSettingsModel")]
    public sealed class FileMenuSettingsModel : JsObject
    {
        /// <summary>Specifies the animation settings for the sub menu open/close.</summary>
        public MenuAnimationSettingsModel AnimationSettings => LiveObject<MenuAnimationSettingsModel>(optional: true);

        /// <summary>Specifies the template for file menu item.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Defines the list of menu items for the file menu.</summary>
        public LiveObjects<MenuItemModel> MenuItems => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Specifies the custom content for the file menu popup.</summary>
        public Property<string> PopupTemplate => Property<string>(optional: true);

        /// <summary>Specifies the custom content for the file menu popup.</summary>
        public HTMLElement PopupTemplateElement => LiveObject<HTMLElement>(name: "popupTemplate", optional: true);

        /// <summary>Specifies the tooltip settings for the file menu button.</summary>
        public RibbonTooltipModel RibbonTooltipSettings => LiveObject<RibbonTooltipModel>(optional: true);

        /// <summary>Specifies whether to show the sub menu or not on click.</summary>
        public Property<bool> ShowItemOnClick => Property<bool>(optional: true);

        /// <summary>Defines the text content of file menu button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines whether to show the file menu button.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the custom content for the file menu popup.</summary>
        public ReadOnly<HTMLElement?> PopupTemplateElementSource => ReadOnly<HTMLElement?>(name: "popupTemplate", optional: true);
    }

    /// <summary>What EJ2 passes or holds as Ribbon.helpPaneTemplate.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "Ribbon.helpPaneTemplate")]
    public sealed class HelpPaneTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>Event Triggers when the launcher icon is clicked.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "LauncherClickEventArgs")]
    public sealed class LauncherClickEventArgs : JsObject
    {
        /// <summary>Provides the ID of the group in which the launcher icon is present.</summary>
        public Property<string> GroupId => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Triggers before open / close of overflow popup menu.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "OverflowPopupEventArgs")]
    public sealed class OverflowPopupEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the overflow popup open or close.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Provides the HTML element of the overflow popup.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Defines the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Provides the HTML element of the overflow popup.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonBackstage")]
    public sealed class RibbonBackstage : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Hides the backstage dynamically.</summary>
        public void HideBackstage() => Method();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Remove items from Backstage Menu.</summary>
        public void RemoveBackstageItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>Remove items from Backstage Menu.</summary>
        public void RemoveBackstageItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Renders the backstage dynamically.</summary>
        public void ShowBackstage() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonButton")]
    public sealed class RibbonButton : JsObject
    {
        /// <summary>Triggers the click action on the button.</summary>
        public void Click(Arg<string> controlId) => Method([controlId]);

        /// <summary>Updates the button properties.</summary>
        public void UpdateButton(TypedSource<RibbonButtonSettingsModel> prop, Arg<string> id) => Method([(Arg<RibbonButtonSettingsModel>)prop, id]);
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonCheckBox")]
    public sealed class RibbonCheckBox : JsObject
    {
        /// <summary>Triggers the click action on the Checkbox.</summary>
        public void Click(Arg<string> controlId) => Method([controlId]);

        /// <summary>Updates the checkbox.</summary>
        public void UpdateCheckBox(TypedSource<RibbonCheckBoxSettingsModel> prop, Arg<string> id) => Method([(Arg<RibbonCheckBoxSettingsModel>)prop, id]);
    }

    /// <summary>Event triggers before expanding and before collapsing the ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "ExpandCollapseEventArgs")]
    public sealed class ExpandCollapseEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the event or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonColorPicker")]
    public sealed class RibbonColorPicker : JsObject
    {
        /// <summary>Gets color value in specified type.</summary>
        public MethodResult<string> GetValue(Arg<string> controlId, Arg<string> value, Arg<string> type) => Method<string>([controlId, value, type]);

        /// <summary>Gets color value in specified type.</summary>
        public MethodResult<string> GetValue(Arg<string> controlId, Arg<string> value) => Method<string>([controlId, value]);

        /// <summary>Gets color value in specified type.</summary>
        public MethodResult<string> GetValue(Arg<string> controlId) => Method<string>([controlId]);

        /// <summary>To show/hide ColorPicker popup based on current state of the SplitButton.</summary>
        public void Toggle(Arg<string> controlId) => Method([controlId]);

        /// <summary>Updates the colorpicker properties.</summary>
        public void UpdateColorPicker(TypedSource<RibbonColorPickerSettingsModel> prop, Arg<string> id) => Method([(Arg<RibbonColorPickerSettingsModel>)prop, id]);
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonComboBox")]
    public sealed class RibbonComboBox : JsObject
    {
        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<bool>> dataSource, TypedSource<Query?> query, Arg<FusionRibbonFieldSettingsModel> fields) => Method([controlId, dataSource, (Arg<Query?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<double>> dataSource, TypedSource<Query?> query, Arg<FusionRibbonFieldSettingsModel> fields) => Method([controlId, dataSource, (Arg<Query?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<string>> dataSource, TypedSource<Query?> query, Arg<FusionRibbonFieldSettingsModel> fields) => Method([controlId, dataSource, (Arg<Query?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter<TRow>(Arg<string> controlId, Arg<IReadOnlyList<TRow>> dataSource, TypedSource<Query?> query, Arg<FusionRibbonFieldSettingsModel> fields) => Method([controlId, dataSource, (Arg<Query?>)query, fields]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<bool>> dataSource, TypedSource<Query?> query) => Method([controlId, dataSource, (Arg<Query?>)query]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<double>> dataSource, TypedSource<Query?> query) => Method([controlId, dataSource, (Arg<Query?>)query]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<string>> dataSource, TypedSource<Query?> query) => Method([controlId, dataSource, (Arg<Query?>)query]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter<TRow>(Arg<string> controlId, Arg<IReadOnlyList<TRow>> dataSource, TypedSource<Query?> query) => Method([controlId, dataSource, (Arg<Query?>)query]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<bool>> dataSource) => Method([controlId, dataSource]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<double>> dataSource) => Method([controlId, dataSource]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter(Arg<string> controlId, Arg<IReadOnlyList<string>> dataSource) => Method([controlId, dataSource]);

        /// <summary>To filter the data from given data source by using query.</summary>
        public void Filter<TRow>(Arg<string> controlId, Arg<IReadOnlyList<TRow>> dataSource) => Method([controlId, dataSource]);

        /// <summary>To open/close DropDownButton popup based on current state of the combobox.</summary>
        public void HidePopup(Arg<string> controlId) => Method([controlId]);

        /// <summary>To open/close DropDownButton popup based on current state of the combobox.</summary>
        public void ShowPopup(Arg<string> controlId) => Method([controlId]);

        /// <summary>Updates the combobox properties.</summary>
        public void UpdateComboBox(TypedSource<RibbonComboBoxSettingsModel> prop, Arg<string> id) => Method([(Arg<RibbonComboBoxSettingsModel>)prop, id]);
    }

    /// <summary>Defines the ribbon contextual tab.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonContextualTab")]
    public sealed class RibbonContextualTab : JsObject
    {
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonDropDown")]
    public sealed class RibbonDropDown : JsObject
    {
        /// <summary>Adds a new item to the menu.</summary>
        public void AddItems(Arg<string> controlId, Arg<IReadOnlyList<FusionRibbonItemModel>> Items, Arg<string> text) => Method([controlId, Items, text]);

        /// <summary>Adds a new item to the menu.</summary>
        public void AddItems(Arg<string> controlId, Arg<IReadOnlyList<FusionRibbonItemModel>> Items) => Method([controlId, Items]);

        /// <summary>Removes the items from the menu.</summary>
        public void RemoveItems(Arg<string> controlId, Arg<IReadOnlyList<string>> Items, Arg<bool> isUniqueId) => Method([controlId, Items, isUniqueId]);

        /// <summary>Removes the items from the menu.</summary>
        public void RemoveItems(Arg<string> controlId, Arg<IReadOnlyList<string>> Items) => Method([controlId, Items]);

        /// <summary>To open/close DropDownButton popup based on current state of the DropDownButton.</summary>
        public void Toggle(Arg<string> controlId) => Method([controlId]);

        /// <summary>Updates the dropdown.</summary>
        public void UpdateDropDown(TypedSource<RibbonDropDownSettingsModel> prop, Arg<string> id) => Method([(Arg<RibbonDropDownSettingsModel>)prop, id]);
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonFileMenu")]
    public sealed class RibbonFileMenu : JsObject
    {
        /// <summary>Add items to FileMenu.</summary>
        public void AddItems(Arg<IReadOnlyList<FusionRibbonMenuItemModel>> items, Arg<string> target, Arg<bool> isAfter, Arg<bool> isUniqueId) => Method([items, target, isAfter, isUniqueId]);

        /// <summary>Add items to FileMenu.</summary>
        public void AddItems(Arg<IReadOnlyList<FusionRibbonMenuItemModel>> items, Arg<string> target, Arg<bool> isAfter) => Method([items, target, isAfter]);

        /// <summary>Disable items in FileMenu.</summary>
        public void DisableItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>Disable items in FileMenu.</summary>
        public void DisableItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Enable items in FileMenu.</summary>
        public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>Enable items in FileMenu.</summary>
        public void EnableItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Remove items from FileMenu.</summary>
        public void RemoveItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>Remove items from FileMenu.</summary>
        public void RemoveItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Update items in FileMenu.</summary>
        public void SetItem(TypedSource<MenuItem> item, Arg<string> id, Arg<bool> isUniqueId) => Method([(Arg<MenuItem>)item, id, isUniqueId]);

        /// <summary>Update items in FileMenu.</summary>
        public void SetItem(TypedSource<MenuItem> item, Arg<string> id) => Method([(Arg<MenuItem>)item, id]);

        /// <summary>Update items in FileMenu.</summary>
        public void SetItem(TypedSource<MenuItem> item) => Method([(Arg<MenuItem>)item]);
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGallery")]
    public sealed class RibbonGallery : JsObject
    {
        /// <summary>Hides a specific gallery popup in the ribbon.</summary>
        public void HideGalleryPopup(Arg<string> id) => Method([id]);

        /// <summary>Shows a specific gallery popup in the ribbon.</summary>
        public void ShowGalleryPopup(Arg<string> id) => Method([id]);
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupButton")]
    public sealed class RibbonGroupButton : JsObject
    {
    }

    /// <summary>Defines the keytip of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonKeyTip")]
    public sealed class RibbonKeyTip : JsObject
    {
        /// <summary>Hides the Keytip dynamically.</summary>
        public void HideKeyTips() => Method();

        /// <summary>Shows the Keytip dynamically.</summary>
        public void ShowKeyTips(Arg<string> keyAction) => Method([keyAction]);

        /// <summary>Shows the Keytip dynamically.</summary>
        public void ShowKeyTips() => Method();
    }

    /// <summary>Event triggers when the ribbon layout is switched.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "LayoutSwitchedEventArgs")]
    public sealed class LayoutSwitchedEventArgs : JsObject
    {
        /// <summary>Specifies the active layout of the ribbon.</summary>
        public Property<string> ActiveLayout => Property<string>();

        /// <summary>Provides the actual native event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Defines the items of Ribbon.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonSplitButton")]
    public sealed class RibbonSplitButton : JsObject
    {
        /// <summary>Adds a new item to the menu.</summary>
        public void AddItems(Arg<string> controlId, Arg<IReadOnlyList<FusionRibbonItemModel>> Items, Arg<string> text) => Method([controlId, Items, text]);

        /// <summary>Adds a new item to the menu.</summary>
        public void AddItems(Arg<string> controlId, Arg<IReadOnlyList<FusionRibbonItemModel>> Items) => Method([controlId, Items]);

        /// <summary>Removes the items from the menu.</summary>
        public void RemoveItems(Arg<string> controlId, Arg<IReadOnlyList<string>> Items, Arg<bool> isUniqueId) => Method([controlId, Items, isUniqueId]);

        /// <summary>Removes the items from the menu.</summary>
        public void RemoveItems(Arg<string> controlId, Arg<IReadOnlyList<string>> Items) => Method([controlId, Items]);

        /// <summary>To open/close SplitButton popup based on current state of the SplitButton.</summary>
        public void Toggle(Arg<string> controlId) => Method([controlId]);

        /// <summary>Updates the splitbutton.</summary>
        public void UpdateSplitButton(TypedSource<RibbonSplitButtonSettingsModel> prop, Arg<string> id) => Method([(Arg<RibbonSplitButtonSettingsModel>)prop, id]);
    }

    /// <summary>Interface for a class TabAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TabAnimationSettingsModel")]
    public sealed class TabAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the animation to appear while moving to next Tab content.</summary>
        public TabActionSettingsModel Next => LiveObject<TabActionSettingsModel>(optional: true);

        /// <summary>Specifies the animation to appear while moving to previous Tab content.</summary>
        public TabActionSettingsModel Previous => LiveObject<TabActionSettingsModel>(optional: true);
    }

    /// <summary>Event triggers after selecting the tab item.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "TabSelectedEventArgs")]
    public sealed class TabSelectedEventArgs : JsObject
    {
        /// <summary>Defines whether the tab is a contextual tab.</summary>
        public Property<bool> IsContextual => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the index of the previously selected tab.</summary>
        public Property<int> PreviousIndex => Property<int>();

        /// <summary>Defines the index of the selected tab.</summary>
        public Property<int> SelectedIndex => Property<int>();
    }

    /// <summary>Event triggers before selecting the tab item.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "TabSelectingEventArgs")]
    public sealed class TabSelectingEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the event or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines whether the tab is a contextual tab.</summary>
        public Property<bool> IsContextual => Property<bool>();

        /// <summary>Specifies whether the event is triggered via user interaction or programmatic way.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the index of the previously selected tab.</summary>
        public Property<int> PreviousIndex => Property<int>();

        /// <summary>Defines the index of the selected tab.</summary>
        public Property<int> SelectedIndex => Property<int>();
    }

    /// <summary>Interface for a class RibbonTab.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonTabModel")]
    public sealed class RibbonTabModel : JsObject
    {
        /// <summary>Defines one or more CSS classes to customize the appearance of tab.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines the list of ribbon groups.</summary>
        public LiveObjects<RibbonGroupModel> Groups => LiveObjects<RibbonGroupModel>(optional: true);

        /// <summary>Defines the content of tab header.</summary>
        public Property<string> Header => Property<string>(optional: true);

        /// <summary>Defines a unique identifier for the tab.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonButtonSettingsModel")]
    public sealed class RibbonButtonSettingsModel : JsObject
    {
        /// <summary>Defines the content for the button.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of button.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the button.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines whether the button is primary button or not.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Defines whether the button is toggle button or not.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class RibbonCheckBoxSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonCheckBoxSettingsModel")]
    public sealed class RibbonCheckBoxSettingsModel : JsObject
    {
        /// <summary>Defines the whether the checkbox is checked or not.</summary>
        public Property<bool> Checked => Property<bool>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of checkbox.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the checkbox.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the label for the checkbox.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Defines whether the label is position After or Before the checkbox.</summary>
        public Property<FusionRibbonLabelPosition> LabelPosition => Property<FusionRibbonLabelPosition>(optional: true);
    }

    /// <summary>Interface for a class RibbonColorPickerSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonColorPickerSettingsModel")]
    public sealed class RibbonColorPickerSettingsModel : JsObject
    {
        /// <summary>Defines the number of columns to be rendered in the color picker palette.</summary>
        public Property<double> Columns => Property<double>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of the color picker.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether to enable the opacity option in the color picker.</summary>
        public Property<bool> EnableOpacity => Property<bool>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the color picker.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Specifies the label text for the overflow item.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Defines the rendering mode of the color picker.</summary>
        public Property<FusionRibbonColorPickerMode> Mode => Property<FusionRibbonColorPickerMode>(optional: true);

        /// <summary>Defines whether to show / hide the mode switcher button in the color picker.</summary>
        public Property<bool> ModeSwitcher => Property<bool>(optional: true);

        /// <summary>Defines whether to enable / disable the palette section in the color picker.</summary>
        public Property<bool> NoColor => Property<bool>(optional: true);

        /// <summary>Defines whether to show / hide the control buttons (apply / cancel) in the color picker.</summary>
        public Property<bool> ShowButtons => Property<bool>(optional: true);

        /// <summary>Specifies the value of the color picker.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonComboBoxSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonComboBoxSettingsModel")]
    public sealed class RibbonComboBoxSettingsModel : JsObject
    {
        /// <summary>Specifies whether to show the filter bar (search box) of the combobox.</summary>
        public Property<bool> AllowFiltering => Property<bool>(optional: true);

        /// <summary>Specifies whether to suggest a first matched item in input when searching.</summary>
        public Property<bool> Autofill => Property<bool>(optional: true);

        /// <summary>Defines the CSS class to customize the appearance of the combobox.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines the list of items to shown in the combobox.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies the mapping for the columns of the data table bind to the combobox.</summary>
        public FieldSettingsModel Fields => LiveObject<FieldSettingsModel>(optional: true);

        /// <summary>Specifies filter type to be considered on search action.</summary>
        public Property<FusionRibbonFilterType> FilterType => Property<FusionRibbonFilterType>(optional: true);

        /// <summary>Specifies the template content for the footer container of the popup list.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the template content for the group headers present in the popup list.</summary>
        public WriteOnly<string> GroupTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the template content for the header container of the popup list.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the combobox.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Specifies the index of the selected item in the combobox.</summary>
        public Property<int?> Index => Property<int?>(optional: true);

        /// <summary>Specifies the template content for each list item present in the popup.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the label text for the overflow item.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Specifies the template content for the popup list of combobox when no data is available.</summary>
        public WriteOnly<string> NoRecordsTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies a short hint that describes the expected value of the combobox.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);

        /// <summary>Specifies the height of the popup list.</summary>
        public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight", optional: true);

        /// <summary>Specifies the height of the popup list.</summary>
        public WriteOnly<string> PopupHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the width of the popup list.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>Specifies the width of the popup list.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies whether to show or hide the clear button.</summary>
        public Property<bool> ShowClearButton => Property<bool>(optional: true);

        /// <summary>Specifies the order in which the data source needs to be sorted.</summary>
        public Property<FusionRibbonSortOrder?> SortOrder => Property<FusionRibbonSortOrder?>(optional: true);

        /// <summary>Defines the display text of the selected item in the combobox.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Defines the value of the selected item in the combobox.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value", optional: true);

        /// <summary>Defines the value of the selected item in the combobox.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Defines the value of the selected item in the combobox.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);

        /// <summary>Specifies the width of the combobox.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the combobox.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonDropDownSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonDropDownSettingsModel")]
    public sealed class RibbonDropDownSettingsModel : JsObject
    {
        /// <summary>Specifies the event to close the DropDownButton popup.</summary>
        public Property<string> CloseActionEvents => Property<string>(optional: true);

        /// <summary>Specifies the content of the DropDownButton.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies whether to create popup element on open.</summary>
        public Property<bool> CreatePopupOnClick => Property<bool>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of DropDownButton.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the DropDownButton.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in the DropDownButton.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines the list of items for the DropDownButton popup.</summary>
        public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>(optional: true);

        /// <summary>Specifies the selector for the element to be shown in the DropDownButton popup.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Specifies the selector for the element to be shown in the DropDownButton popup.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Specifies the selector for the element to be shown in the DropDownButton popup.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class RibbonGallerySettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGallerySettingsModel")]
    public sealed class RibbonGallerySettingsModel : JsObject
    {
        /// <summary>Defines the properties for collection of gallery items in the Ribbon.</summary>
        public LiveObjects<RibbonGalleryGroupModel> Groups => LiveObjects<RibbonGalleryGroupModel>(optional: true);

        /// <summary>Defines the number of items to be displayed in the Ribbon Gallery.</summary>
        public Property<int> ItemCount => Property<int>(optional: true);

        /// <summary>Defines the height of the ribbon gallery popup.</summary>
        public Property<string> PopupHeight => Property<string>(optional: true);

        /// <summary>Defines the template for gallery items in popup.</summary>
        public WriteOnly<string> PopupTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the width of the ribbon gallery popup.</summary>
        public Property<string> PopupWidth => Property<string>(optional: true);

        /// <summary>Defines the index of current selected gallery item.</summary>
        public Property<int?> SelectedItemIndex => Property<int?>(optional: true);

        /// <summary>Defines the template for gallery items contents.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonGroupButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupButtonSettingsModel")]
    public sealed class RibbonGroupButtonSettingsModel : JsObject
    {
        /// <summary>Specifies the header for the groupbutton popup in Simplified layout.</summary>
        public Property<string> Header => Property<string>(optional: true);

        /// <summary>Defines the properties for collection of button items in Ribbon group button.</summary>
        public LiveObjects<RibbonGroupButtonItemModel> Items => LiveObjects<RibbonGroupButtonItemModel>(optional: true);

        /// <summary>Defines options for Selection Type.</summary>
        public Property<FusionRibbonRibbonGroupButtonSelection> Selection => Property<FusionRibbonRibbonGroupButtonSelection>(optional: true);
    }

    /// <summary>Interface for a class RibbonTooltip.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonTooltipModel")]
    public sealed class RibbonTooltipModel : JsObject
    {
        /// <summary>Defines the content for the tooltip.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the CSS class to customize the appearance of the tooltip.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in tooltip.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines the unique ID for the tooltip.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the header content of the tooltip.</summary>
        public Property<string> Title => Property<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonSplitButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonSplitButtonSettingsModel")]
    public sealed class RibbonSplitButtonSettingsModel : JsObject
    {
        /// <summary>Specifies the event to close the SplitButton popup.</summary>
        public Property<string> CloseActionEvents => Property<string>(optional: true);

        /// <summary>Specifies the content of the SplitButton.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of SplitButton.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the SplitButton.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in the SplitButton.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines the list of items for the SplitButton popup.</summary>
        public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>(optional: true);

        /// <summary>Specifies the selector for the element to be shown in the SplitButton popup.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Specifies the selector for the element to be shown in the SplitButton popup.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Specifies the selector for the element to be shown in the SplitButton popup.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class BackstageBackButton.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "BackstageBackButtonModel")]
    public sealed class BackstageBackButtonModel : JsObject
    {
        /// <summary>Specifies the icon css class for backstage back button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the text for backstage back button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies whether to show the backstage back button or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class BackstageItem.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "BackstageItemModel")]
    public sealed class BackstageItemModel : JsObject
    {
        /// <summary>Specifies the backstage item’s content as selector.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Specifies the icon css class for backstage back button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines a unique identifier for the backstage item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies whether the item is placed in Footer section of backstage.</summary>
        public Property<bool> IsFooter => Property<bool>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Specifies the separator between the backstage items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies the text for backstage item.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>Interface for a class MenuAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuAnimationSettingsModel")]
    public sealed class MenuAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the time duration to transform object.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the easing effect applied while transform.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the effect that shown in the sub menu transform.</summary>
        public Property<FusionRibbonMenuEffect> Effect => Property<FusionRibbonMenuEffect>(optional: true);
    }

    /// <summary>Interface for a class MenuItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
    public sealed class MenuItemModel : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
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

    /// <summary>Query class is used to build query which is used by the DataManager to communicate with datasource.</summary>
    [Mirrors("@syncfusion/ej2-data", "Query")]
    public sealed class Query : JsObject
    {
        /// <summary>Adds additional parameter which will be sent along with the request which will be generated while DataManager execute.</summary>
        public MethodResult<Query> AddParams(Arg<string> key, Arg<string?> value) => Method<Query>([key, value]);

        /// <summary>Aggregate the data with given type and field name.</summary>
        public MethodResult<Query> Aggregate(Arg<string> type, Arg<Field> field) => Method<Query>([type, field]);

        /// <summary>Creates deep copy of the Query object.</summary>
        public Query Clone() => ReturnedObject<Query>();

        /// <summary>Expands the related table.</summary>
        public MethodResult<Query> Expand(Arg<string> tables) => Method<Query>([tables]);

        /// <summary>Sets the foreign key which is used to get data from the related table.</summary>
        public MethodResult<Query> ForeignKey(Arg<string> key) => Method<Query>([key]);

        /// <summary>Specifies the name of table to retrieve data in query execution.</summary>
        public MethodResult<Query> From(Arg<string> tableName) => Method<Query>([tableName]);

        /// <summary>Groups data with the given field name.</summary>
        public MethodResult<Query> Group(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Gets data based on the given page index and size.</summary>
        public MethodResult<Query> Page(Arg<int> pageIndex, Arg<int> pageSize) => Method<Query>([pageIndex, pageSize]);

        /// <summary>Gets data based on the given start and end index.</summary>
        public MethodResult<Query> Range(Arg<double> start, Arg<double> end) => Method<Query>([start, end]);

        /// <summary>It is used to get total number of records in the DataManager execution result.</summary>
        public MethodResult<Query> RequiresCount() => Method<Query>();

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey) => Method<Query>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey) => Method<Query>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey) => Method<Query>([searchKey]);

        /// <summary>Selects specified columns from the data source.</summary>
        public MethodResult<Query> Select(Arg<Field> fieldNames) => Method<Query>([fieldNames]);

        /// <summary>Sets the primary key.</summary>
        public MethodResult<Query> SetKey(Arg<Field> field) => Method<Query>([field]);

        /// <summary>Skips data with given number of records count from the top of the data source.</summary>
        public MethodResult<Query> Skip(Arg<double> nos) => Method<Query>([nos]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<Query>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName, Arg<string> comparer) => Method<Query>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Sorts data in descending order.</summary>
        public MethodResult<Query> SortByDesc(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction, Arg<string> foreignKeyValue) => Method<Query>([fieldName, comparer, isFromGroup, direction, foreignKeyValue]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction) => Method<Query>([fieldName, comparer, isFromGroup, direction]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<Query>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer) => Method<Query>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Gets data from the top of the data source based on given number of records count.</summary>
        public MethodResult<Query> Take(Arg<double> nos) => Method<Query>([nos]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator) => Method<Query>([(Arg<Predicate>)fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator) => Method<Query>([fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName) => Method<Query>([(Arg<Predicate>)fieldName]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName) => Method<Query>([fieldName]);
    }

    /// <summary>Specifies menu items.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuItem")]
    public sealed class MenuItem : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>();

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>();

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>();
    }

    /// <summary>Interface for a class TabActionSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TabActionSettingsModel")]
    public sealed class TabActionSettingsModel : JsObject
    {
        /// <summary>Specifies the time duration to transform content.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies easing effect applied while transforming content.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the animation effect for displaying Tab content.</summary>
        public Property<FusionRibbonEffect> Effect => Property<FusionRibbonEffect>(optional: true);
    }

    /// <summary>Interface for a class RibbonGroup.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupModel")]
    public sealed class RibbonGroupModel : JsObject
    {
        /// <summary>Defines the list of ribbon collections.</summary>
        public LiveObjects<RibbonCollectionModel> Collections => LiveObjects<RibbonCollectionModel>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of group.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether to add a separate popup for the overflow items in the group.</summary>
        public Property<bool> EnableGroupOverflow => Property<bool>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in the group overflow dropdown button in classic mode.</summary>
        public Property<string> GroupIconCss => Property<string>(optional: true);

        /// <summary>Defines the content of group header.</summary>
        public Property<string> Header => Property<string>(optional: true);

        /// <summary>Defines a unique identifier for the group.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines whether the group is in collapsed state or not during classic mode.</summary>
        public Property<bool> IsCollapsed => Property<bool>(optional: true);

        /// <summary>Defines whether the group can be collapsed on resize during classic mode.</summary>
        public Property<bool> IsCollapsible => Property<bool>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Specifies the keytip content for launcher icon.</summary>
        public Property<string> LauncherIconKeyTip => Property<string>(optional: true);

        /// <summary>Defines whether to orientation in which the items of the group should be arranged.</summary>
        public Property<FusionRibbonItemOrientation> Orientation => Property<FusionRibbonItemOrientation>(optional: true);

        /// <summary>Defines the header shown in overflow popup of Ribbon group.</summary>
        public Property<string> OverflowHeader => Property<string>(optional: true);

        /// <summary>Defines the priority order at which the group should be collapsed or expanded.</summary>
        public Property<double> Priority => Property<double>(optional: true);

        /// <summary>Defines whether to show or hide the launcher icon for the group.</summary>
        public Property<bool> ShowLauncherIcon => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class FieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "FieldSettingsModel")]
    public sealed class FieldSettingsModel : JsObject
    {
        /// <summary>Defines whether the particular field value is disabled or not.</summary>
        public Property<string?> Disabled => Property<string?>(optional: true);

        /// <summary>Group the list items with it's related items by mapping groupBy field.</summary>
        public Property<string?> GroupBy => Property<string?>(optional: true);

        /// <summary>Allows additional attributes such as title, disabled, etc., to configure the elements in various ways to meet the criteria.</summary>
        public Property<string?> HtmlAttributes => Property<string?>(optional: true);

        /// <summary>Maps the icon class column from data table for each list item.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Maps the text column from data table for each list item.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Maps the value column from data table for each list item.</summary>
        public Property<string?> Value => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "ItemModel")]
    public sealed class ItemModel : JsObject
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

    /// <summary>Interface for a class RibbonGalleryGroup.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGalleryGroupModel")]
    public sealed class RibbonGalleryGroupModel : JsObject
    {
        /// <summary>Defines the CSS class to customize the gallery groups.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines the header for the group items present in Ribbon Gallery popup.</summary>
        public Property<string> Header => Property<string>(optional: true);

        /// <summary>Defines the height of the gallery item.</summary>
        public Property<string> ItemHeight => Property<string>(optional: true);

        /// <summary>Defines the width of the gallery items.</summary>
        public Property<string> ItemWidth => Property<string>(optional: true);

        /// <summary>Defines the properties for collection of gallery items in Ribbon.</summary>
        public LiveObjects<RibbonGalleryItemModel> Items => LiveObjects<RibbonGalleryItemModel>(optional: true);
    }

    /// <summary>Interface for a class RibbonGroupButtonItem.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupButtonItemModel")]
    public sealed class RibbonGroupButtonItemModel : JsObject
    {
        /// <summary>Defines the content for the button.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the group button item.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Specifies the tooltip settings for the group button items.</summary>
        public RibbonTooltipModel RibbonTooltipSettings => LiveObject<RibbonTooltipModel>(optional: true);

        /// <summary>Defines whether the button is selected or not.</summary>
        public Property<bool> Selected => Property<bool>(optional: true);
    }

    /// <summary>Predicate class is used to generate complex filter criteria.</summary>
    [Mirrors("@syncfusion/ej2-data", "Predicate")]
    public sealed class Predicate : JsObject
    {
        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Converts predicates to plain JavaScript.</summary>
        public MethodResult<TRow?> ToJson<TRow>() => Method<TRow?>();

        /// <summary>Validate the record based on the predicates.</summary>
        public MethodResult<bool> Validate<TRow>(Arg<TRow> record) => Method<bool>([record]);
    }

    /// <summary>Interface for a class RibbonCollection.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonCollectionModel")]
    public sealed class RibbonCollectionModel : JsObject
    {
        /// <summary>Defines one or more CSS classes to customize the appearance of collection.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines a unique identifier for the collection.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the list of ribbon items.</summary>
        public LiveObjects<RibbonItemModel> Items => LiveObjects<RibbonItemModel>(optional: true);
    }

    /// <summary>Interface for a class RibbonGalleryItem.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGalleryItemModel")]
    public sealed class RibbonGalleryItemModel : JsObject
    {
        /// <summary>Defines the content for the gallery item.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the CSS class to customize the gallery items.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether the item is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the Ribbon Gallery item.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the image or icons for the gallery item.</summary>
        public Property<string> IconCss => Property<string>(optional: true);
    }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionRibbonDateFormatOptions
{
    /// <summary>Specifies the calendar mode other than gregorian.</summary>
    [JsonPropertyName("calendar")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Calendar { get; init; }

    /// <summary>Specifies custom date formatting to be used.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Enable server side date formating.</summary>
    [JsonPropertyName("isServerRendered")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsServerRendered { get; init; }

    /// <summary>Specifies the skeleton for date formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies the type of date formatting either date, dateTime or time.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>Interface for a class FieldSettings.</summary>
[Mirrors("@syncfusion/ej2-dropdowns", "FieldSettingsModel")]
public sealed class FusionRibbonFieldSettingsModel
{
    /// <summary>Defines whether the particular field value is disabled or not.</summary>
    [JsonPropertyName("disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Disabled { get; init; }

    /// <summary>Group the list items with it's related items by mapping groupBy field.</summary>
    [JsonPropertyName("groupBy")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GroupBy { get; init; }

    /// <summary>Allows additional attributes such as title, disabled, etc., to configure the elements in various ways to meet the criteria.</summary>
    [JsonPropertyName("htmlAttributes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HtmlAttributes { get; init; }

    /// <summary>Maps the icon class column from data table for each list item.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Maps the text column from data table for each list item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Maps the value column from data table for each list item.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }
}

/// <summary>Interface for a class Item.</summary>
[Mirrors("@syncfusion/ej2-splitbuttons", "ItemModel")]
public sealed class FusionRibbonItemModel
{
    /// <summary>Used to enable or disable the item.</summary>
    [JsonPropertyName("disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Disabled { get; init; }

    /// <summary>Defines class/multiple classes separated by a space for the item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies separator between the items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Specifies text for item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionRibbonMenuItemModel
{
    /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for menu item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies separator between the menu items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Specifies text for menu item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionRibbonNumberFormatOptions
{
    /// <summary>Species which currency symbol to consider.</summary>
    [JsonPropertyName("altSymbol")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AltSymbol { get; init; }

    /// <summary>Specifies the currency code to be used for formatting.</summary>
    [JsonPropertyName("currency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Currency { get; init; }

    /// <summary>Specifies custom number format for formatting.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Specifies whether to ignore currency symbol in formatted value,.</summary>
    [JsonPropertyName("ignoreCurrency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreCurrency { get; init; }

    /// <summary>Specifies maximum fraction digits in formatted value.</summary>
    [JsonPropertyName("maximumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumFractionDigits { get; init; }

    /// <summary>Specifies maximum significant digits in formatted value.</summary>
    [JsonPropertyName("maximumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumSignificantDigits { get; init; }

    /// <summary>Specifies minimum fraction digits in formatted value.</summary>
    [JsonPropertyName("minimumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumFractionDigits { get; init; }

    /// <summary>Specifies minimum integer digits in formatted value.</summary>
    [JsonPropertyName("minimumIntegerDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumIntegerDigits { get; init; }

    /// <summary>Specifies minimum significant digits in formatted value.</summary>
    [JsonPropertyName("minimumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumSignificantDigits { get; init; }

    /// <summary>Specifies the skeleton for perform formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies whether to use grouping or not in formatted value,.</summary>
    [JsonPropertyName("useGrouping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UseGrouping { get; init; }
}

/// <summary>Interface for a class RibbonCollection.</summary>
[Mirrors("@syncfusion/ej2-ribbon", "RibbonCollectionModel")]
public sealed class FusionRibbonRibbonCollectionModel
{
    /// <summary>Defines one or more CSS classes to customize the appearance of collection.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Defines a unique identifier for the collection.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }
}

/// <summary>Interface for a class RibbonGroupButtonSettings.</summary>
[Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupButtonSettingsModel")]
public sealed class FusionRibbonRibbonGroupButtonSettingsModel
{
    /// <summary>Specifies the header for the groupbutton popup in Simplified layout.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Header { get; init; }

    /// <summary>Defines options for Selection Type.</summary>
    [JsonPropertyName("selection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionRibbonRibbonGroupButtonSelection? Selection { get; init; }
}

/// <summary>Interface for a class RibbonGroup.</summary>
[Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupModel")]
public sealed class FusionRibbonRibbonGroupModel
{
    /// <summary>Defines the list of ribbon collections.</summary>
    [JsonPropertyName("collections")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionRibbonRibbonCollectionModel>? Collections { get; init; }

    /// <summary>Defines one or more CSS classes to customize the appearance of group.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Defines whether to add a separate popup for the overflow items in the group.</summary>
    [JsonPropertyName("enableGroupOverflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableGroupOverflow { get; init; }

    /// <summary>Defines the CSS class for the icons to be shown in the group overflow dropdown button in classic mode.</summary>
    [JsonPropertyName("groupIconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GroupIconCss { get; init; }

    /// <summary>Defines the content of group header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Header { get; init; }

    /// <summary>Defines a unique identifier for the group.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Defines whether the group is in collapsed state or not during classic mode.</summary>
    [JsonPropertyName("isCollapsed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCollapsed { get; init; }

    /// <summary>Defines whether the group can be collapsed on resize during classic mode.</summary>
    [JsonPropertyName("isCollapsible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCollapsible { get; init; }

    /// <summary>Specifies the keytip content.</summary>
    [JsonPropertyName("keyTip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? KeyTip { get; init; }

    /// <summary>Specifies the keytip content for launcher icon.</summary>
    [JsonPropertyName("launcherIconKeyTip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LauncherIconKeyTip { get; init; }

    /// <summary>Defines whether to orientation in which the items of the group should be arranged.</summary>
    [JsonPropertyName("orientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionRibbonItemOrientation? Orientation { get; init; }

    /// <summary>Defines the header shown in overflow popup of Ribbon group.</summary>
    [JsonPropertyName("overflowHeader")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OverflowHeader { get; init; }

    /// <summary>Defines the priority order at which the group should be collapsed or expanded.</summary>
    [JsonPropertyName("priority")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Priority { get; init; }

    /// <summary>Defines whether to show or hide the launcher icon for the group.</summary>
    [JsonPropertyName("showLauncherIcon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowLauncherIcon { get; init; }
}

/// <summary>Interface for a class RibbonTab.</summary>
[Mirrors("@syncfusion/ej2-ribbon", "RibbonTabModel")]
public sealed class FusionRibbonRibbonTabModel
{
    /// <summary>Defines one or more CSS classes to customize the appearance of tab.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Defines the list of ribbon groups.</summary>
    [JsonPropertyName("groups")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionRibbonRibbonGroupModel>? Groups { get; init; }

    /// <summary>Defines the content of tab header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Header { get; init; }

    /// <summary>Defines a unique identifier for the tab.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the keytip content.</summary>
    [JsonPropertyName("keyTip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? KeyTip { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonColorPickerMode>))]
public enum FusionRibbonColorPickerMode
{
    /// <summary>EJ2's Palette.</summary>
    [JsonStringEnumMemberName("Palette")]
    Palette,

    /// <summary>EJ2's Picker.</summary>
    [JsonStringEnumMemberName("Picker")]
    Picker,
}

/// <summary>Defines how to show an item in ribbon simplified layout.</summary>
public enum FusionRibbonDisplayMode
{
    /// <summary>EJ2's 7.</summary>
    Auto = 7,

    /// <summary>EJ2's 4.</summary>
    Classic = 4,

    /// <summary>EJ2's 1.</summary>
    Overflow = 1,

    /// <summary>EJ2's 2.</summary>
    Simplified = 2,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonEffect>))]
public enum FusionRibbonEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's FadeOut.</summary>
    [JsonStringEnumMemberName("FadeOut")]
    FadeOut,

    /// <summary>EJ2's FadeZoomIn.</summary>
    [JsonStringEnumMemberName("FadeZoomIn")]
    FadeZoomIn,

    /// <summary>EJ2's FadeZoomOut.</summary>
    [JsonStringEnumMemberName("FadeZoomOut")]
    FadeZoomOut,

    /// <summary>EJ2's FlipLeftDownIn.</summary>
    [JsonStringEnumMemberName("FlipLeftDownIn")]
    FlipLeftDownIn,

    /// <summary>EJ2's FlipLeftDownOut.</summary>
    [JsonStringEnumMemberName("FlipLeftDownOut")]
    FlipLeftDownOut,

    /// <summary>EJ2's FlipLeftUpIn.</summary>
    [JsonStringEnumMemberName("FlipLeftUpIn")]
    FlipLeftUpIn,

    /// <summary>EJ2's FlipLeftUpOut.</summary>
    [JsonStringEnumMemberName("FlipLeftUpOut")]
    FlipLeftUpOut,

    /// <summary>EJ2's FlipRightDownIn.</summary>
    [JsonStringEnumMemberName("FlipRightDownIn")]
    FlipRightDownIn,

    /// <summary>EJ2's FlipRightDownOut.</summary>
    [JsonStringEnumMemberName("FlipRightDownOut")]
    FlipRightDownOut,

    /// <summary>EJ2's FlipRightUpIn.</summary>
    [JsonStringEnumMemberName("FlipRightUpIn")]
    FlipRightUpIn,

    /// <summary>EJ2's FlipRightUpOut.</summary>
    [JsonStringEnumMemberName("FlipRightUpOut")]
    FlipRightUpOut,

    /// <summary>EJ2's FlipXDownIn.</summary>
    [JsonStringEnumMemberName("FlipXDownIn")]
    FlipXDownIn,

    /// <summary>EJ2's FlipXDownOut.</summary>
    [JsonStringEnumMemberName("FlipXDownOut")]
    FlipXDownOut,

    /// <summary>EJ2's FlipXUpIn.</summary>
    [JsonStringEnumMemberName("FlipXUpIn")]
    FlipXUpIn,

    /// <summary>EJ2's FlipXUpOut.</summary>
    [JsonStringEnumMemberName("FlipXUpOut")]
    FlipXUpOut,

    /// <summary>EJ2's FlipYLeftIn.</summary>
    [JsonStringEnumMemberName("FlipYLeftIn")]
    FlipYLeftIn,

    /// <summary>EJ2's FlipYLeftOut.</summary>
    [JsonStringEnumMemberName("FlipYLeftOut")]
    FlipYLeftOut,

    /// <summary>EJ2's FlipYRightIn.</summary>
    [JsonStringEnumMemberName("FlipYRightIn")]
    FlipYRightIn,

    /// <summary>EJ2's FlipYRightOut.</summary>
    [JsonStringEnumMemberName("FlipYRightOut")]
    FlipYRightOut,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideBottomIn.</summary>
    [JsonStringEnumMemberName("SlideBottomIn")]
    SlideBottomIn,

    /// <summary>EJ2's SlideBottomOut.</summary>
    [JsonStringEnumMemberName("SlideBottomOut")]
    SlideBottomOut,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideLeftIn.</summary>
    [JsonStringEnumMemberName("SlideLeftIn")]
    SlideLeftIn,

    /// <summary>EJ2's SlideLeftOut.</summary>
    [JsonStringEnumMemberName("SlideLeftOut")]
    SlideLeftOut,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideRightIn.</summary>
    [JsonStringEnumMemberName("SlideRightIn")]
    SlideRightIn,

    /// <summary>EJ2's SlideRightOut.</summary>
    [JsonStringEnumMemberName("SlideRightOut")]
    SlideRightOut,

    /// <summary>EJ2's SlideTopIn.</summary>
    [JsonStringEnumMemberName("SlideTopIn")]
    SlideTopIn,

    /// <summary>EJ2's SlideTopOut.</summary>
    [JsonStringEnumMemberName("SlideTopOut")]
    SlideTopOut,

    /// <summary>EJ2's SlideUp.</summary>
    [JsonStringEnumMemberName("SlideUp")]
    SlideUp,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonFilterType>))]
public enum FusionRibbonFilterType
{
    /// <summary>EJ2's Contains.</summary>
    [JsonStringEnumMemberName("Contains")]
    Contains,

    /// <summary>EJ2's EndsWith.</summary>
    [JsonStringEnumMemberName("EndsWith")]
    EndsWith,

    /// <summary>EJ2's StartsWith.</summary>
    [JsonStringEnumMemberName("StartsWith")]
    StartsWith,
}

/// <summary>Defines the alignment of the items in the ribbon group.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonItemOrientation>))]
public enum FusionRibbonItemOrientation
{
    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Row.</summary>
    [JsonStringEnumMemberName("Row")]
    Row,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonLabelPosition>))]
public enum FusionRibbonLabelPosition
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonMenuEffect>))]
public enum FusionRibbonMenuEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,
}

/// <summary>Defines the alignment of the items in the ribbon group.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonRibbonGroupButtonSelection>))]
public enum FusionRibbonRibbonGroupButtonSelection
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>Defines the current size of the ribbon item in normal mode.</summary>
public enum FusionRibbonRibbonItemSize
{
    /// <summary>EJ2's 4.</summary>
    Large = 4,

    /// <summary>EJ2's 2.</summary>
    Medium = 2,

    /// <summary>EJ2's 1.</summary>
    Small = 1,
}

/// <summary>Defines the type of the ribbon item.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonRibbonItemType>))]
public enum FusionRibbonRibbonItemType
{
    /// <summary>EJ2's Button.</summary>
    [JsonStringEnumMemberName("Button")]
    Button,

    /// <summary>EJ2's CheckBox.</summary>
    [JsonStringEnumMemberName("CheckBox")]
    CheckBox,

    /// <summary>EJ2's ColorPicker.</summary>
    [JsonStringEnumMemberName("ColorPicker")]
    ColorPicker,

    /// <summary>EJ2's ComboBox.</summary>
    [JsonStringEnumMemberName("ComboBox")]
    ComboBox,

    /// <summary>EJ2's DropDown.</summary>
    [JsonStringEnumMemberName("DropDown")]
    DropDown,

    /// <summary>EJ2's Gallery.</summary>
    [JsonStringEnumMemberName("Gallery")]
    Gallery,

    /// <summary>EJ2's GroupButton.</summary>
    [JsonStringEnumMemberName("GroupButton")]
    GroupButton,

    /// <summary>EJ2's SplitButton.</summary>
    [JsonStringEnumMemberName("SplitButton")]
    SplitButton,

    /// <summary>EJ2's Template.</summary>
    [JsonStringEnumMemberName("Template")]
    Template,
}

/// <summary>Defines the layout types of ribbon.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonRibbonLayout>))]
public enum FusionRibbonRibbonLayout
{
    /// <summary>EJ2's Classic.</summary>
    [JsonStringEnumMemberName("Classic")]
    Classic,

    /// <summary>EJ2's Simplified.</summary>
    [JsonStringEnumMemberName("Simplified")]
    Simplified,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRibbonSortOrder>))]
public enum FusionRibbonSortOrder
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}
