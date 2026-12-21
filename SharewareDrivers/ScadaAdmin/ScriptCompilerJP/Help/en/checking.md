# ExtScriptCompilerJP — Testing methods

[Contents](index.md) · [Product](../../README.md) · [Русский](../ru/checking.md)

## F5 — compile

Press **F5**. If compilation fails, open **Diagnostics**, fix the code and press **F5** again. The editor restores the arguments you entered for the same method overload in the current document.

## F6 — run a method

On the **Method** tab, select a method and enter its input arguments. Leave `out` parameters blank.

- For a direct call, clear **Formula channel**.
- If the method uses `CnlVal` or `CnlStat`, select **Formula channel** and enter a positive channel number. For a project script, use an existing project channel.
- Enter **Initial value** and **Status** (0 to 65535) together. If both fields are blank, the editor requests current data from the source selected in **Settings**. This can be a current archive file or SCADA Server.

Press **F6**. The **Result** tab shows the return value and output parameters. In formula mode it shows the channel number, value and status. Press **Esc** to cancel. The editor stops a check if it takes longer than 30 seconds.

## Compare two samples

If a method needs a previous sample, open the **History** tab. Enter timestamps in UTC. The following samples are one minute apart.

| Sample | Value | Status | Time (UTC) |
| --- | ---: | ---: | --- |
| Current | 16 | 1 | `2026-12-20 12:01:00` |
| Previous | 12 | 1 | `2026-12-20 12:00:00` |

Enter the current value and status on the **Method** tab. On the **History** tab, enter the current timestamp and all three fields for the previous sample. The previous timestamp must be earlier than the current one.

## Compare results with SCADA Server

- Use the same scripts, arguments and channel data. **Result · Custom profile** means the imports or libraries differ from the server defaults. Review the **Namespaces** and **Libraries** tabs.
- `Timestamp` is the UTC time at which the calculation starts. The time entered on the **History** tab belongs to the channel sample.
- Each press of **F6** starts a new calculation. A counter that retains state between server cycles starts over on each check.
- In the editor, `SetCnlData` changes only the local data for the current check. Run only scripts you trust.

[Try a worked example](quick-start.md) · [Check the installation](installation.md)
