# Alis.Reactive.Native

## The standard

- A slice is one folder named for its class, `Native` and what it renders: the declaration, the render helper and
  its TypeScript.
- The text box is the exemplar: its declaration is `NativeComponents/NativeTextBox/NativeTextBox.cs`, and its render
  helpers with their builder are `NativeComponents/NativeTextBox/NativeTextBoxHtml.cs`. A member that differs by host is
  in the slice's host file (`NativeComponents/NativeDropDown/NativeDropDownHtml.Net10.cs` holds the drop-down's `Items`,
  MVC's own options).
