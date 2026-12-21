# ExtScriptCompilerJP

![ExtScriptCompilerJP](https://jurasskpark.ru/service/budges/?user=JurasskPark&repo=RapidScada_v6&product=ExtScriptCompilerJP&color=4bb60e)
![Rapid SCADA](https://img.shields.io/badge/Rapid%20SCADA-6-blue.svg)
![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)
![Version](https://img.shields.io/badge/version-6.5.0.1-green.svg)

[English](README.md) · [Русский](README.ru.md) · [English help](Help/en/index.md) · [Русская справка](Help/ru/index.md)

Пишите и проверяйте скрипты C# в Администраторе Rapid SCADA 6. Задайте данные канала и посмотрите, что вернёт метод, ещё до передачи проекта на сервер.

[Выпуски на GitHub](https://github.com/JurasskPark/RapidScada_v6/releases?q=ExtScriptCompilerJP) · [Установка](Help/ru/installation.md) · [Пример TankLevel.cs](Help/ru/quick-start.md) · [История выпусков](Help/ru/release-history.md)

## Возможности

- Добавляйте, изменяйте и удаляйте скрипты проекта или работайте с отдельными файлами.
- **F5** проверяет компиляцию и показывает ошибки. После исправления опечатки редактор восстановит аргументы для того же метода.
- **F6** запускает метод с заданными аргументами. Для канала можно указать значение, статус и время текущего и предыдущего отсчётов.
- Перед сохранением редактор предупредит, если файл изменился в другом окне.
- Вкладка «Результат» покажет, если набор импортов или библиотек отличается от стандартного серверного профиля.

## Пример расчёта уровня воды

При сигнале **16 мА** от датчика 4–20 мА бак высотой 9 м заполнен на **75%**. На вкладке «Результат» видны уровень **6,75 м**, статус канала и выходной параметр `fillPercent`.

[![Проверка TankLevel по F6 для канала 101](Source/ExtScriptCompilerJP-6.5.0.1-RU.png)](Source/ExtScriptCompilerJP-6.5.0.1-RU.png)

[Скриншоты](Help/ru/screenshots.md) · [Работа с редактором](Help/ru/overview.md) · [Поддержка](Help/ru/license.md)
