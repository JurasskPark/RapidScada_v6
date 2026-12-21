# ExtScriptCompilerJP — Tank level example

[Contents](index.md) · [Product](../../README.md) · [Русский](../ru/quick-start.md)

The `TankLevel` method converts a 4–20 mA sensor signal to metres and returns the fill percentage through `fillPercent`. With the default settings, you can enter the data by hand. You can run this example without connecting to a server or changing a project.

## Reproduce the screenshot

1. Save [TankLevel.cs](../../Examples/TankLevel.cs) to disk. On GitHub, open the file and click **Download raw file**.
2. In Administrator, choose **Tools → Script Compiler**. If the **Project scripts** window opens, click **Work with a separate file**.
3. Choose **File → Load script**, open `TankLevel.cs` and press **F5**.
4. On the **Method** tab, select `TankLevel`. Set `heightMeters = 9` and leave `fillPercent` blank. The method sets this output parameter when it runs.
5. Select **Formula channel**. Enter channel number `101`, initial value `16` and status `1`. Leave the **History** tab blank.
6. Press **F6** and open the **Result** tab.

The fraction of the tank filled is `(16 − 4) / (20 − 4) = 0.75`. For a 9 m tank the water level is **6.75 m**. The method preserves the input status of `1` and returns `fillPercent = 75`.

[![TankLevel inputs and result](../../Source/ExtScriptCompilerJP-6.5.0.1-EN.png)](../../Source/ExtScriptCompilerJP-6.5.0.1-EN.png)

## Try other values

Change only **Initial value** and press **F6** after each change.

| Signal (mA) | Level (m) | Fill (%) |
| ---: | ---: | ---: |
| 4 | 0 | 0 |
| 12 | 4.5 | 50 |
| 16 | 6.75 | 75 |
| 20 | 9 | 100 |

[How to test a method with a previous sample](checking.md)
