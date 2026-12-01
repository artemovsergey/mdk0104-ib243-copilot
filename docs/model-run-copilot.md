---
profile: copilot-auto
runtime: GitHub Copilot CLI 1.0.118
provider: github-copilot
model_slot: auto
checked: 2026-12-01
reproducible_model_id: false
resolved_model: mai-code-2-flash
---

# Прогон пайплайна на GitHub Copilot

Профиль `copilot-auto` назначает слот `github-copilot/auto` всем ролям.
Провайдер выбирает конкретную модель; один фиксированный конкретный ID
для сравнения в этом прогоне не установлен.

Живая проверка выполнена 2026-12-01:

```text
copilot --model auto -p "Ответь одним словом: ok"
Ответ: ok
```

Copilot Fusion зафиксировал для этого прогона `mai-code-2-flash` как единственную
модель из каталога плана:

```text
selectionReason: "Copilot Fusion selected MAI Code 2 Flash"
availableModels: ["mai-code-2-flash"]
```

Прямой запрос `copilot --model mai-code-2-flash` в том же окружении завершился
`Model "mai-code-2-flash" is not available`, поэтому эта route-модель не может
быть назначена отдельным фиксированным слотом каждой роли.

Конкретные имена `gpt-5.6-sol`, `gpt-5.6-luna`, `gpt-5.4-nano`,
`claude-haiku-4.5`, `gpt-4.1`, `claude-sonnet-4.5`, `gemini-2.5-pro`
и `gpt-5-mini` недоступны в текущем аккаунте/runtime и не фиксируются.

## Роли

| Роль | Модель |
|------|--------|
| course-architect-agent | `github-copilot/auto` |
| course-planner-agent | `github-copilot/auto` |
| lecturer-agent | `github-copilot/auto` |
| practitioner-agent | `github-copilot/auto` |
| presenter-agent | `github-copilot/auto` |
| presentation-html-agent | `github-copilot/auto` |
| methodist-agent | `github-copilot/auto` |
| student-agent | `github-copilot/auto` |
| umk-agent | `github-copilot/auto` |

Курс скопирован из базового репозитория
`artemovsergey/mdk0104-ib243`; часы, состав занятий, ФГОС, учебный план
и профстандарт не изменялись.
