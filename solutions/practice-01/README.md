# Эталон 1-p1

Библиотека `RangeModule` классифицирует целое число относительно включённого
интервала. Тесты проверяют границы и ошибочный интервал. Утилита `inspect`
читает метаданные загруженной сборки через reflection и показывает длину тела
метода в байтах IL; она не декодирует отдельные инструкции.

Из корня репозитория:

```bash
dotnet test solutions/practice-01/Practice01.slnx
dotnet build solutions/practice-01/Practice01.slnx -c Release
dotnet run --project solutions/practice-01/tools/inspect/inspect.csproj -- \
  solutions/practice-01/src/RangeModule/bin/Debug/net10.0/RangeModule.dll
```
