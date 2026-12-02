# Эталон 1-p2

`LayoutInspector` измеряет размер и смещения полей структур с помощью
`Marshal.SizeOf` и `Marshal.OffsetOf`. В примере сравниваются последовательная
и упакованная структуры с одинаковыми полями. Эти значения описывают
межоперабельную раскладку, а не универсальный адрес локальной переменной или
любой управляемой структуры в процессе.

Из корня репозитория:

```bash
dotnet test solutions/practice-02/Practice02.slnx
dotnet run --project solutions/practice-02/tools/measure/measure.csproj
```
