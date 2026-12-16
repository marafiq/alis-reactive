using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A query builder: EJ2's QueryBuilder, rules a person builds from fields, operators and values to filter records.
/// </summary>
[Mirrors("@syncfusion/ej2-querybuilder", "QueryBuilder")]
public sealed class FusionQueryBuilder : FusionComponent
{
    /// <summary>Triggers when field, operator, value is change.</summary>
    public Event<ActionEventArgs> ActionBegin => Event<ActionEventArgs>();

    /// <summary>Adds single or multiple groups, which contains the collection of rules.</summary>
    public void AddGroups(Arg<IReadOnlyList<FusionQueryBuilderRuleModel>> groups, Arg<string> groupID) => Method([groups, groupID]);

    /// <summary>Specifies a boolean value whether enable / disable the new rule adding while adding new groups.</summary>
    public Property<bool> AddRuleToNewGroups => Property<bool>();

    /// <summary>Adds single or multiple rules.</summary>
    public void AddRules(Arg<IReadOnlyList<FusionQueryBuilderRuleModel>> rule, Arg<string> groupID) => Method([rule, groupID]);

    /// <summary>Specifies a boolean value whether to enable / disable the drag and drop support to move the rules/ groups.</summary>
    public Property<bool> AllowDragAndDrop => Property<bool>();

    /// <summary>Enables or disables the validation.</summary>
    public Property<bool> AllowValidation => Property<bool>();

    /// <summary>Specifies a boolean value whether enable / disable the auto selection with the first value for the field.</summary>
    public Property<bool> AutoSelectField => Property<bool>();

    /// <summary>Specifies a boolean value whether enable / disable the auto selection with the first value for the operator.</summary>
    public Property<bool> AutoSelectOperator => Property<bool>();

    /// <summary>Triggers before the condition (And/Or), field, operator, value is changed.</summary>
    public Event<ChangeEventArgs> BeforeChange => Event<ChangeEventArgs>();

    /// <summary>Triggers when changing the condition(AND/OR), field, value, operator is changed.</summary>
    public Event<ChangeEventArgs> Change => Event<ChangeEventArgs>();

    /// <summary>Clones the group based on the group ID to the specific group.</summary>
    public void CloneGroup(Arg<string> groupID, Arg<string> parentGroupID, Arg<int> index) => Method([groupID, parentGroupID, index]);

    /// <summary>Clones the rule based on the rule ID to the specific group.</summary>
    public void CloneRule(Arg<string> ruleID, Arg<string> groupID, Arg<int> index) => Method([ruleID, groupID, index]);

    /// <summary>Specifies columns to create filters.</summary>
    public LiveObjects<ColumnsModel> Columns => LiveObjects<ColumnsModel>();

    /// <summary>Defines class or multiple classes, which are separated by a space in the QueryBuilder element.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Binds the column name from data source in query-builder.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Delete the Group.</summary>
    public void DeleteGroup(TypedSource<ElementObject> target) => Method([(Arg<ElementObject>)target]);

    /// <summary>Delete the Group.</summary>
    public void DeleteGroup(Arg<string> target) => Method([target]);

    /// <summary>Deletes the group or groups based on the group ID.</summary>
    public void DeleteGroups(Arg<IReadOnlyList<string>> groupIdColl) => Method([groupIdColl]);

    /// <summary>Deletes the rule or rules based on the rule ID.</summary>
    public void DeleteRules(Arg<IReadOnlyList<string>> ruleIdColl) => Method([ruleIdColl]);

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Specifies the displayMode as Horizontal or Vertical.</summary>
    public Property<FusionQueryBuilderDisplayMode> DisplayMode => Property<FusionQueryBuilderDisplayMode>();

    /// <summary>Triggers when rule/ group are dragged (moved) continuously.</summary>
    public Event<DragEventArgs> Drag => Event<DragEventArgs>();

    /// <summary>Triggers when rule/ group dragging starts.</summary>
    public Event<DragEventArgs> DragStart => Event<DragEventArgs>();

    /// <summary>Triggers when rule/ group are dropped on to the target rule/ group.</summary>
    public Event<DropEventArgs> Drop => Event<DropEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLDivElement Element => LiveObject<HTMLDivElement>();

    /// <summary>Enables/Disables the not group condition in query builder.</summary>
    public Property<bool> EnableNotCondition => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies whether to enable separate connectors between rules/groups.</summary>
    public Property<bool> EnableSeparateConnector => Property<bool>();

    /// <summary>Specifies the fieldMode as DropDownList or DropDownTree.</summary>
    public Property<FusionQueryBuilderFieldMode> FieldMode => Property<FusionQueryBuilderFieldMode>();

    /// <summary>Gets the query for Data Manager.</summary>
    public Query GetDataManagerQuery(Arg<FusionQueryBuilderRuleModel> rule) => ReturnedObject<Query>([rule]);

    /// <summary>Return the Query from current rules collection.</summary>
    public void GetFilteredRecords() => MethodAsync();

    /// <summary>Gets the group.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetGroup(TypedSource<ElementObject> target) => Method<FusionQueryBuilderRuleModel>([(Arg<ElementObject>)target]);

    /// <summary>Gets the group.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetGroup(Arg<string> target) => Method<FusionQueryBuilderRuleModel>([target]);

    /// <summary>Gets the Mongo query from rules.</summary>
    public MethodResult<string> GetMongoQuery(Arg<FusionQueryBuilderRuleModel> rule) => Method<string>([rule]);

    /// <summary>Gets the Mongo query from rules.</summary>
    public MethodResult<string> GetMongoQuery() => Method<string>();

    /// <summary>Return the operator bound to the column.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetOperators<TRow>(Arg<Field> field) => Method<IReadOnlyList<TRow>>([field]);

    /// <summary>Gets the named parameter SQL query from rules.</summary>
    public ParameterizedNamedSql GetParameterizedNamedSql(Arg<FusionQueryBuilderRuleModel> rule) => ReturnedObject<ParameterizedNamedSql>([rule]);

    /// <summary>Gets the named parameter SQL query from rules.</summary>
    public ParameterizedNamedSql GetParameterizedNamedSql() => ReturnedObject<ParameterizedNamedSql>();

    /// <summary>Gets the parameter SQL query from rules.</summary>
    public ParameterizedSql GetParameterizedSql(Arg<FusionQueryBuilderRuleModel> rule) => ReturnedObject<ParameterizedSql>([rule]);

    /// <summary>Gets the parameter SQL query from rules.</summary>
    public ParameterizedSql GetParameterizedSql() => ReturnedObject<ParameterizedSql>();

    /// <summary>Get the predicate from collection of rules.</summary>
    public Predicate GetPredicate(Arg<FusionQueryBuilderRuleModel> rule) => ReturnedObject<Predicate>([rule]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Gets the rule.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetRule(TypedSource<HTMLElement> elem) => Method<FusionQueryBuilderRuleModel>([(Arg<HTMLElement>)elem]);

    /// <summary>Gets the rule.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetRule(Arg<string> elem) => Method<FusionQueryBuilderRuleModel>([elem]);

    /// <summary>Gets the rule or rule collection.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetRules() => Method<FusionQueryBuilderRuleModel>();

    /// <summary>Get the rules from SQL query.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetRulesFromSql(Arg<string> sqlString, Arg<bool> sqlLocale) => Method<FusionQueryBuilderRuleModel>([sqlString, sqlLocale]);

    /// <summary>Get the rules from SQL query.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetRulesFromSql(Arg<string> sqlString) => Method<FusionQueryBuilderRuleModel>([sqlString]);

    /// <summary>Gets the sql query from rules.</summary>
    public MethodResult<string> GetSqlFromRules(Arg<FusionQueryBuilderRuleModel> rule, Arg<bool> allowEscape, Arg<bool> sqlLocale) => Method<string>([rule, allowEscape, sqlLocale]);

    /// <summary>Gets the sql query from rules.</summary>
    public MethodResult<string> GetSqlFromRules(Arg<FusionQueryBuilderRuleModel> rule, Arg<bool> allowEscape) => Method<string>([rule, allowEscape]);

    /// <summary>Gets the sql query from rules.</summary>
    public MethodResult<string> GetSqlFromRules(Arg<FusionQueryBuilderRuleModel> rule) => Method<string>([rule]);

    /// <summary>Gets the sql query from rules.</summary>
    public MethodResult<string> GetSqlFromRules() => Method<string>();

    /// <summary>Get the valid rule or rules collection.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetValidRules(Arg<FusionQueryBuilderRuleModel> currentRule) => Method<FusionQueryBuilderRuleModel>([currentRule]);

    /// <summary>Get the valid rule or rules collection.</summary>
    public MethodResult<FusionQueryBuilderRuleModel> GetValidRules() => Method<FusionQueryBuilderRuleModel>();

    /// <summary>Return values bound to the column.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetValues<TRow>(Arg<Field> field) => Method<IReadOnlyList<TRow>>([field]);

    /// <summary>Specifies the template for the header with any other widgets.</summary>
    public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for the header with any other widgets. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<HeaderTemplateArgs, string>(name: "headerTemplate");

    /// <summary>Specifies the height of the query builder.</summary>
    public Property<string> Height => Property<string>();

    /// <summary>If immediateModeDelay is set by particular number, the rule Change event is triggered after that period.</summary>
    public Property<double> ImmediateModeDelay => Property<double>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Locks the group based on the group ID.</summary>
    public void LockGroup(Arg<string> groupID) => Method([groupID]);

    /// <summary>Locks the rule based on the rule ID.</summary>
    public void LockRule(Arg<string> ruleID) => Method([ruleID]);

    /// <summary>If match case is set to true, the grid filters the records with exact match.</summary>
    public Property<bool> MatchCase => Property<bool>();

    /// <summary>Specifies the maximum group count or restricts the group count.</summary>
    public Property<int> MaxGroupCount => Property<int>();

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<DateTime> value, TypedSource<ElementObject> element, Arg<string> type) => Method([value, (Arg<ElementObject>)element, type]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<IReadOnlyList<DateTime>> value, TypedSource<ElementObject> element, Arg<string> type) => Method([value, (Arg<ElementObject>)element, type]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<bool> value, TypedSource<ElementObject> element, Arg<string> type) => Method([value, (Arg<ElementObject>)element, type]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<double> value, TypedSource<ElementObject> element, Arg<string> type) => Method([value, (Arg<ElementObject>)element, type]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<IReadOnlyList<double>> value, TypedSource<ElementObject> element, Arg<string> type) => Method([value, (Arg<ElementObject>)element, type]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<string> value, TypedSource<ElementObject> element, Arg<string> type) => Method([value, (Arg<ElementObject>)element, type]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<IReadOnlyList<string>> value, TypedSource<ElementObject> element, Arg<string> type) => Method([value, (Arg<ElementObject>)element, type]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<DateTime> value, TypedSource<ElementObject> element) => Method([value, (Arg<ElementObject>)element]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<IReadOnlyList<DateTime>> value, TypedSource<ElementObject> element) => Method([value, (Arg<ElementObject>)element]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<bool> value, TypedSource<ElementObject> element) => Method([value, (Arg<ElementObject>)element]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<double> value, TypedSource<ElementObject> element) => Method([value, (Arg<ElementObject>)element]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<IReadOnlyList<double>> value, TypedSource<ElementObject> element) => Method([value, (Arg<ElementObject>)element]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<string> value, TypedSource<ElementObject> element) => Method([value, (Arg<ElementObject>)element]);

    /// <summary>Notify the changes to component.</summary>
    public void NotifyChange(Arg<IReadOnlyList<string>> value, TypedSource<ElementObject> element) => Method([value, (Arg<ElementObject>)element]);

    /// <summary>Mirrors EJ2's onPropertyChanged.</summary>
    public void OnPropertyChanged(TypedSource<QueryBuilderModel> newProp, TypedSource<QueryBuilderModel> oldProp) => Method([(Arg<QueryBuilderModel>)newProp, (Arg<QueryBuilderModel>)oldProp]);

    /// <summary>Specifies the property for operator.</summary>
    public DropDownListModel OperatorModel => LiveObject<DropDownListModel>(nullable: true);

    /// <summary>When set to true, the user interactions on the component are disabled.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<ModuleDeclaration> RequiredModules() => ReturnedObjects<ModuleDeclaration>();

    /// <summary>Clears the rules without root rule.</summary>
    public void Reset() => Method();

    /// <summary>Defines rules in the QueryBuilder.</summary>
    public RuleModel Rule => LiveObject<RuleModel>();

    /// <summary>Triggers when changing the condition(AND/OR), field, value, operator is changed.</summary>
    public Event<RuleChangeEventArgs> RuleChange => Event<RuleChangeEventArgs>();

    /// <summary>Specifies the separator string for column.</summary>
    public Property<string> Separator => Property<string>();

    /// <summary>Set the rules from Mongo query.</summary>
    public void SetMongoQuery(Arg<string> mongoQuery, Arg<bool> mongoLocale) => Method([mongoQuery, mongoLocale]);

    /// <summary>Set the rules from Mongo query.</summary>
    public void SetMongoQuery(Arg<string> mongoQuery) => Method([mongoQuery]);

    /// <summary>Sets the rules from the named parameter SQL query.</summary>
    public void SetParameterizedNamedSql(TypedSource<ParameterizedNamedSql> sqlQuery) => Method([(Arg<ParameterizedNamedSql>)sqlQuery]);

    /// <summary>Sets the rules from the parameter sql query.</summary>
    public void SetParameterizedSql(TypedSource<ParameterizedSql> sqlQuery) => Method([(Arg<ParameterizedSql>)sqlQuery]);

    /// <summary>Set the rule or rules collection.</summary>
    public void SetRules(Arg<FusionQueryBuilderRuleModel> rule) => Method([rule]);

    /// <summary>Sets the rules from the sql query.</summary>
    public void SetRulesFromSql(Arg<string> sqlString, Arg<bool> sqlLocale) => Method([sqlString, sqlLocale]);

    /// <summary>Sets the rules from the sql query.</summary>
    public void SetRulesFromSql(Arg<string> sqlString) => Method([sqlString]);

    /// <summary>Specifies the showButtons settings of the query builder component.</summary>
    public ShowButtonsModel ShowButtons => LiveObject<ShowButtonsModel>();

    /// <summary>Specifies the sort direction of the field names.</summary>
    public Property<FusionQueryBuilderSortDirection> SortDirection => Property<FusionQueryBuilderSortDirection>();

    /// <summary>Shows or hides the filtered query.</summary>
    public Property<bool> SummaryView => Property<bool>();

    /// <summary>Validate the conditions and it display errors for invalid fields.</summary>
    public MethodResult<bool> ValidateFields() => Method<bool>();

    /// <summary>Specifies the property for value.</summary>
    public ValueModelObject ValueModel => LiveObject<ValueModelObject>(nullable: true);

    /// <summary>Specifies the width of the query builder.</summary>
    public Property<string> Width => Property<string>();

    /// <summary>Interface for action begin and action complete event args.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "ActionEventArgs")]
    public sealed class ActionEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's columns.</summary>
        public LiveObjects<ColumnsModel> Columns => LiveObjects<ColumnsModel>(optional: true);

        /// <summary>Mirrors EJ2's condition.</summary>
        public Property<string> Condition => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's field.</summary>
        public Property<string> Field => Property<string>(optional: true);

        /// <summary>Gets fields, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionEventArgsFields Fields => LiveObject<ActionEventArgsFields>(optional: true);

        /// <summary>Mirrors EJ2's groupID.</summary>
        public Property<string> GroupID => Property<string>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's notCondition.</summary>
        public Property<bool> NotCondition => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's operator.</summary>
        public Property<string> Operator => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's renderTemplate.</summary>
        public Property<bool> RenderTemplate => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's requestType.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's rule.</summary>
        public RuleModel Rule => LiveObject<RuleModel>(optional: true);

        /// <summary>Mirrors EJ2's ruleID.</summary>
        public Property<string> RuleID => Property<string>();
    }

    /// <summary>Interface for change event.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "ChangeEventArgs")]
    public sealed class ChangeEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's childGroupID.</summary>
        public Property<string> ChildGroupID => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's groupID.</summary>
        public Property<string> GroupID => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's not.</summary>
        public Property<bool> Not => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's ruleID.</summary>
        public Property<string> RuleID => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's selectedField.</summary>
        public Property<string> SelectedField => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's selectedIndex.</summary>
        public Property<int> SelectedIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Columns.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "ColumnsModel")]
    public sealed class ColumnsModel : JsObject
    {
        /// <summary>Specifies the category for columns.</summary>
        public Property<string?> Category => Property<string?>(optional: true);

        /// <summary>Specifies the sub fields in columns.</summary>
        public LiveObjects<ColumnsModel> Columns => LiveObjects<ColumnsModel>(optional: true, nullable: true);

        /// <summary>Specifies the fields in columns.</summary>
        public Property<string?> Field => Property<string?>(optional: true);

        /// <summary>Specifies the date format for columns.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Specifies the date format for columns.</summary>
        public WriteOnly<FusionQueryBuilderFormatObject?> FormatObject => WriteOnly<FusionQueryBuilderFormatObject?>(name: "format", optional: true);

        /// <summary>Specifies the labels name in columns.</summary>
        public Property<string?> Label => Property<string?>(optional: true);

        /// <summary>Specifies the rule template for the field with any other widgets.</summary>
        public WriteOnly<string> RuleTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the step value(numeric textbox) for columns.</summary>
        public Property<double?> Step => Property<double?>(optional: true);

        /// <summary>Specifies the template for value field such as slider or any other widgets.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the types in columns field.</summary>
        public Property<string?> Type => Property<string?>(optional: true);

        /// <summary>Specifies the validation for columns (text, number and date).</summary>
        public Validation Validation => LiveObject<Validation>(optional: true);
    }

    /// <summary>Element is the most general base class from which all element objects (i.e., objects that represent elements) in a Document inherit.</summary>
    [Mirrors("lib.dom", "Element")]
    public sealed class ElementObject : JsObject
    {
        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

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
    }

    /// <summary>What EJ2 passes or holds as QueryBuilder.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "QueryBuilder.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface to define the DragEventArgs for dragging action of group and rules.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "DragEventArgs")]
    public sealed class DragEventArgs : JsObject
    {
        /// <summary>Determines whether to cancel the dragging action based on certain conditions.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the ID of the group to be dragged.</summary>
        public Property<string> DragGroupID => Property<string>();

        /// <summary>Returns the ID of the rule id to be dragged.</summary>
        public Property<string> DragRuleID => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface to define the DropEventArgs for dropping action of group and rules.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "DropEventArgs")]
    public sealed class DropEventArgs : JsObject
    {
        /// <summary>Determines whether to cancel the dropping action based on certain conditions.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the ID of the group where the drop action is initiated.</summary>
        public Property<string> DropGroupID => Property<string>();

        /// <summary>Returns the ID of the rule where the drop action is initiated.</summary>
        public Property<string> DropRuleID => Property<string>();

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

    /// <summary>Interface to define the parameterized named SQL query.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "ParameterizedNamedSql")]
    public sealed class ParameterizedNamedSql : JsObject
    {
        /// <summary>Specifies the SQL WHERE clause with bind variable placeholders for each value.</summary>
        public Property<string> Sql => Property<string>();
    }

    /// <summary>Interface to define the parameter SQL query.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "ParameterizedSql")]
    public sealed class ParameterizedSql : JsObject
    {
        /// <summary>Specifies the SQL WHERE clause with ?</summary>
        public Property<string> Sql => Property<string>();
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

    /// <summary>What EJ2 passes or holds as QueryBuilder.headerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "QueryBuilder.headerTemplate")]
    public sealed class HeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets condition, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Condition => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets rule, which EJ2 passes here at run time (seen by the probe).</summary>
        public HeaderTemplateArgsRule Rule => LiveObject<HeaderTemplateArgsRule>();

        /// <summary>Gets ruleID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RuleID => Property<string>();
    }

    /// <summary>Interface for a class QueryBuilder.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "QueryBuilderModel")]
    public sealed class QueryBuilderModel : JsObject
    {
        /// <summary>Specifies a boolean value whether enable / disable the new rule adding while adding new groups.</summary>
        public Property<bool> AddRuleToNewGroups => Property<bool>(optional: true);

        /// <summary>Specifies a boolean value whether to enable / disable the drag and drop support to move the rules/ groups.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>(optional: true);

        /// <summary>Enables or disables the validation.</summary>
        public Property<bool> AllowValidation => Property<bool>(optional: true);

        /// <summary>Specifies a boolean value whether enable / disable the auto selection with the first value for the field.</summary>
        public Property<bool> AutoSelectField => Property<bool>(optional: true);

        /// <summary>Specifies a boolean value whether enable / disable the auto selection with the first value for the operator.</summary>
        public Property<bool> AutoSelectOperator => Property<bool>(optional: true);

        /// <summary>Specifies columns to create filters.</summary>
        public LiveObjects<ColumnsModel> Columns => LiveObjects<ColumnsModel>(optional: true);

        /// <summary>Defines class or multiple classes, which are separated by a space in the QueryBuilder element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Binds the column name from data source in query-builder.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies the displayMode as Horizontal or Vertical.</summary>
        public Property<FusionQueryBuilderDisplayMode> DisplayMode => Property<FusionQueryBuilderDisplayMode>(optional: true);

        /// <summary>Enables/Disables the not group condition in query builder.</summary>
        public Property<bool> EnableNotCondition => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable separate connectors between rules/groups.</summary>
        public Property<bool> EnableSeparateConnector => Property<bool>(optional: true);

        /// <summary>Specifies the fieldMode as DropDownList or DropDownTree.</summary>
        public Property<FusionQueryBuilderFieldMode> FieldMode => Property<FusionQueryBuilderFieldMode>(optional: true);

        /// <summary>Specifies the template for the header with any other widgets.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the template for the header with any other widgets. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<HeaderTemplateArgs, string>(name: "headerTemplate", optional: true);

        /// <summary>Specifies the height of the query builder.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>If immediateModeDelay is set by particular number, the rule Change event is triggered after that period.</summary>
        public Property<double> ImmediateModeDelay => Property<double>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>If match case is set to true, the grid filters the records with exact match.</summary>
        public Property<bool> MatchCase => Property<bool>(optional: true);

        /// <summary>Specifies the maximum group count or restricts the group count.</summary>
        public Property<int> MaxGroupCount => Property<int>(optional: true);

        /// <summary>Specifies the property for operator.</summary>
        public DropDownListModel OperatorModel => LiveObject<DropDownListModel>(optional: true, nullable: true);

        /// <summary>When set to true, the user interactions on the component are disabled.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>Defines rules in the QueryBuilder.</summary>
        public RuleModel Rule => LiveObject<RuleModel>(optional: true);

        /// <summary>Specifies the separator string for column.</summary>
        public Property<string> Separator => Property<string>(optional: true);

        /// <summary>Specifies the showButtons settings of the query builder component.</summary>
        public ShowButtonsModel ShowButtons => LiveObject<ShowButtonsModel>(optional: true);

        /// <summary>Specifies the sort direction of the field names.</summary>
        public Property<FusionQueryBuilderSortDirection> SortDirection => Property<FusionQueryBuilderSortDirection>(optional: true);

        /// <summary>Shows or hides the filtered query.</summary>
        public Property<bool> SummaryView => Property<bool>(optional: true);

        /// <summary>Specifies the property for value.</summary>
        public ValueModelObject ValueModel => LiveObject<ValueModelObject>(optional: true, nullable: true);

        /// <summary>Specifies the width of the query builder.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>Interface for a class DropDownList.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "DropDownListModel")]
    public sealed class DropDownListModel : JsObject
    {
        /// <summary>Accepts the template and assigns it to the popup list content of the component when the data fetch request from the remote server fails.</summary>
        public WriteOnly<string> ActionFailureTemplate => WriteOnly<string>(optional: true);

        /// <summary>When allowFiltering is set to true, show the filter bar (search box) of the component.</summary>
        public Property<bool> AllowFiltering => Property<bool>(optional: true);

        /// <summary>Defines whether the object binding is allowed or not in the component.</summary>
        public Property<bool> AllowObjectBinding => Property<bool>(optional: true);

        /// <summary>Gets or sets a value that indicates whether the DropDownList popup can be resized.</summary>
        public Property<bool> AllowResize => Property<bool>(optional: true);

        /// <summary>Sets CSS classes to the root element of the component that allows customization of appearance.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Accepts the list items either through local or remote service and binds it to the component.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies the delay time in milliseconds for filtering operations.</summary>
        public Property<double> DebounceDelay => Property<double>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines whether to enable virtual scrolling in the component.</summary>
        public Property<bool> EnableVirtualization => Property<bool>(optional: true);

        /// <summary>Specifies a value that indicates whether the component is enabled or not.</summary>
        public Property<bool> Enabled => Property<bool>(optional: true);

        /// <summary>The fields property maps the columns of the data table and binds the data to the component.</summary>
        public FieldSettingsModel Fields => LiveObject<FieldSettingsModel>(optional: true);

        /// <summary>Accepts the value to be displayed as a watermark text on the filter bar.</summary>
        public Property<string?> FilterBarPlaceholder => Property<string?>(optional: true);

        /// <summary>Determines on which filter type, the component needs to be considered on search action.</summary>
        public Property<FusionQueryBuilderFilterType> FilterType => Property<FusionQueryBuilderFilterType>(optional: true);

        /// <summary>Specifies whether to display the floating label above the input element.</summary>
        public Property<FusionQueryBuilderFloatLabelType> FloatLabelType => Property<FusionQueryBuilderFloatLabelType>(optional: true);

        /// <summary>Accepts the template design and assigns it to the footer container of the popup list.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template design and assigns it to the group headers present in the popup list.</summary>
        public WriteOnly<string> GroupTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template design and assigns it to the header container of the popup list.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template design and assigns it to the header container of the popup list. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<HeaderTemplateArgs, string>(name: "headerTemplate", optional: true);

        /// <summary>Allows additional HTML attributes such as title, name, etc., and accepts n number of attributes in a key-value pair format.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>ignoreAccent set to true, then ignores the diacritic characters or accents when filtering.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>When set to ‘false’, consider the case-sensitive on performing the search to find suggestions.</summary>
        public Property<bool> IgnoreCase => Property<bool>(optional: true);

        /// <summary>Gets or sets the index of the selected item in the component.</summary>
        public Property<int?> Index => Property<int?>(optional: true);

        /// <summary>Defines whether the popup opens in fullscreen mode on mobile devices when filtering is enabled.</summary>
        public Property<bool> IsDeviceFullScreen => Property<bool>(optional: true);

        /// <summary>Accepts the template design and assigns it to each list item present in the popup.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Accepts the template design and assigns it to popup list of component when no data is available on the component.</summary>
        public WriteOnly<string> NoRecordsTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies a short hint that describes the expected value of the DropDownList component.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);

        /// <summary>Specifies the height of the popup list.</summary>
        public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight", optional: true);

        /// <summary>Specifies the height of the popup list.</summary>
        public WriteOnly<string> PopupHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the width of the popup list.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>Specifies the width of the popup list.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);

        /// <summary>Accepts the external Query that execute along with data processing.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>When set to true, the user interactions on the component are disabled.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>Specifies whether to show or hide the clear button.</summary>
        public Property<bool> ShowClearButton => Property<bool>(optional: true);

        /// <summary>Specifies the sortOrder to sort the data source.</summary>
        public Property<FusionQueryBuilderSortOrder?> SortOrder => Property<FusionQueryBuilderSortOrder?>(optional: true);

        /// <summary>Gets or sets the display text of the selected item in the component.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Accepts the template design and assigns it to the selected list item in the input element of the component.</summary>
        public WriteOnly<string> ValueTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the width of the component.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the component.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>specifies the z-index value of the component popup element.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for module declaration.</summary>
    [Mirrors("@syncfusion/ej2-base", "ModuleDeclaration")]
    public sealed class ModuleDeclaration : JsObject
    {
        /// <summary>Specifies whether it is a property or not.</summary>
        public Property<bool> IsProperty => Property<bool>(optional: true);

        /// <summary>Specifies the member for module declaration.</summary>
        public Property<string> Member => Property<string>();

        /// <summary>Specifies the name for module declaration.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Rule.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "RuleModel")]
    public sealed class RuleModel : JsObject
    {
        /// <summary>Specifies the condition value in group.</summary>
        public Property<string?> Condition => Property<string?>(optional: true);

        /// <summary>Specifies the field value in group.</summary>
        public Property<string?> Field => Property<string?>(optional: true);

        /// <summary>Specifies whether rule is locked or not.</summary>
        public Property<bool?> IsLocked => Property<bool?>(optional: true);

        /// <summary>Specifies the label value in group.</summary>
        public Property<string?> Label => Property<string?>(optional: true);

        /// <summary>Specifies whether not condition is true/false.</summary>
        public Property<bool> Not => Property<bool>(optional: true);

        /// <summary>Specifies the operator value in group.</summary>
        public Property<string?> Operator => Property<string?>(optional: true);

        /// <summary>Specifies the rules in group.</summary>
        public LiveObjects<RuleModel> Rules => LiveObjects<RuleModel>(optional: true);

        /// <summary>Specifies the type value in group.</summary>
        public Property<string?> Type => Property<string?>(optional: true);
    }

    /// <summary>Interface for rule change event arguments.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "RuleChangeEventArgs")]
    public sealed class RuleChangeEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's previousRule.</summary>
        public RuleModel PreviousRule => LiveObject<RuleModel>(optional: true);

        /// <summary>Mirrors EJ2's rule.</summary>
        public RuleModel Rule => LiveObject<RuleModel>();

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ShowButtons.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "ShowButtonsModel")]
    public sealed class ShowButtonsModel : JsObject
    {
        /// <summary>Specifies the boolean value in ruleDelete that the enable/disable the buttons in rule.</summary>
        public Property<bool> CloneGroup => Property<bool>(optional: true);

        /// <summary>Specifies the boolean value in ruleDelete that the enable/disable the buttons in rule.</summary>
        public Property<bool> CloneRule => Property<bool>(optional: true);

        /// <summary>Specifies the boolean value in groupDelete that the enable/disable the buttons in group.</summary>
        public Property<bool> GroupDelete => Property<bool>(optional: true);

        /// <summary>Specifies the boolean value in groupInsert that the enable/disable the buttons in group.</summary>
        public Property<bool> GroupInsert => Property<bool>(optional: true);

        /// <summary>Specifies the boolean value in ruleDelete that the enable/disable the buttons in rule.</summary>
        public Property<bool> LockGroup => Property<bool>(optional: true);

        /// <summary>Specifies the boolean value in ruleDelete that the enable/disable the buttons in rule.</summary>
        public Property<bool> LockRule => Property<bool>(optional: true);

        /// <summary>Specifies the boolean value in ruleDelete that the enable/disable the buttons in rule.</summary>
        public Property<bool> RuleDelete => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Value.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "ValueModel")]
    public sealed class ValueModelObject : JsObject
    {
        /// <summary>Specifies the property for DatePicker value.</summary>
        public DatePickerModel DatePickerModel => LiveObject<DatePickerModel>(optional: true, nullable: true);

        /// <summary>Specifies the property for MultiSelect value.</summary>
        public MultiSelectModel MultiSelectModel => LiveObject<MultiSelectModel>(optional: true, nullable: true);

        /// <summary>Specifies the property for NumericTextBox value.</summary>
        public NumericTextBoxModel NumericTextBoxModel => LiveObject<NumericTextBoxModel>(optional: true, nullable: true);

        /// <summary>Specifies the RadioButton value.</summary>
        public RadioButtonModel RadioButtonModel => LiveObject<RadioButtonModel>(optional: true, nullable: true);

        /// <summary>Specifies the TextBox value.</summary>
        public TextBoxModel TextBoxModel => LiveObject<TextBoxModel>(optional: true, nullable: true);
    }

    /// <summary>What EJ2 passes or holds as QueryBuilder.ActionEventArgs.fields.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "QueryBuilder.ActionEventArgs.fields")]
    public sealed class ActionEventArgsFields : JsObject
    {
        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>Defines the validation of Query Builder.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "Validation")]
    public sealed class Validation : JsObject
    {
        /// <summary>Specifies whether the value is required or not.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Specifies the maximum value in textbox validation.</summary>
        public Property<double> Max => Property<double>(optional: true);

        /// <summary>Specifies the minimum value in textbox validation.</summary>
        public Property<double> Min => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as QueryBuilder.headerTemplate.rule.</summary>
    [Mirrors("@syncfusion/ej2-querybuilder", "QueryBuilder.headerTemplate.rule")]
    public sealed class HeaderTemplateArgsRule : JsObject
    {
        /// <summary>Gets condition, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Condition => Property<string>();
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

    /// <summary>Interface for a class DatePicker.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "DatePickerModel")]
    public sealed class DatePickerModel : JsObject
    {
        /// <summary>&gt; Support for allowEdit has been provided from [v16.2.46](https://ej2.syncfusion.com/angular/documentation/release-notes/16.2.46/#datepicker).</summary>
        public Property<bool> AllowEdit => Property<bool>(optional: true);

        /// <summary>Gets or sets the Calendar's Type like gregorian or islamic.</summary>
        public Property<FusionQueryBuilderCalendarType> CalendarMode => Property<FusionQueryBuilderCalendarType>(optional: true);

        /// <summary>Specifies the root CSS class of the DatePicker that allows to customize the appearance by overriding the styles.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Specifies the format of the day that to be displayed in header.</summary>
        public Property<FusionQueryBuilderDayHeaderFormats> DayHeaderFormat => Property<FusionQueryBuilderDayHeaderFormats>(optional: true);

        /// <summary>Sets the maximum level of view such as month, year, and decade in the Calendar.</summary>
        public Property<FusionQueryBuilderCalendarView> Depth => Property<FusionQueryBuilderCalendarView>(optional: true);

        /// <summary>Specifies whether it is a masked datepicker or not.</summary>
        public Property<bool> EnableMask => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Specifies the component to be disabled or not.</summary>
        public Property<bool> Enabled => Property<bool>(optional: true);

        /// <summary>Gets or sets the Calendar's first day of the week.</summary>
        public Property<double> FirstDayOfWeek => Property<double>(optional: true);

        /// <summary>Specifies the placeholder text to be floated.</summary>
        public Property<FusionQueryBuilderFloatLabelType> FloatLabelType => Property<FusionQueryBuilderFloatLabelType>(optional: true);

        /// <summary>Specifies the format of the value that to be displayed in component.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Specifies the format of the value that to be displayed in component.</summary>
        public WriteOnly<FusionQueryBuilderCalendarsFormatObject?> FormatObject => WriteOnly<FusionQueryBuilderCalendarsFormatObject?>(name: "format", optional: true);

        /// <summary>Specifies the component popup display full screen in mobile devices.</summary>
        public Property<bool> FullScreenMode => Property<bool>(optional: true);

        /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Specifies an array of acceptable date input formats for parsing user input.</summary>
        public Property<IReadOnlyList<string>?> InputFormats => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Specifies an array of acceptable date input formats for parsing user input.</summary>
        public WriteOnly<IReadOnlyList<FusionQueryBuilderCalendarsFormatObject>?> InputFormatsObjects => WriteOnly<IReadOnlyList<FusionQueryBuilderCalendarsFormatObject>?>(name: "inputFormats", optional: true);

        /// <summary>Customizes the key actions in DatePicker.</summary>
        public Property<IReadOnlyDictionary<string, string>?> KeyConfigs => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder to be displayed on masked datepicker.</summary>
        public MaskPlaceholderModel MaskPlaceholder => LiveObject<MaskPlaceholderModel>(optional: true);

        /// <summary>Gets or sets the maximum date that can be selected in the Calendar.</summary>
        public Property<DateTime> Max => Property<DateTime>(optional: true);

        /// <summary>Gets or sets the minimum date that can be selected in the Calendar.</summary>
        public Property<DateTime> Min => Property<DateTime>(optional: true);

        /// <summary>By default, the popup opens while clicking on the datepicker icon.</summary>
        public Property<bool> OpenOnFocus => Property<bool>(optional: true);

        /// <summary>Specifies the placeholder text that displayed in textbox.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);

        /// <summary>Specifies the component in readonly state.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>By default, the date value will be processed based on system time zone.</summary>
        public Property<double?> ServerTimezoneOffset => Property<double?>(optional: true);

        /// <summary>Specifies whether to show or hide the clear icon in textbox.</summary>
        public Property<bool> ShowClearButton => Property<bool>(optional: true);

        /// <summary>Specifies whether the today button is to be displayed or not.</summary>
        public Property<bool> ShowTodayButton => Property<bool>(optional: true);

        /// <summary>Specifies the initial view of the Calendar when it is opened.</summary>
        public Property<FusionQueryBuilderCalendarView> Start => Property<FusionQueryBuilderCalendarView>(optional: true);

        /// <summary>Specifies the component to act as strict.</summary>
        public Property<bool> StrictMode => Property<bool>(optional: true);

        /// <summary>Gets or sets the selected date of the Calendar.</summary>
        public Property<DateTime?> Value => Property<DateTime?>(optional: true);

        /// <summary>Determines whether the week number of the year is to be displayed in the calendar or not.</summary>
        public Property<bool> WeekNumber => Property<bool>(optional: true);

        /// <summary>Specifies the rule for defining the first week of the year.</summary>
        public Property<FusionQueryBuilderWeekRule> WeekRule => Property<FusionQueryBuilderWeekRule>(optional: true);

        /// <summary>Specifies the width of the DatePicker component.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the DatePicker component.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>specifies the z-index value of the datePicker popup element.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for a class MultiSelect.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MultiSelectModel")]
    public sealed class MultiSelectModel : JsObject
    {
        /// <summary>Accepts the template and assigns it to the popup list content of the MultiSelect component when the data fetch request from the remote server fails.</summary>
        public WriteOnly<string> ActionFailureTemplate => WriteOnly<string>(optional: true);

        /// <summary>By default, the typed value is converting into chip or update as value of the component when you press the enter key or select from the popup.</summary>
        public Property<bool> AddTagOnBlur => Property<bool>(optional: true);

        /// <summary>Allows user to add a [custom value](../../multi-select/custom-value), the value which is not present in the suggestion list.</summary>
        public Property<bool> AllowCustomValue => Property<bool>(optional: true);

        /// <summary>To enable the filtering option in this component.</summary>
        public Property<bool?> AllowFiltering => Property<bool?>(optional: true);

        /// <summary>Defines whether the object binding is allowed or not in the component.</summary>
        public Property<bool> AllowObjectBinding => Property<bool>(optional: true);

        /// <summary>Gets or sets a value that indicates whether the Multiselect popup can be resized.</summary>
        public Property<bool> AllowResize => Property<bool>(optional: true);

        /// <summary>By default, the multiselect component fires the change event while focus out the component.</summary>
        public Property<bool> ChangeOnBlur => Property<bool>(optional: true);

        /// <summary>Based on the property, when item get select popup visibility state will changed.</summary>
        public Property<bool> ClosePopupOnSelect => Property<bool>(optional: true);

        /// <summary>Sets the CSS classes to root element of this component which helps to customize the complete styles.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Accepts the list items either through local or remote service and binds it to the MultiSelect component.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies the delay time in milliseconds for filtering operations.</summary>
        public Property<double> DebounceDelay => Property<double>(optional: true);

        /// <summary>Sets the delimiter character for 'default' and 'delimiter' visibility modes.</summary>
        public Property<string> DelimiterChar => Property<string>(optional: true);

        /// <summary>Specifies a Boolean value that indicates the whether the grouped list items are allowed to check by checking the group header in checkbox mode.</summary>
        public Property<bool> EnableGroupCheckBox => Property<bool>(optional: true);

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting MultiSelect component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Reorder the selected items in popup visibility state.</summary>
        public Property<bool> EnableSelectionOrder => Property<bool>(optional: true);

        /// <summary>Defines whether to enable virtual scrolling in the component.</summary>
        public Property<bool> EnableVirtualization => Property<bool>(optional: true);

        /// <summary>Specifies a value that indicates whether the MultiSelect component is enabled or not.</summary>
        public Property<bool> Enabled => Property<bool>(optional: true);

        /// <summary>The fields property maps the columns of the data table and binds the data to the component.</summary>
        public FieldSettingsModel Fields => LiveObject<FieldSettingsModel>(optional: true);

        /// <summary>Accepts the value to be displayed as a watermark text on the filter bar.</summary>
        public Property<string?> FilterBarPlaceholder => Property<string?>(optional: true);

        /// <summary>Determines on which filter type, the MultiSelect component needs to be considered on search action.</summary>
        public Property<FusionQueryBuilderFilterType> FilterType => Property<FusionQueryBuilderFilterType>(optional: true);

        /// <summary>Specifies whether to display the floating label above the input element.</summary>
        public Property<FusionQueryBuilderFloatLabelType> FloatLabelType => Property<FusionQueryBuilderFloatLabelType>(optional: true);

        /// <summary>Accepts the template design and assigns it to the footer container of the popup list.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template design and assigns it to the group headers present in the MultiSelect popup list.</summary>
        public WriteOnly<string> GroupTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template design and assigns it to the header container of the popup list.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Accepts the template design and assigns it to the header container of the popup list. EJ2 renders the callback's answer as HTML, not as text.</summary>
        public Callback<HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<HeaderTemplateArgs, string>(name: "headerTemplate", optional: true);

        /// <summary>Hides the selected item from the list item.</summary>
        public Property<bool> HideSelectedItem => Property<bool>(optional: true);

        /// <summary>Gets or sets the additional attribute to HtmlAttributes property in MultiSelect, which helps to add attribute like title, name etc, input should be key value pair.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>ignoreAccent set to true, then ignores the diacritic characters or accents when filtering.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>Sets [case sensitive](../../multi-select/filtering/#case-sensitive-filtering) option for filter operation.</summary>
        public Property<bool> IgnoreCase => Property<bool>(optional: true);

        /// <summary>Defines whether the popup opens in fullscreen mode on mobile devices when filtering is enabled.</summary>
        public Property<bool> IsDeviceFullScreen => Property<bool>(optional: true);

        /// <summary>Accepts the template design and assigns it to each list item present in the popup.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Sets limitation to the value selection.</summary>
        public Property<double> MaximumSelectionLength => Property<double>(optional: true);

        /// <summary>configures visibility mode for component interaction.</summary>
        public Property<FusionQueryBuilderMode> Mode => Property<FusionQueryBuilderMode>(optional: true);

        /// <summary>Accepts the template design and assigns it to popup list of MultiSelect component when no data is available on the component.</summary>
        public WriteOnly<string> NoRecordsTemplate => WriteOnly<string>(optional: true);

        /// <summary>Whether to automatically open the popup when the control is clicked.</summary>
        public Property<bool> OpenOnClick => Property<bool>(optional: true);

        /// <summary>Gets or sets the placeholder in the component to display the given information in input when no item selected.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);

        /// <summary>Gets or sets the height of the popup list.</summary>
        public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight", optional: true);

        /// <summary>Gets or sets the height of the popup list.</summary>
        public WriteOnly<string> PopupHeight => WriteOnly<string>(optional: true);

        /// <summary>Gets or sets the width of the popup list and percentage values has calculated based on input width.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>Gets or sets the width of the popup list and percentage values has calculated based on input width.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);

        /// <summary>Accepts the external Query which will execute along with the data processing in MultiSelect.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Gets or sets the readonly to input or not.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>Specifies the selectAllText to be displayed on the component.</summary>
        public Property<string> SelectAllText => Property<string>(optional: true);

        /// <summary>Enables close icon with the each selected item.</summary>
        public Property<bool> ShowClearButton => Property<bool>(optional: true);

        /// <summary>Allows you to either show or hide the DropDown button on the component.</summary>
        public Property<bool> ShowDropDownIcon => Property<bool>(optional: true);

        /// <summary>Allows you to either show or hide the selectAll option on the component.</summary>
        public Property<bool> ShowSelectAll => Property<bool>(optional: true);

        /// <summary>Specifies the sortOrder to sort the data source.</summary>
        public Property<FusionQueryBuilderSortOrder?> SortOrder => Property<FusionQueryBuilderSortOrder?>(optional: true);

        /// <summary>Selects the list item which maps the data text field in the component.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Specifies the UnSelectAllText to be displayed on the component.</summary>
        public Property<string> UnSelectAllText => Property<string>(optional: true);

        /// <summary>Accepts the template design and assigns it to the selected list item in the input element of the component.</summary>
        public WriteOnly<string> ValueTemplate => WriteOnly<string>(optional: true);

        /// <summary>Gets or sets the width of the component.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Gets or sets the width of the component.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>specifies the z-index value of the component popup element.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for a class NumericTextBox.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "NumericTextBoxModel")]
    public sealed class NumericTextBoxModel : JsObject
    {
        /// <summary>Gets or sets a value indicating whether the mouse wheel interaction is enabled for incrementing or decrementing the value in the NumericTextBox component.</summary>
        public Property<bool> AllowMouseWheel => Property<bool>(optional: true);

        /// <summary>Specifies the HTML template string for custom elements to append to the NumericTextBox input.</summary>
        public WriteOnly<string> AppendTemplate => WriteOnly<string>(optional: true);

        /// <summary>Gets or Sets the CSS classes to root element of the NumericTextBox which helps to customize the complete UI styles for the NumericTextBox component.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Specifies the currency code to use in currency formatting.</summary>
        public Property<string?> Currency => Property<string?>(optional: true);

        /// <summary>Specifies the number precision applied to the textbox value when the NumericTextBox is focused.</summary>
        public Property<double?> Decimals => Property<double?>(optional: true);

        /// <summary>Enable or disable persisting NumericTextBox state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Sets a value that enables or disables the NumericTextBox control.</summary>
        public Property<bool> Enabled => Property<bool>(optional: true);

        /// <summary>The placeholder acts as a label and floats above the NumericTextBox based on the below values.</summary>
        public Property<FusionQueryBuilderFloatLabelType> FloatLabelType => Property<FusionQueryBuilderFloatLabelType>(optional: true);

        /// <summary>Specifies the number format that indicates the display format for the value of the NumericTextBox.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Specifies a maximum value that is allowed a user can enter.</summary>
        public Property<double?> Max => Property<double?>(optional: true);

        /// <summary>Specifies a minimum value that is allowed a user can enter.</summary>
        public Property<double?> Min => Property<double?>(optional: true);

        /// <summary>Gets or sets the string shown as a hint/placeholder when the NumericTextBox is empty.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);

        /// <summary>Specifies the HTML template string for custom elements to prepend to the NumericTextBox input.</summary>
        public WriteOnly<string> PrependTemplate => WriteOnly<string>(optional: true);

        /// <summary>Sets a value that enables or disables the readonly state on the NumericTextBox.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>Specifies whether to show or hide the clear icon.</summary>
        public Property<bool> ShowClearButton => Property<bool>(optional: true);

        /// <summary>Specifies whether the up and down spin buttons should be displayed in NumericTextBox.</summary>
        public Property<bool> ShowSpinButton => Property<bool>(optional: true);

        /// <summary>Specifies the incremental or decremental step size for the NumericTextBox.</summary>
        public Property<double> Step => Property<double>(optional: true);

        /// <summary>Specifies a value that indicates whether the NumericTextBox control allows the value for the specified range.</summary>
        public Property<bool> StrictMode => Property<bool>(optional: true);

        /// <summary>Specifies whether the decimals length should be restricted during typing.</summary>
        public Property<bool> ValidateDecimalOnType => Property<bool>(optional: true);

        /// <summary>Sets the value of the NumericTextBox.</summary>
        public Property<double?> Value => Property<double?>(optional: true);

        /// <summary>Specifies the width of the NumericTextBox.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the NumericTextBox.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class RadioButton.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "RadioButtonModel")]
    public sealed class RadioButtonModel : JsObject
    {
        /// <summary>Specifies a value that indicates whether the RadioButton is checked or not.</summary>
        public Property<bool> Checked => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space in the RadioButton element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the RadioButton is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Radio Button component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the caption for the RadioButton, that describes the purpose of the RadioButton.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Positions label before/after the RadioButton.</summary>
        public Property<FusionQueryBuilderRadioLabelPosition> LabelPosition => Property<FusionQueryBuilderRadioLabelPosition>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Defines name attribute for the RadioButton.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines value attribute for the RadioButton.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>Interface for a class TextBox.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "TextBoxModel")]
    public sealed class TextBoxModel : JsObject
    {
        /// <summary>Specifies the HTML template string for custom elements to append to the TextBox input.</summary>
        public WriteOnly<string> AppendTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies whether the browser is allow to automatically enter or select a value for the textbox.</summary>
        public Property<string> Autocomplete => Property<string>(optional: true);

        /// <summary>Specifies the CSS class value that is appended to wrapper of Textbox.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Enable or disable persisting TextBox state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Specifies a Boolean value that indicates whether the TextBox allow user to interact with it.</summary>
        public Property<bool> Enabled => Property<bool>(optional: true);

        /// <summary>Specifies the floating label behavior of the TextBox that the placeholder text floats above the TextBox based on the below values.</summary>
        public Property<FusionQueryBuilderFloatLabelType> FloatLabelType => Property<FusionQueryBuilderFloatLabelType>(optional: true);

        /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Specifies a boolean value that enable or disable the multiline on the TextBox.</summary>
        public Property<bool> Multiline => Property<bool>(optional: true);

        /// <summary>Specifies the text that is shown as a hint/placeholder until the user focus or enter a value in Textbox.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);

        /// <summary>Specifies the HTML template string for custom elements to prepend to the TextBox input.</summary>
        public WriteOnly<string> PrependTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the boolean value whether the TextBox allows user to change the text.</summary>
        public Property<bool> Readonly => Property<bool>(optional: true);

        /// <summary>Specifies a Boolean value that indicates whether the clear button is displayed in Textbox.</summary>
        public Property<bool> ShowClearButton => Property<bool>(optional: true);

        /// <summary>Specifies the behavior of the TextBox such as text, password, email, etc.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Sets the content of the TextBox.</summary>
        public Property<string?> Value => Property<string?>(optional: true);

        /// <summary>Specifies the width of the Textbox component.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Textbox component.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class MaskPlaceholder.</summary>
    [Mirrors("@syncfusion/ej2-calendars", "MaskPlaceholderModel")]
    public sealed class MaskPlaceholderModel : JsObject
    {
        /// <summary>Specifies the mask placeholder value for day section.</summary>
        public Property<string> Day => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for day of the week section.</summary>
        public Property<string> DayOfTheWeek => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for hour section.</summary>
        public Property<string> Hour => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for minute section.</summary>
        public Property<string> Minute => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for month section.</summary>
        public Property<string> Month => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for second section.</summary>
        public Property<string> Second => Property<string>(optional: true);

        /// <summary>Specifies the mask placeholder value for year section.</summary>
        public Property<string> Year => Property<string>(optional: true);
    }
}

/// <summary>A value EJ2 takes or answers as FormatObject, built in C#.</summary>
[Mirrors("@syncfusion/ej2-calendars", "FormatObject")]
public sealed class FusionQueryBuilderCalendarsFormatObject
{
    /// <summary>Specifies the format in which the date format will process.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionQueryBuilderDateFormatOptions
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

/// <summary>A value EJ2 takes or answers as FormatObject, built in C#.</summary>
[Mirrors("@syncfusion/ej2-querybuilder", "FormatObject")]
public sealed class FusionQueryBuilderFormatObject
{
    /// <summary>Specifies the format in which the date format will process.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionQueryBuilderNumberFormatOptions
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

/// <summary>Interface for a class Rule.</summary>
[Mirrors("@syncfusion/ej2-querybuilder", "RuleModel")]
public sealed class FusionQueryBuilderRuleModel
{
    /// <summary>Specifies the condition value in group.</summary>
    [JsonPropertyName("condition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Condition { get; init; }

    /// <summary>Specifies the field value in group.</summary>
    [JsonPropertyName("field")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { get; init; }

    /// <summary>Specifies whether rule is locked or not.</summary>
    [JsonPropertyName("isLocked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsLocked { get; init; }

    /// <summary>Specifies the label value in group.</summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }

    /// <summary>Specifies whether not condition is true/false.</summary>
    [JsonPropertyName("not")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Not { get; init; }

    /// <summary>Specifies the operator value in group.</summary>
    [JsonPropertyName("operator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Operator { get; init; }

    /// <summary>Specifies the type value in group.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderCalendarType>))]
public enum FusionQueryBuilderCalendarType
{
    /// <summary>EJ2's Gregorian.</summary>
    [JsonStringEnumMemberName("Gregorian")]
    Gregorian,

    /// <summary>EJ2's Islamic.</summary>
    [JsonStringEnumMemberName("Islamic")]
    Islamic,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderCalendarView>))]
public enum FusionQueryBuilderCalendarView
{
    /// <summary>EJ2's Decade.</summary>
    [JsonStringEnumMemberName("Decade")]
    Decade,

    /// <summary>EJ2's Month.</summary>
    [JsonStringEnumMemberName("Month")]
    Month,

    /// <summary>EJ2's Year.</summary>
    [JsonStringEnumMemberName("Year")]
    Year,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderDayHeaderFormats>))]
public enum FusionQueryBuilderDayHeaderFormats
{
    /// <summary>EJ2's Abbreviated.</summary>
    [JsonStringEnumMemberName("Abbreviated")]
    Abbreviated,

    /// <summary>EJ2's Narrow.</summary>
    [JsonStringEnumMemberName("Narrow")]
    Narrow,

    /// <summary>EJ2's Short.</summary>
    [JsonStringEnumMemberName("Short")]
    Short,

    /// <summary>EJ2's Wide.</summary>
    [JsonStringEnumMemberName("Wide")]
    Wide,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderDisplayMode>))]
public enum FusionQueryBuilderDisplayMode
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderFieldMode>))]
public enum FusionQueryBuilderFieldMode
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's DropdownTree.</summary>
    [JsonStringEnumMemberName("DropdownTree")]
    DropdownTree,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderFilterType>))]
public enum FusionQueryBuilderFilterType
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderFloatLabelType>))]
public enum FusionQueryBuilderFloatLabelType
{
    /// <summary>EJ2's Always.</summary>
    [JsonStringEnumMemberName("Always")]
    Always,

    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Never.</summary>
    [JsonStringEnumMemberName("Never")]
    Never,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderMode>))]
public enum FusionQueryBuilderMode
{
    /// <summary>EJ2's Box.</summary>
    [JsonStringEnumMemberName("Box")]
    Box,

    /// <summary>EJ2's CheckBox.</summary>
    [JsonStringEnumMemberName("CheckBox")]
    CheckBox,

    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Delimiter.</summary>
    [JsonStringEnumMemberName("Delimiter")]
    Delimiter,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderRadioLabelPosition>))]
public enum FusionQueryBuilderRadioLabelPosition
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderSortDirection>))]
public enum FusionQueryBuilderSortDirection
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderSortOrder>))]
public enum FusionQueryBuilderSortOrder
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionQueryBuilderWeekRule>))]
public enum FusionQueryBuilderWeekRule
{
    /// <summary>EJ2's FirstDay.</summary>
    [JsonStringEnumMemberName("FirstDay")]
    FirstDay,

    /// <summary>EJ2's FirstFourDayWeek.</summary>
    [JsonStringEnumMemberName("FirstFourDayWeek")]
    FirstFourDayWeek,

    /// <summary>EJ2's FirstFullWeek.</summary>
    [JsonStringEnumMemberName("FirstFullWeek")]
    FirstFullWeek,
}
