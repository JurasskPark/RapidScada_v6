# ExtScriptCompilerJP — Using the editor

[Contents](index.md) · [Product](../../README.md) · [Русский](../ru/overview.md)

Choose **Tools → Script Compiler** in Rapid SCADA Administrator. If a project is open, you will see the **Project scripts** window. With no project open, you go straight to the file editor.

[![Project scripts and the Work with a separate file button](../../Source/ExtScriptCompilerJP-6.5.0.1-Scripts-EN.png)](../../Source/ExtScriptCompilerJP-6.5.0.1-Scripts-EN.png)

## Project scripts

- **Add** opens a new script. Enter a name and code, and optionally a description.
- **Edit** opens the selected script. **Save** writes the changes to the project’s script table.
- **Delete** asks for confirmation before removing the selected entry.

The editor includes the other project scripts when compiling. If another window has changed the table, compare the versions and reopen the script list before saving.

## Separate files

Click **Work with a separate file**, then choose **File → Load script**. **Save** writes the code to the file and leaves the project’s script table unchanged.

If the file on disk changes, the editor lets you save a copy under another name, reload the file from disk or keep editing. Reloading discards unsaved edits.

## Working with code

Press **Ctrl+Space** for code completion. Use **Format script** to format the code. Press **F5** to compile and **F6** to run a method.

[Testing methods](checking.md) · [Tank level example](quick-start.md)
