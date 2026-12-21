# ExtScriptCompilerJP — Installation and updates

[Contents](index.md) · [Product](../../README.md) · [Русский](../ru/installation.md)

ExtScriptCompilerJP 6.5.0.1 requires Rapid SCADA 6 Administrator for Windows with .NET Desktop Runtime 10.

1. Find the ExtScriptCompilerJP package for your version of Administrator in [GitHub Releases](https://github.com/JurasskPark/RapidScada_v6/releases?q=ExtScriptCompilerJP).
2. Close Administrator. Copy the contents of `SCADA\ScadaAdmin` from the archive into your Administrator directory, for example `C:\Program Files\SCADA\ScadaAdmin`. Merge the `Lib` and `Lang` folders, keeping all subfolders and files from other extensions.
3. Start Administrator. If the command is missing, open **Tools → Options** and go to the extensions tab. Select `ExtScriptCompilerJP` under **Unused extensions**, click **Activate**, save the settings and restart Administrator.
4. Open **Tools → Script Compiler** and [try the example](quick-start.md).

## If the editor opens but F5 or F6 fails

Check that you copied both `Lib\ExtScriptCompilerJP.dll` and the entire `Lib\ExtScriptCompilerJP` folder, including **Worker**. Keep `Worker\ExtScriptCompilerJP.Worker.exe` together with its DLL and JSON files. The editor starts this process automatically for each check. You do not need to run it manually.

When updating, use all files from a single package.
