---
object: course/chapter-01/lecture-01.md
verdict: да
rubric: material-lecture@1
object_sha: sha256:c02105390f70827ca7827cdc732e9e91dfdf220e6893ca2d39542a95e2b9b34f
reviewed_at: 2026-12-01
reviewer: methodist-agent
model: github-copilot/auto
rework: 1
scores:
  topic: 4
  facts: 5
  mechanics: 4
  code: 4
  structure: 3
  sources: 3
---

Рубрика: material-lecture@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| topic | 4 | 4 | Тема и заявленные результаты обучения раскрыты. |
| facts | 5 | 5 | Строки 398–407 разделяют оптимизации компилятора и JIT и не гарантируют конкретный набор инструкций. |
| mechanics | 4 | 3 | Объяснены компиляция, загрузка, JIT, GC и граница managed/unmanaged. |
| code | 4 | 4 | `check_materials.py .` и `exec_examples.py . --only course/chapter-01/lecture-01.md` завершились кодом 0. |
| structure | 3 | 3 | Материал последователен для занятия. |
| sources | 3 | 3 | Приведены официальная документация .NET и учебный источник. |

## Находки

Исправлена прежняя формулировка об оптимизации: отдельно названы оптимизации
компилятора и JIT, снято безусловное утверждение о конкретном наборе
инструкций.

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/check_materials.py .` | 0 | Ошибок нет; 16 заготовок пропущены как не написанные. |
| `python3 scripts/exec_examples.py . --only course/chapter-01/lecture-01.md` | 0 | Один файл проверен; предупреждение только о варьирующемся объёме памяти. |

**Можно ли отдавать преподавателю:** да
