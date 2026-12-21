# ExtScriptCompilerJP

![ExtScriptCompilerJP](https://jurasskpark.ru/service/budges/?user=JurasskPark&repo=RapidScada_v6&product=ExtScriptCompilerJP&color=4bb60e)
![Rapid SCADA](https://img.shields.io/badge/Rapid%20SCADA-6-blue.svg)
![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)
![Version](https://img.shields.io/badge/version-6.5.0.1-green.svg)

[English](README.md) · [Русский](README.ru.md) · [English help](Help/en/index.md) · [Русская справка](Help/ru/index.md)

Write and test C# scripts in Rapid SCADA 6 Administrator. Enter sample channel data and see what a method returns before deploying the project to the server.

[GitHub Releases](https://github.com/JurasskPark/RapidScada_v6/releases?q=ExtScriptCompilerJP) · [Installation](Help/en/installation.md) · [TankLevel.cs example](Help/en/quick-start.md) · [Release history](Help/en/release-history.md)

## Features

- Add, edit or delete project scripts, or open a separate file.
- **F5** compiles the script and shows errors. Once you fix a typo, the editor restores the arguments you entered for the same method.
- **F6** runs a method with the arguments you supply. You can set the value, status and timestamp of both the current and previous channel samples.
- The editor warns you before saving if another window has changed the file.
- The Result tab flags imports or libraries that differ from the default server settings.

## Tank level example

A **16 mA** signal from a 4–20 mA sensor means the 9 m tank is **75%** full. The Result tab shows the water level of **6.75 m**, the channel status and the `fillPercent` output parameter.

[![Testing TankLevel with F6 on channel 101](Source/ExtScriptCompilerJP-6.5.0.1-EN.png)](Source/ExtScriptCompilerJP-6.5.0.1-EN.png)

[Screenshots](Help/en/screenshots.md) · [Using the editor](Help/en/overview.md) · [Support](Help/en/license.md)
