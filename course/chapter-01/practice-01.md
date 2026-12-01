---
id: 1-p1
kind: practice
title: Инструменты сборки и анализа .NET-модуля
hours: 2
outcomes:
- ПК 1.2
- ПК 1.3
- ОК 02
- ОК 09
sources:
- dotnet-build
- dotnet-test
- dotnet-pereader
- xunit-getting-started
- dotnet-source-code
planned: false
---

# Практическая работа 1. Инструменты сборки и анализа .NET-модуля

**Тема:** сборка, метаданные и IL управляемого модуля.
**Аудитория:** группа ИБ-243, специальность 09.02.07, третий курс.
**Время:** 2 часа.
**Пререквизиты:** лекция 1 «Системное программирование и платформа .NET».

## Цель работы

После занятия вы сможете собрать модуль в конфигурациях Debug и Release,
объяснить, что лежит в каталоге `bin`, прочитать метаданные и размер IL без
запуска сборки и проверить контракт модуля тестами. Это первый рабочий ритуал
курса: создать проект, собрать, заглянуть внутрь, проверить себя.

## Что должно получиться

К концу занятия в рабочем каталоге практики лежат три проекта и README с
числами, которые вы наблюдали сами:

```text
$PRACTICE_DIR/
├── Practice01.slnx          решение с тремя проектами
├── README.md                отчёт: числа, ответы, команды
├── screenshots/             снимки прогона
├── sysinfo/                 модуль sysinfo
│   ├── ModuleInfo.cs
│   ├── Program.cs
│   └── sysinfo.csproj
├── tools/inspect/           инспектор сборок
│   ├── Program.cs
│   └── inspect.csproj
└── tests/Sysinfo.Tests/     приёмочные тесты
    ├── ModuleInfoTests.cs
    └── Sysinfo.Tests.csproj
```

Приёмка состоит из трёх проверок. Из `$PRACTICE_DIR` команда `dotnet build`
собирает все три проекта, `dotnet test tests/Sysinfo.Tests` завершается
строкой `Passed!`, а `dotnet run --project sysinfo -- os` печатает имя модуля,
версию и `mode: os`; аргумент `nobody` даёт `mode: summary`.

## Теоретическая часть

Сборка (assembly) — единица развёртывания и версионирования в .NET. Внутри
лежат три вещи: IL с инструкциями, метаданные с описанием типов и методов и
манифест с именем, версией и списком зависимостей. Компилятор C# не создаёт
машинный код, поэтому `.dll` с IL нельзя запустить без среды выполнения. Подробно
это разобрано в лекции 1, раздел 3.

Для разработки нужен SDK, для запуска готовой сборки — среда выполнения. Это
разные компоненты с отдельными номерами версий, поэтому `dotnet --version` и
`dotnet --list-runtimes` показывают разные числа. Команда `dotnet build`
вызывает MSBuild, компилятор и запись результата в `bin`; промежуточные файлы
остаются в `obj`.

Лекция 1 показывает сборку Release и состав каталога `bin`, но не разбирает
вторую конфигурацию. Конфигурация Debug создаётся для отладки: компилятор
сохраняет отладочную информацию и вставляет в код пустые операции `nop` —
инструкции IL, которые ничего не делают и служат отладчику местом для точки
останова. Конфигурация Release эти операции убирает и оптимизирует код.
Разница видна не в размере файла, а в телах методов, поэтому её измеряют по
IL; описание обеих конфигураций есть в документации команды `dotnet build`.

Читать сборку можно без загрузки в процесс: класс `MetadataReader` разбирает
PE-файл и отдаёт таблицы метаданных, а `PEReader` — тела методов. Инспектор из
лекции 1, раздел 3.4 уже печатал имя и версию; на этой практике вы добавите к
нему размер IL каждого метода.

Что появляется в `bin/<конфигурация>/net10.0` после сборки:

| Файл | Роль |
|---|---|
| `sysinfo` | apphost: ELF-файл, который сам находит среду и запускает `sysinfo.dll` |
| `sysinfo.dll` | сборка с IL, метаданными и манифестом |
| `sysinfo.deps.json` | список зависимостей сборки |
| `sysinfo.runtimeconfig.json` | настройки среды выполнения |
| `sysinfo.pdb` | символы отладки в формате Portable PDB |

## Пошаговая реализация

Все команды выполняются в Linux. Рабочий каталог задаётся переменной
`PRACTICE_DIR` в шаге 1, поэтому его можно создать вне песочницы автора.
Выводы ниже получены на машине с SDK 10.0.402 и runtime 10.0.13;
номера патчей и время сборки у вас могут отличаться.

Скриншоты в работе — снимок экрана терминала. Если практика идёт на сервере
без графической сессии, снимать нечем: тогда вместо PNG положите в
`screenshots/` текстовый лог — файл с командой и её выводом
(`screenshots/step04-debug.txt`). Это равноценная замена, если в логе видно,
какая команда выполнялась и что она вернула.

### Шаг 1. Проверьте SDK и среду выполнения

**Зачем:** до первой команды нужно знать, чем вы собираете и чем запускаете.
Две разные поломки выглядят по-разному: если хоста `dotnet` нет в `PATH`,
оболочка пишет `dotnet: command not found`; если хост есть, но установлен
только runtime без SDK, `dotnet build` отвечает, что команды `build` не
существует.

**Выполните:**

```bash
export PRACTICE_DIR="$HOME/work/1-p1"
mkdir -p "$PRACTICE_DIR"
cd "$PRACTICE_DIR"
dotnet --version
dotnet --list-runtimes | awk '{print $1, $2}'
```

**Ожидаемый вывод:**

```text
10.0.402
Microsoft.AspNetCore.App 10.0.13
Microsoft.NETCore.App 10.0.13
```

**Проверка:** первая строка — версия SDK, она начинается с `10.0`. Строки
`Microsoft.NETCore.App` и `Microsoft.AspNetCore.App` — установленные среды
выполнения версии `10.0.13`. Совпадение ветки `10.0` обязательно, номера
`402` и `13` относятся к разным компонентам и совпадать не должны. Команда
`dotnet --info` дополнительно покажет операционную систему и идентификатор
платформы.

**Скриншот:** фактический прогон, версия SDK и список сред выполнения.

![Фактический вывод: SDK 10.0.402 и среды выполнения 10.0.13](assets/screenshots/1-p1/step01-versions.png)

**Если пошло не так:** сообщение `dotnet: command not found` означает, что SDK
не установлен или каталог `~/.dotnet` не добавлен в `PATH`. Пустой список
`--list-runtimes` при работающем `--version` означает, что установлен только
SDK без среды выполнения; переустановите .NET 10 целиком.

### Шаг 2. Создайте проект консольного приложения

**Зачем:** шаблон `console` даёт минимальный проект с точкой входа. Вы увидите
два файла, из которых MSBuild собирает приложение, и убедитесь, что цепочка
«шаблон, сборка, запуск» работает до того, как в неё попадёт ваш код. Решение
(`slnx`) связывает проекты: позже в него войдут инспектор и тесты.

**Выполните:**

```bash
cd "$PRACTICE_DIR"
dotnet new sln -n Practice01
dotnet new console -o sysinfo --no-restore
dotnet sln add sysinfo/sysinfo.csproj
cd sysinfo
dotnet run
```

**Ожидаемый вывод:**

```text
The template "Solution File" was created successfully.

The template "Console App" was created successfully.

Project `sysinfo/sysinfo.csproj` added to the solution.
Hello, World!
```

**Проверка:** в каталоге `sysinfo` появились `Program.cs` и `sysinfo.csproj`,
рядом лежит `Practice01.slnx`, первый запуск напечатал `Hello, World!`.
`.slnx` — текстовый формат решения: тот же список проектов, что в старом
бинарном `.sln`, но читаемый и без строки версии Visual Studio; шаблон
`dotnet new sln` создаёт его с .NET 10. Флаг
`--no-restore` отложил восстановление пакетов до первого `dotnet run`;
отдельного сообщения об этом команда не печатает.

> **Скриншот отсутствует:** вывод шага — четыре строки с текстом, они полностью
> приведены выше. Снимок терминала не добавляет сведений к блоку.

**Если пошло не так:** сообщение шаблона о том, что каталог уже существует,
означает, что `sysinfo` остался от прошлой попытки; удалите его или выберите
другое имя. Ошибка `NETSDK1045` про целевую платформу означает, что установлен
SDK старее 10.0: проверьте шаг 1.

### Шаг 3. Напишите модуль с двумя методами

**Зачем:** сборка без собственного кода ничего не расскажет о метаданных. Нужен
небольшой модуль с предсказуемым поведением: один метод сообщает имя и версию,
второй приводит аргумент командной строки к известному режиму.

**Выполните:** замените содержимое `sysinfo.csproj` и `Program.cs`, добавьте
файл `ModuleInfo.cs`.

`sysinfo.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <Version>1.0.0</Version>
  </PropertyGroup>

</Project>
```

`ModuleInfo.cs`:

```csharp
namespace Sysinfo;

public static class ModuleInfo
{
    private static readonly string[] Known =
        ["summary", "os", "runtime", "memory"];

    public static string Describe()
    {
        Version version = typeof(ModuleInfo).Assembly.GetName().Version!;
        return $"sysinfo {version.ToString(3)}";
    }

    public static string Normalize(string? raw)
    {
        string mode = (raw ?? "").Trim().ToLowerInvariant();
        foreach (string known in Known)
        {
            if (mode == known)
            {
                return known;
            }
        }

        return "summary";
    }
}
```

`Program.cs`:

```csharp
using Sysinfo;

string mode = ModuleInfo.Normalize(args.Length > 0 ? args[0] : null);
Console.WriteLine(ModuleInfo.Describe());
Console.WriteLine($"mode: {mode}");
```

Проверьте модуль на трёх аргументах:

```bash
for mode in OS memory nobody; do dotnet run -- $mode; done
```

**Ожидаемый вывод:**

```text
sysinfo 1.0.0
mode: os
sysinfo 1.0.0
mode: memory
sysinfo 1.0.0
mode: summary
```

**Проверка:** `Describe` берёт версию из манифеста самой сборки и печатает три
части, `Normalize` обрезает пробелы, приводит строку к нижнему регистру и
проверяет её по списку. `OS` превращается в `os`, а `nobody` — в `summary`,
потому что такого режима нет. Свойство `<Version>` в файле проекта задаёт
версию, которую `Describe` читает из манифеста; пространство имён `Sysinfo`
объявлено в самом файле `ModuleInfo.cs`.

**Скриншот:** фактический прогон цикла по трём аргументам.

![Фактический вывод: режимы os, memory и summary](assets/screenshots/1-p1/step03-module-run.png)

**Если пошло не так:** `CS8802: Only one compilation unit can have top-level
statements` означает, что в проекте два файла с top-level statements: оставьте
один из них. Ошибка `CS0246` на `Sysinfo` означает, что файл `ModuleInfo.cs` не
попал в проект или объявляет другое пространство имён.

### Шаг 4. Соберите проект в конфигурации Debug

**Зачем:** каталог `bin` — это то, что получает загрузчик. Пока вы не посмотрели
его состав, слова «сборка» и «зависимости» остаются теорией.

**Выполните:**

```bash
dotnet build -c Debug --nologo -v q
ls -1 bin/Debug/net10.0
```

**Ожидаемый вывод:**

```text

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.36
sysinfo
sysinfo.deps.json
sysinfo.dll
sysinfo.pdb
sysinfo.runtimeconfig.json
```

**Проверка:** сборка прошла с нулём предупреждений и ошибок, в каталоге ровно
пять файлов из таблицы теоретической части. `sysinfo` — apphost, `sysinfo.dll` —
сборка с IL, `sysinfo.pdb` — символы отладки, два файла JSON описывают
зависимости и настройки запуска. Каталог `obj` в листинг не попал: там
промежуточные файлы MSBuild, а не результат.

**Скриншот:** фактический листинг каталога после сборки Debug.

![Фактический вывод: пять файлов в bin/Debug/net10.0](assets/screenshots/1-p1/step04-debug-contents.png)

**Если пошло не так:** `MSB1003: Specify a project or solution file` означает,
что команда запущена не из каталога с файлом проекта; перейдите в `sysinfo`.
Предупреждение `CS8618` о
неинициализированном поле означает, что вы изменили `ModuleInfo` и не
присвоили значение; верните код шага 3.

### Шаг 5. Соберите проект в конфигурации Release

**Зачем:** вторая конфигурация нужна, чтобы сравнить результат. Сравнение
покажет, что размер файла — плохой показатель: одинаковые числа ещё не значат
одинаковый код.

**Выполните:**

```bash
dotnet build -c Release --nologo -v q
stat -c '%s %n' bin/*/net10.0/sysinfo.dll bin/*/net10.0/sysinfo.pdb
```

**Ожидаемый вывод:**

```text

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.48
5632 bin/Debug/net10.0/sysinfo.dll
5632 bin/Release/net10.0/sysinfo.dll
11216 bin/Debug/net10.0/sysinfo.pdb
11120 bin/Release/net10.0/sysinfo.pdb
```

Числа PDB здесь — пример с одной машины: они меняются от версии SDK и путей
сборки. Сверяйте не байты, а отношения: `.dll` совпадают, `.pdb` — нет.

**Проверка:** обе сборки на месте, размеры `.dll` совпали до байта, а `.pdb`
отличаются. Это ожидаемо: файл PDB хранит отладочную информацию и путь
сборки, поэтому его размер зависит от этих данных и не является мерой кода.
Совпадение размера
DLL не говорит, что IL одинаков: заголовки и таблицы метаданных занимают
большую часть файла и маскируют разницу в десятки байт. Числа `5632` и
`11216` зависят от кода и машины; важны не они, а следующий шаг.

**Скриншот:** фактическое сравнение размеров двух конфигураций.

![Фактический вывод: размеры dll и pdb в Debug и Release](assets/screenshots/1-p1/step05-config-sizes.png)

**Если пошло не так:** `cannot statx 'bin/Release/net10.0/sysinfo.dll'` означает,
что сборка Release не выполнялась или упала; посмотрите её вывод выше. Если
`stat: cannot stat`, а `ls` показывает файл, вы находитесь не в каталоге
`sysinfo` и шаблон `bin/*/net10.0` раскрывается в другой путь.

### Шаг 6. Прочитайте метаданные и IL инспектором

**Зачем:** размер файла разницу не показал, значит, смотреть надо внутрь.
Инспектор читает PE-файл через `MetadataReader` и `PEReader`, не загружая
анализируемую сборку в процесс. Тот же приём пригодится для проверки чужих
модулей, когда исходного кода нет.

**Выполните:** создайте второй проект и замените в нём `Program.cs`.

```bash
cd "$PRACTICE_DIR"
dotnet new console -o tools/inspect -n inspect --no-restore
dotnet sln add tools/inspect/inspect.csproj
```

`tools/inspect/Program.cs`:

```csharp
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

if (args.Length != 1)
{
    Console.Error.WriteLine("usage: inspect <assembly.dll>");
    return 2;
}

using FileStream stream = File.OpenRead(args[0]);
using PEReader pe = new(stream);
MetadataReader md = pe.GetMetadataReader();
AssemblyDefinition asm = md.GetAssemblyDefinition();

Console.WriteLine($"name: {md.GetString(asm.Name)}");
Console.WriteLine($"version: {asm.Version}");
Console.WriteLine($"types: {md.TypeDefinitions.Count}");
Console.WriteLine($"methods: {md.MethodDefinitions.Count}");

int total = 0;
foreach (MethodDefinitionHandle handle in md.MethodDefinitions)
{
    MethodDefinition method = md.GetMethodDefinition(handle);
    // rva == 0 — у метода нет тела: он объявлен, но реализован
    // в другой сборке или сгенерирован средой выполнения
    int rva = method.RelativeVirtualAddress;
    int il = rva == 0 ? 0 : pe.GetMethodBody(rva).GetILContent().Length;
    total += il;
    Console.WriteLine($"  {md.GetString(method.Name),-16} {il,4}");
}

Console.WriteLine($"il bytes: {total}");
return 0;
```

Запустите инспектор для обеих сборок:

```bash
dotnet run --project tools/inspect -- sysinfo/bin/Debug/net10.0/sysinfo.dll
dotnet run --project tools/inspect -- sysinfo/bin/Release/net10.0/sysinfo.dll
```

**Ожидаемый вывод** для Debug, затем для Release:

```text
name: sysinfo
version: 1.0.0.0
types: 3
methods: 5
  <Main>$            45
  .ctor               8
  Describe           49
  Normalize          80
  .cctor             44
il bytes: 226
```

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

**Проверка:** `name` и `version` пришли из манифеста, `types: 3` — это
служебный `<Module>`, ваш `ModuleInfo` и класс `Program` с точкой входа,
`methods: 5` — методы этих типов. Итог `il bytes` у Debug больше: 226 против
200. Разница складывается из `Normalize` (80 против 62), `Describe` (49 против
44), `<Main>$` (45 против 43) и `.ctor` (8 против 7): 18 + 5 + 2 + 1 = 26
байт. Debug-код содержит `nop` под точки останова, Release-код компилятор
сократил. Метод `.cctor` одинаков в обеих сборках, потому что инициализация
статического массива не оптимизируется.

**Скриншот:** фактический прогон инспектора по Release-сборке.

![Фактический вывод: имя, версия, типы, методы и размер IL](assets/screenshots/1-p1/step06-inspect.png)

**Если пошло не так:** `usage: inspect <assembly.dll>` означает, что путь не
передан или передан лишний аргумент. `System.IO.FileNotFoundException` — файл
по этому пути не найден: проверьте, что сборка выполнялась и путь начинается с
`sysinfo/bin`. `System.BadImageFormatException: Unknown file format` означает,
что вы передали apphost `sysinfo` без расширения, а не `sysinfo.dll`: читать
метаданные можно только у управляемой сборки.

### Шаг 7. Закрепите контракт тестами

**Зачем:** модуль должен вести себя одинаково после любой правки. Тесты
фиксируют контракт: какие режимы известны, что вернуть на пустой и неизвестный
ввод, из чего состоит строка с версией. Это отладочная проверка: упавший тест
печатает вход и ожидаемое значение, поэтому ошибку видно без ручного перебора
аргументов.

**Выполните:**

```bash
cd "$PRACTICE_DIR"
dotnet new xunit -o tests/Sysinfo.Tests -n Sysinfo.Tests --no-restore
dotnet add tests/Sysinfo.Tests reference sysinfo/sysinfo.csproj
dotnet sln add tests/Sysinfo.Tests/Sysinfo.Tests.csproj
rm tests/Sysinfo.Tests/UnitTest1.cs
```

**Ожидаемый вывод:**

```text
The template "xUnit Test Project" was created successfully.

Reference `..\..\sysinfo\sysinfo.csproj` added to the project.
Project `tests/Sysinfo.Tests/Sysinfo.Tests.csproj` added to the solution.
```

Строку с обратными слэшами CLI печатает и на Linux: это формат пути в
сообщении `dotnet add reference`, а не признак Windows. В тестах `[Fact]`
объявляет один случай, `[Theory]` вместе с `[InlineData]` — один тест с
набором входов. `Assert.Equal` сравнивает ожидаемое и фактическое значение,
`Assert.Matches` проверяет строку по регулярному выражению.

Создайте `tests/Sysinfo.Tests/ModuleInfoTests.cs`:

```csharp
using Sysinfo;

namespace Sysinfo.Tests;

public class ModuleInfoTests
{
    [Theory]
    [InlineData(null, "summary")]
    [InlineData("", "summary")]
    [InlineData("os", "os")]
    [InlineData(" OS ", "os")]
    [InlineData("runtime", "runtime")]
    [InlineData("memory", "memory")]
    [InlineData("unknown", "summary")]
    public void Normalize_returns_known_mode_or_summary(
        string? raw, string expected)
    {
        Assert.Equal(expected, ModuleInfo.Normalize(raw));
    }

    [Fact]
    public void Describe_reports_name_and_three_part_version()
    {
        string text = ModuleInfo.Describe();

        Assert.Matches(@"^sysinfo \d+\.\d+\.\d+$", text);
    }
}
```

Запустите тесты:

```bash
dotnet test tests/Sysinfo.Tests --nologo -v q | tail -1 | fold -s -w 60
```

**Ожидаемый вывод:**

```text
Passed!  - Failed:     0, Passed:     8, Skipped:     0,
Total:     8, Duration: 26 ms - Sysinfo.Tests.dll (net10.0)
```

**Проверка:** восемь тестов — это семь случаев теории и одна проверка формата
`Describe`; все зелёные, ни один не пропущен. `tail` и `fold` только
сокращают вывод до ширины страницы, сами тесты они не меняют.

Код возврата этой команды принадлежит `fold`, а не `dotnet test`: если тесты
упадут, `$?` всё равно покажет ноль. Для автоматической проверки запускайте
`dotnet test` без пайпа — он вернёт ненулевой код при красных тестах. Чтобы убедиться,
что тесты что-то ловят, временно замените тело `Normalize` на
`return (raw ?? "").Trim().ToLowerInvariant();` и повторите запуск: три случая
(`null`, пустая строка, `unknown`) станут красными, потому что модуль перестал
возвращать `summary`. Если ваш вариант не первый, замените имя `sysinfo` и
случаи известных режимов (`os`, `runtime`, `memory`) на режимы своего
варианта, включая один режим с пробелами вокруг. Случаи `null`, пустой строки
и `unknown` оставьте: они проверяют общую часть контракта.

**Скриншот:** фактический прогон тестов, восемь зелёных.

![Фактический вывод: восемь тестов прошли](assets/screenshots/1-p1/step07-tests.png)

**Если пошло не так:** `NU1101` означает, что пакеты xUnit не восстановились;
проверьте доступ к nuget.org и повторите `dotnet restore`. Красный тест на
`null` означает, что `Normalize` не обрабатывает `null`; выражение
`(raw ?? "")` в шаге 3 как раз для этого. Ошибка `CS0246` на `Sysinfo` в тестах
означает, что не выполнена команда `dotnet add reference`.

### Шаг 8. Соберите отчёт и сдайте работу

**Зачем:** сдача — это не только код. Преподаватель должен увидеть, что вы
запускали и что получили, не повторяя прогон на своей машине.

**Выполните:**

```bash
mkdir -p screenshots
rm -rf sysinfo/bin sysinfo/obj \
       tools/inspect/bin tools/inspect/obj \
       tests/Sysinfo.Tests/bin tests/Sysinfo.Tests/obj
dotnet build --nologo -v q
dotnet test tests/Sysinfo.Tests --nologo -v q
```

**Ожидаемый вывод:** `Build succeeded` и `Passed!` с восемью тестами после
чистой сборки — то же, что было до удаления `bin` и `obj`.

**Проверка:** в `README.md` лежат номер варианта, команды запуска, вывод
инспектора для Debug и Release и ответы на контрольные вопросы; в
`screenshots/` — снимки экрана или текстовые логи шагов; каталогов `bin` и
`obj` в сдаче нет.

> **Скриншот отсутствует:** шаг добавлен после прогона, снимка чистой сборки
> нет. Фактический вывод шага 7 — на снимке выше.

**Если пошло не так:** `MSB1003` означает, что команда запущена вне каталога с
решением; `NU1101` — пакеты не восстановились, повторите `dotnet restore`.

## Варианты заданий

Общий контракт одинаков во всех вариантах: проект собирается в Debug и
Release, класс `ModuleInfo` содержит `Describe` и `Normalize`, `Describe`
печатает `<имя модуля> <версия из трёх чисел>`, `Normalize` возвращает один из
режимов варианта, а на пустой, пробельный или неизвестный ввод — `summary`.
Различаются имя модуля, набор режимов и предметная область, в которой этот
модуль работает.

| Вариант | Модуль и предметная область | Приёмочный критерий |
|---|---|---|
| 1 | `sysinfo`, сведения о машине | режимы `os`, `runtime`, `memory`, тесты зелёные |
| 2 | `netinfo`, сетевые интерфейсы | режимы `adapters`, `routes`, `dns`, тесты зелёные |
| 3 | `diskinfo`, накопители и монтирование | режимы `space`, `inodes`, `mounts`, тесты зелёные |
| 4 | `procinfo`, процессы и их состояние | режимы `list`, `tree`, `limits`, тесты зелёные |
| 5 | `meminfo`, память и дескрипторы | режимы `pages`, `gc`, `handles`, тесты зелёные |
| 6 | `loginfo`, системные журналы | режимы `tail`, `errors`, `rotate`, тесты зелёные |
| 7 | `svcwatch`, службы и порты | режимы `units`, `ports`, `health`, тесты зелёные |
| 8 | `backupctl`, резервные копии | режимы `plan`, `run`, `verify`, тесты зелёные |
| 9 | `serialprobe`, последовательные порты | режимы `devices`, `speed`, `frames`, тесты зелёные |
| 10 | `clockcheck`, время и синхронизация | режимы `zone`, `drift`, `sync`, тесты зелёные |
| 11 | `cgroupview`, ограничения ресурсов контейнера | режимы `cpu`, `memory`, `limits`, тесты зелёные |
| 12 | `devtree`, устройства и драйверы | режимы `pci`, `usb`, `modules`, тесты зелёные |
| 13 | `socketstat`, сокеты и соединения | режимы `listen`, `established`, `queues`, тесты зелёные |
| 14 | `fscheck`, состояние файловой системы | режимы `superblock`, `journal`, `repair`, тесты зелёные |
| 15 | `envprobe`, окружение процесса и лимиты | режимы `vars`, `ulimits`, `locale`, тесты зелёные |

Сверх режимов из таблицы любой вариант обязан возвращать `summary` на
неизвестный ввод. Приёмка проверяется поведением, а не текстом кода:
`Normalize("<режим>")` возвращает `<режим>` для каждого режима из таблицы;
`Normalize("unknown")`, `Normalize(null)`, `Normalize("")` и
`Normalize("   ")` возвращают `summary`; `Describe()` совпадает с
`^<имя> \d+\.\d+\.\d+$`. Команда `dotnet test` запускает эти
проверки; эталонное решение в `solutions/practice-01/` выполнено для
варианта 1, для другого варианта меняются имя модуля, список `Known` и строки
в тестах, а структура проектов и шаги остаются те же.

## Критерии оценки

| Критерий | Баллы |
|---|---|
| Версии SDK и runtime объяснены, `dotnet build -c Debug` и `dotnet build -c Release` проходят без предупреждений, состав `bin` разобран | 25 |
| `ModuleInfo` реализует `Describe` и `Normalize`, вывод для известного, пустого и неизвестного ввода совпадает с ожидаемым | 30 |
| Инспектор печатает метаданные и IL, числа двух конфигураций сопоставлены и объяснены | 20 |
| Тесты покрывают контракт варианта, `dotnet test` зелёный | 15 |
| README с ответами на вопросы и скриншотами прогона | 10 |

Максимум — 100 баллов. Работа зачтена при 60 баллах и зелёных тестах: без
проходящих тестов баллы за остальные критерии не начисляются.

## Контрольные вопросы

1. Чем SDK отличается от среды выполнения и почему `10.0.402` и `10.0.13` —
   не ошибка?
2. Какие пять файлов появляются в `bin/Release/net10.0` и за что отвечает
   каждый?
3. Почему размер `sysinfo.dll` в Debug и Release совпал, а размер IL
   отличается?
4. Что означают `types: 3` и `methods: 5` в выводе инспектора?
5. Почему инспектор читает метаданные, не загружая сборку в процесс, и чем
   это полезно при диагностике?
6. Чем тест на `Normalize` отличается от проверки исходного текста метода и
   почему первое надёжнее?

## Требования к репозиторию

- Сдаётся каталог `$PRACTICE_DIR`: `Practice01.slnx`, `sysinfo`,
  `tools/inspect`, `tests/Sysinfo.Tests`, `README.md`, `screenshots/`.
- В `README.md`: номер варианта, команды запуска, вывод инспектора для двух
  конфигураций и ответы на контрольные вопросы.
- Скриншоты прогона лежат в `screenshots/` и подписаны.
- В сдаче нет `bin`, `obj` и `*.user`; если ведёте git, создайте `.gitignore`
  командой `dotnet new gitignore`.
- После удаления `bin` и `obj` команда `dotnet build` из корня собирает все три
  проекта, а `dotnet test tests/Sysinfo.Tests` проходит.

## Материалы

- Лекция 1 «Системное программирование и платформа .NET», разделы 3 и 4:
  `lecture-01.md`.
- .NET CLI: https://learn.microsoft.com/ru-ru/dotnet/core/tools/
- Команда `dotnet build` и конфигурации:
  https://learn.microsoft.com/ru-ru/dotnet/core/tools/dotnet-build
- Команда `dotnet test`:
  https://learn.microsoft.com/ru-ru/dotnet/core/tools/dotnet-test
- Сборки в .NET: https://learn.microsoft.com/ru-ru/dotnet/standard/assembly/
- `MetadataReader`:
  https://learn.microsoft.com/ru-ru/dotnet/api/system.reflection.metadata.metadatareader
- `PEReader`:
  https://learn.microsoft.com/ru-ru/dotnet/api/system.reflection.portableexecutable.pereader
- Исходный код .NET (reference source): https://source.dot.net/ — реализация
  методов, которые разбираются в шагах 6 и 7.
- Начало работы с xUnit в командной строке:
  https://xunit.net/docs/getting-started/netcore/cmdline
