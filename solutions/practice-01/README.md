# Эталон практики 1. Инструменты сборки и анализа .NET-модуля

Вариант 1: модуль `sysinfo` с режимами `os`, `runtime` и `memory`, остальной
ввод сводится к `summary`.

## Состав

```text
solutions/practice-01/
├── Practice01.slnx              решение для сборки всех проектов
├── src/sysinfo/                 модуль sysinfo (вариант 1)
├── src/inspect/                 инспектор метаданных и IL
└── tests/Sysinfo.Tests/         приёмочные тесты контракта
```

Модуль повторяет шаги 2–7 практики: `Describe` берёт версию из манифеста
сборки, `Normalize` проверяет аргумент по списку известных режимов.
Инспектор читает `sysinfo.dll` через `MetadataReader` и `PEReader` и печатает
размер IL каждого метода. Тесты не зависят от реализации: они проверяют
поведение `Normalize` на семи входах и формат строки `Describe`.

## Как запустить

Из каталога `solutions/practice-01`:

```bash
dotnet build -c Debug
dotnet build -c Release
dotnet run --project src/inspect -- src/sysinfo/bin/Release/net10.0/sysinfo.dll
dotnet test tests/Sysinfo.Tests
```

## Фактический результат

Инспектор для Release-сборки:

```text
name: sysinfo
version: 1.0.0.0
types: 3
methods: 5
  <Main>$            43
  .ctor               7
  Describe           44
  Normalize          62
  .cctor             44
il bytes: 200
```

Для Debug-сборки тот же инспектор даёт `il bytes: 226`: отладочный код
содержит `nop` под точки останова, поэтому тела методов длиннее.

Тесты:

```text
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 35 ms - Sysinfo.Tests.dll (net10.0)
```

Время в строке зависит от машины, число пройденных тестов — нет.

## Что доказывают тесты

- `Normalize` возвращает известный режим для `os`, `runtime`, `memory`.
- `Normalize` обрезает пробелы и приводит регистр: ` OS ` даёт `os`.
- `Normalize` возвращает `summary` для `null`, пустой строки и `unknown`.
- `Describe` печатает имя модуля и версию из трёх чисел.

Проверка красного состояния: если заменить `Normalize` на возврат строки без
списка режимов, три случая (`null`, пустая строка, `unknown`) падают, а пять
остальных проходят. Значит, тесты ловят нарушение контракта, а не совпадение
исходного текста.
