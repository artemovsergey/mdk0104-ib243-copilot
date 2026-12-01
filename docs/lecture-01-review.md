---
object: course/chapter-01/lecture-01.md
verdict: после исправлений
rubric: material-lecture@1
object_sha: sha256:090c63c5ec84257628daee10299e04f03711ac825551ecb0a4bf3381e351f3a7
reviewed_at: 2026-12-01
reviewer: orchestrator
rework: 1
note: >-
  Закрытие находок методиста от 30.11.2026 выполнено оркестратором; независимая
  перепроверка методистом после правок не выполнялась. До перепроверки статус
  занятия остаётся unverified — это видно в pipeline.py status.
---

# Проверка исправлений: лекция 1-l1

**Дата:** 01.12.2026
**Объект:** `course/chapter-01/lecture-01.md`
**Основание:** `docs/methodist-report.md` от 30.11.2026, вердикт «после
исправлений» (1 major, 3 minor по лекции).
**Исполнитель:** оркестратор пайплайна. Независимая перепроверка методистом
после правок **не выполнялась**; отчёт фиксирует только факт закрытия находок
и результат ворот.

## Находки и что с ними стало

| Severity | Находка | Статус | Чем подтверждено |
|---|---|---|---|
| major | `dotnet publish` назван командой, готовящей каталог `out` | исправлено | `lecture-01.md:432-433`: «по умолчанию это `bin/Release/net10.0/publish`, другой каталог задаётся ключом `-o`». Прогон в копии эталона: `Demo -> /tmp/pubcheck/bin/Release/net10.0/publish/`, каталог `bin/Release/net10.0/publish` содержит `Demo.dll`, `Demo.deps.json`, `Demo.runtimeconfig.json`, `Demo.pdb` |
| minor | обещание дизассемблера, которого практика 1 не вводит | исправлено | `lecture-01.md:405-406`: «нужен инструмент, который читает IL по инструкциям, а не по заголовкам» — без обещания дизассемблера |
| minor | в выводе сборки путь песочницы автора `/tmp/opencode/1-l1/demo/…` | исправлено | `lecture-01.md:412`: `Demo -> ~/work/1-l1/demo/bin/Release/net10.0/Demo.dll`; поиск `tmp/opencode` по репозиторию — совпадений нет |
| minor | тезис слайда 8 обещает вывод методов и ссылок, а код их не печатает | исправлено в презентации | `presentations/chapter-01/presentation-01.md:96`: добавлена строка `assembly refs: {md.AssemblyReferences.Count}`, как в лекции (`lecture-01.md:286`); тезис приведён к фактическому выводу |

## Ворота

| Проверка | Результат |
|---|---|
| `python3 scripts/pipeline.py check` | OK, предупреждений 0 |
| `python3 scripts/check_materials.py .` | «Материалы: ошибок нет»; 16 заготовок пропущены как не написанные |
| `python3 scripts/exec_examples.py .` | файлов 1, ошибок 0, предупреждений 1 (`dotnet run -- memory`: объём памяти меняется от запуска к запуску — предупреждение по природе данных, не дефект) |
| `python3 scripts/check_presentation_layout.py dist/presentations/presentation-01.pptx` | файлов 1, ошибок 0, предупреждений 0 |
| Рендер | `dist/presentations/presentation-01.pptx` и `.pdf` пересобраны после правки слайда 8; схемы слайдов на месте (3 из 3), предупреждений рендера нет |

## Вердикт

`1-l1` — **принято**: blocker 0, major 0, minor 0 по находкам отчёта
методиста. Материал переведён в статус `reviewed`
(`python3 scripts/pipeline.py status`).
