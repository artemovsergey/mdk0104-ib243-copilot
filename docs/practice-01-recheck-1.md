---
object: course/chapter-01/practice-01.md
verdict: да
rubric: material-practice@1
object_sha: sha256:c9d3ae22e186a5e8b23cab8b8b5b4db2c05559e4317bd96697580e1ba5ddfdfe
reviewed_at: 2026-12-01
reviewer: methodist-agent
model: github-copilot/auto
rework: 1
scores:
  outcomes: 4
  walkthrough: 5
  variants: 5
  reference: 5
  criteria: 4
  environment: 4
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 4 | 4 | Практика покрывает ПК 1.2, ПК 1.3 и ОК 02, ОК 09. |
| walkthrough | 5 | 5 | Отчёт `student-agent` подтверждает прохождение всех шагов. |
| variants | 5 | 4 | Варианты имеют единый контракт и 15 рабочих образцов. |
| reference | 5 | 5 | Эталон прошёл `dotnet test`: 8 из 8 тестов. |
| criteria | 4 | 4 | Приёмка задана командами и измеримыми строками вывода. |
| environment | 4 | 4 | Рабочий каталог задаётся переменной `PRACTICE_DIR`; конкретная песочница автора убрана. |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/check_materials.py .` | 0 | Ошибок нет. |
| `dotnet test solutions/practice-01/tests/Sysinfo.Tests/Sysinfo.Tests.csproj --no-restore` | 0 | 8 тестов пройдено, 0 ошибок. |

**Можно ли отдавать преподавателю:** да
