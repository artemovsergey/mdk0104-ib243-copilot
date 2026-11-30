#!/usr/bin/env python3
"""Собирает syllabus/ktp.md и syllabus/ktp.docx из syllabus/ktp.yml.

Запуск из корня репозитория:
    python3 tools/build_ktp.py

DOCX заполняется в бланке templates/ktp.docx: шапка, таблица занятий и
информационное обеспечение. Правка делается в ktp.yml, затем пересборка.
"""
from __future__ import annotations

import sys
from pathlib import Path

import yaml
from docx import Document
from docx.enum.table import WD_ALIGN_VERTICAL
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Emu, Pt

ROOT = Path(__file__).resolve().parent.parent
KTP_PATH = ROOT / "syllabus" / "ktp.yml"
MD_PATH = ROOT / "syllabus" / "ktp.md"
DOCX_PATH = ROOT / "syllabus" / "ktp.docx"
TEMPLATE = ROOT / "templates" / "ktp.docx"

KIND_LABELS = {
    "lecture": "Лекция",
    "practice": "Практическое занятие",
    "selfstudy": "Самостоятельная работа",
}

TABLE_FONT_SIZE = 10


def lesson_label(lesson: dict) -> str:
    label = KIND_LABELS[lesson["kind"]]
    activity = lesson.get("activity")
    return f"{label}, {activity}" if activity else label

MAIN_LITERATURE = [
    "Рихтер Дж. CLR via C#. Программирование на платформе Microsoft .NET "
    "Framework 4.5 на языке C#. — 4-е изд. — СПб.: Питер, 2013.",
    "Троелсен Э., Джепикс Ф. Язык программирования C# 7 и платформы .NET "
    "и .NET Core. — 8-е изд. — М.: Вильямс, 2018.",
    "Албахари Дж., Албахари Б. C# 7.0. Справочник. Полное описание языка. — "
    "М.: Вильямс, 2018.",
]

ADDITIONAL_LITERATURE = [
    "Документация .NET по работе с файлами и потоками: "
    "https://learn.microsoft.com/ru-ru/dotnet/standard/io/",
    "Документация .NET по взаимодействию с неуправляемым кодом: "
    "https://learn.microsoft.com/ru-ru/dotnet/standard/native-interop/pinvoke",
    "Исходный код .NET: https://source.dot.net/",
]

INTERNET_RESOURCES = [
    "https://learn.microsoft.com/ru-ru/dotnet/ — документация платформы .NET "
    "(дата обращения: 29.11.2026).",
    "https://learn.microsoft.com/ru-ru/dotnet/csharp/ — документация языка C# "
    "(дата обращения: 29.11.2026).",
    "https://learn.microsoft.com/ru-ru/dotnet/core/diagnostics/ — средства "
    "диагностики .NET (дата обращения: 29.11.2026).",
    "https://github.com/dotnet/runtime — репозиторий среды выполнения .NET "
    "(дата обращения: 29.11.2026).",
]


def load_ktp() -> dict:
    with KTP_PATH.open(encoding="utf-8") as f:
        return yaml.safe_load(f) or {}


def validate(ktp: dict) -> list[str]:
    errors: list[str] = []
    hours = ktp.get("hours", {})
    lessons = [
        lesson
        for section in ktp.get("sections", [])
        for lesson in section.get("lessons", [])
    ]
    total = sum(lesson.get("hours", 0) for lesson in lessons)
    if total != hours.get("total"):
        errors.append(f"Сумма занятий {total} ч, в hours.total {hours.get('total')} ч")
    if hours.get("theory", 0) != sum(
        lesson.get("hours", 0) for lesson in lessons if lesson.get("kind") == "lecture"
    ):
        errors.append("Сумма лекций не равна hours.theory")
    if hours.get("practice", 0) != sum(
        lesson.get("hours", 0) for lesson in lessons if lesson.get("kind") == "practice"
    ):
        errors.append("Сумма практик не равна hours.practice")
    if hours.get("selfstudy", 0) != sum(
        lesson.get("hours", 0) for lesson in lessons if lesson.get("kind") == "selfstudy"
    ):
        errors.append("Сумма самостоятельных работ не равна hours.selfstudy")
    ids = [lesson.get("id") for lesson in lessons]
    if len(ids) != len(set(ids)):
        errors.append("ID занятий повторяются")
    positions = {item: index for index, item in enumerate(ids)}
    for lesson in lessons:
        for prerequisite in lesson.get("prerequisites", []):
            if prerequisite not in positions:
                errors.append(f"{lesson['id']}: неизвестный пререквизит {prerequisite}")
            elif positions[prerequisite] >= positions[lesson["id"]]:
                errors.append(f"{lesson['id']}: пререквизит {prerequisite} идёт позже")
    for lesson in lessons:
        if lesson.get("kind") == "practice":
            prereqs = lesson.get("prerequisites", [])
            if not any(
                item.startswith("1-l")
                for item in prereqs
            ):
                errors.append(f"{lesson['id']}: практика без лекции-опоры")
    return errors


def write_markdown(ktp: dict) -> None:
    course = ktp["course"]
    header = ktp["header"]
    hours = ktp["hours"]
    lines: list[str] = []
    lines.append("# Календарно-тематический план")
    lines.append("")
    lines.append(
        f"по МДК {course['code'].split()[-1]} «{course['title']}»"
    )
    lines.append("")
    lines.append(f"**{header['institution']}**")
    lines.append("")
    lines.append("**Рассмотрено на заседании цикловой комиссии**  ")
    lines.append("Протокол № ___ от «___» __________ 2026 г.")
    lines.append("")
    lines.append("**УТВЕРЖДАЮ**  ")
    lines.append("Заместитель директора по учебно-воспитательной работе  ")
    lines.append("________________ / _______________  ")
    lines.append("«___» __________ 2026 г.")
    lines.append("")
    lines.append(
        "**Председатель цикловой комиссии** ________________ / _______________  "
    )
    lines.append("**Методист** ________________  ")
    lines.append("«___» __________ 2026 г.")
    lines.append("")
    lines.append(
        f"**Специальность:** {course['specialty']} «Информационные системы "
        "и программирование»  "
    )
    lines.append(
        f"**Группа:** {course['group']}  **Курс:** {course['study_year']}  "
        f"**Семестр:** {course['semester']}  **Учебный год:** {course['year']}  "
    )
    lines.append(f"**Преподаватель:** {course['teacher']}")
    lines.append("")
    lines.append(
        f"**Общее количество часов — {hours['total']}, аудиторных — "
        f"{hours['teacher']}**, в том числе: теоретические занятия — "
        f"{hours['theory']}, практические занятия — {hours['practice']}, "
        f"лабораторные работы — {hours['lab']}, курсовая работа — "
        f"{hours['course_design']}, самостоятельная работа — {hours['selfstudy']}."
    )
    lines.append("")
    lines.append(
        f"Составлен в соответствии с {header['basis']}, принятой и "
        "утверждаемой в 2026 году."
    )
    lines.append("")
    lines.append(
        "| № занятия | Наименование разделов и тем / Наименование "
        "междисциплинарных курсов | Количество часов | Вид занятия | "
        "Наглядные пособия и ТСО | Домашнее задание для самостоятельной "
        "работы и рекомендованная литература |"
    )
    lines.append("|---:|---|---:|---|---|---|")
    for section in ktp["sections"]:
        lines.append(
            f"| | **Раздел {section['number']}. {section['title']}** | "
            f"**{section['hours']}** | | | |"
        )
        for lesson in section["lessons"]:
            homework = lesson["homework"].replace("Span<T>", "`Span<T>`")
            lines.append(
                f"| {lesson['number']} | {lesson['title']} | {lesson['hours']} | "
                f"{lesson_label(lesson)} | {lesson['visual']} | "
                f"{homework} |"
            )
    lines.append("")
    lines.append("## Информационное обеспечение обучения")
    lines.append("")
    lines.append("**Основная литература:**")
    lines.append("")
    for index, item in enumerate(MAIN_LITERATURE, 1):
        lines.append(f"{index}. {item}")
    lines.append("")
    lines.append("**Дополнительная литература:**")
    lines.append("")
    for index, item in enumerate(ADDITIONAL_LITERATURE, 1):
        lines.append(f"{index}. {item}")
    lines.append("")
    lines.append("**Интернет-ресурсы:**")
    lines.append("")
    for index, item in enumerate(INTERNET_RESOURCES, 1):
        lines.append(f"{index}. {item}")
    lines.append("")
    lines.append(
        "Преподаватель-разработчик _______________________ /_______________"
    )
    lines.append("")
    MD_PATH.write_text("\n".join(lines), encoding="utf-8")


def set_run_font(run, size: int = 12, bold: bool = False) -> None:
    run.font.name = "Times New Roman"
    run.font.size = Pt(size)
    run.bold = bold
    rpr = run._element.get_or_add_rPr()
    rfonts = rpr.get_or_add_rFonts()
    rfonts.set(qn("w:eastAsia"), "Times New Roman")
    rfonts.set(qn("w:cs"), "Times New Roman")


def set_run_size(run, size: int = 12) -> None:
    run.font.name = "Times New Roman"
    run.font.size = Pt(size)
    rpr = run._element.get_or_add_rPr()
    rfonts = rpr.get_or_add_rFonts()
    rfonts.set(qn("w:eastAsia"), "Times New Roman")
    rfonts.set(qn("w:cs"), "Times New Roman")


def clear_paragraph(paragraph) -> None:
    for run in list(paragraph.runs):
        run._element.getparent().remove(run._element)


def set_paragraph(paragraph, text: str, size: int = 12, bold: bool = False,
                  align=None) -> None:
    clear_paragraph(paragraph)
    if align is not None:
        paragraph.alignment = align
    run = paragraph.add_run(text)
    set_run_font(run, size=size, bold=bold)


def set_cell(cell, text: str, size: int = 10, bold: bool = False,
             align=WD_ALIGN_PARAGRAPH.LEFT) -> None:
    cell.text = ""
    paragraph = cell.paragraphs[0]
    paragraph.alignment = align
    parts = str(text).split("\n")
    run = paragraph.add_run(parts[0])
    for part in parts[1:]:
        run.add_break()
        run.add_text(part)
    set_run_font(run, size=size, bold=bold)
    cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER


def set_paragraph_lines(paragraph, lines: list[str], size: int = 10) -> None:
    clear_paragraph(paragraph)
    run = paragraph.add_run("\n".join(lines))
    set_run_font(run, size=size)


def add_cant_split(row) -> None:
    trpr = row._tr.get_or_add_trPr()
    if trpr.find(qn("w:cantSplit")) is None:
        trpr.append(OxmlElement("w:cantSplit"))


def set_table_widths(table, widths_twips: list[int]) -> None:
    """Синхронизирует gridCol и tcW, убирает отступ таблицы."""
    table.autofit = False
    for column, width in zip(table.columns, widths_twips):
        column.width = Emu(int(width * 635))
    for tr in table._tbl.tr_lst:
        grid_index = 0
        for tc in tr.tc_lst:
            tc_pr = tc.get_or_add_tcPr()
            span_el = tc_pr.find(qn("w:gridSpan"))
            span = int(span_el.get(qn("w:val"))) if span_el is not None else 1
            width = sum(widths_twips[grid_index:grid_index + span])
            tc_w = tc_pr.find(qn("w:tcW"))
            if tc_w is None:
                tc_w = OxmlElement("w:tcW")
                tc_pr.append(tc_w)
            tc_w.set(qn("w:w"), str(width))
            tc_w.set(qn("w:type"), "dxa")
            grid_index += span
    tbl_pr = table._tbl.tblPr
    tbl_w = tbl_pr.find(qn("w:tblW"))
    if tbl_w is None:
        tbl_w = OxmlElement("w:tblW")
        tbl_pr.append(tbl_w)
    tbl_w.set(qn("w:w"), str(sum(widths_twips)))
    tbl_w.set(qn("w:type"), "dxa")
    tbl_ind = tbl_pr.find(qn("w:tblInd"))
    if tbl_ind is not None:
        tbl_ind.set(qn("w:w"), "0")


def fit_table_width(table, target_twips: int) -> None:
    """Ужимает таблицу до ширины полосы набора, сохраняя пропорции колонок."""
    widths = [column.width for column in table.columns]
    total = sum(widths)
    if not total:
        return
    scale = (target_twips * 635) / total
    new_widths = [int(width * scale) for width in widths]
    new_widths[-1] += int(target_twips * 635) - sum(new_widths)
    new_twips = [round(width / 635) for width in new_widths]
    new_twips[-1] += target_twips - sum(new_twips)
    set_table_widths(table, new_twips)


def build_docx(ktp: dict) -> None:
    course = ktp["course"]
    header_data = ktp["header"]
    hours = ktp["hours"]
    doc = Document(str(TEMPLATE))

    # Шапка: абзацы 13–19.
    set_paragraph(
        doc.paragraphs[7],
        header_data.get("approved_by")
        or "Заместитель директора по учебно-воспитательной работе",
        size=12,
    )
    set_paragraph(
        doc.paragraphs[13],
        f"По междисциплинарному курсу {course['code']} «{course['title']}»",
        size=12,
        bold=True,
    )
    set_paragraph(
        doc.paragraphs[14],
        f"на {course['semester']} семестр {course['year']} учебного года, "
        f"курс {course['study_year']}, группа {course['group']}",
        size=12,
    )
    set_paragraph(
        doc.paragraphs[15],
        "Специальность 09.02.07 «Информационные системы и программирование»",
        size=12,
    )
    set_paragraph(
        doc.paragraphs[16],
        f"Преподаватель: {course['teacher']}",
        size=12,
    )
    set_paragraph(
        doc.paragraphs[17],
        f"Общее количество часов — {hours['total']}, аудиторных — "
        f"{hours['teacher']}",
        size=12,
    )
    set_paragraph(
        doc.paragraphs[18],
        f"в том числе: теоретические занятия — {hours['theory']}, "
        f"практические занятия — {hours['practice']}, лабораторные работы — "
        f"{hours['lab']}, курсовая работа — {hours['course_design']}, "
        f"самостоятельная работа — {hours['selfstudy']}",
        size=12,
        align=WD_ALIGN_PARAGRAPH.LEFT,
    )
    # В бланке у этого абзаца узкая область с висячим отступом; для
    # длинной строки часов выравниваем её по ширине соседних абзацев.
    doc.paragraphs[18].paragraph_format.left_indent = (
        doc.paragraphs[17].paragraph_format.left_indent
    )
    doc.paragraphs[18].paragraph_format.right_indent = (
        doc.paragraphs[17].paragraph_format.right_indent
    )
    doc.paragraphs[18].paragraph_format.first_line_indent = None
    set_paragraph(
        doc.paragraphs[9],
        "«_____» _____________ 2026 года",
        size=12,
    )
    set_paragraph(
        doc.paragraphs[19],
        f"Составлен в соответствии с {header_data['basis']}, принятой и "
        "утверждаемой в 2026 году.",
        size=12,
        bold=True,
    )

    # Таблица согласования.
    approval = doc.tables[0]
    considered = (
        header_data.get("considered_at")
        or "Рассмотрено на заседании цикловой комиссии"
    )
    set_cell(
        approval.rows[0].cells[0],
        f"{considered}\n______________________________________________",
        size=TABLE_FONT_SIZE,
    )
    protocol_value = header_data.get("protocol")
    if protocol_value:
        protocol = (
            protocol_value
            if protocol_value.lower().startswith("протокол")
            else f"Протокол {protocol_value}"
        )
    else:
        protocol = "Протокол № ___ от «___» __________ 2026 г."
    set_cell(approval.rows[1].cells[0], protocol, size=TABLE_FONT_SIZE)
    methodist = header_data.get("methodist")
    methodist_text = "Методист _____________________"
    if methodist:
        methodist_text = f"{methodist_text} {methodist}"
    set_cell(approval.rows[1].cells[2], methodist_text, size=TABLE_FONT_SIZE)
    chairman = header_data.get("chairman")
    chairman_text = "Председатель _________________ / "
    chairman_text += chairman or "_______________"
    set_cell(approval.rows[2].cells[0], chairman_text, size=TABLE_FONT_SIZE)
    set_cell(
        approval.rows[2].cells[2],
        "« ___ » _____________________ 2026 г.",
        size=TABLE_FONT_SIZE,
    )

    # Таблица занятий.
    table = doc.tables[1]
    header = table.rows[0]
    add_cant_split(header)
    for cell in header.cells:
        for paragraph in cell.paragraphs:
            for run in paragraph.runs:
                set_run_size(run, TABLE_FONT_SIZE)
    section_row = table.rows[1]
    merged = section_row.cells[0].merge(section_row.cells[-1])
    set_cell(
        merged,
        f"Раздел {ktp['sections'][0]['number']}. "
        f"{ktp['sections'][0]['title']} — {ktp['sections'][0]['hours']} ч",
        size=TABLE_FONT_SIZE,
        bold=True,
    )

    lessons = ktp["sections"][0]["lessons"]
    for index, lesson in enumerate(lessons):
        row = table.rows[index + 2]
        add_cant_split(row)
        set_cell(
            row.cells[0],
            lesson["number"],
            size=TABLE_FONT_SIZE,
            align=WD_ALIGN_PARAGRAPH.CENTER,
        )
        set_cell(row.cells[1], lesson["title"], size=TABLE_FONT_SIZE)
        set_cell(
            row.cells[2],
            lesson["hours"],
            size=TABLE_FONT_SIZE,
            align=WD_ALIGN_PARAGRAPH.CENTER,
        )
        set_cell(row.cells[3], lesson_label(lesson), size=TABLE_FONT_SIZE)
        set_cell(row.cells[4], lesson["visual"], size=TABLE_FONT_SIZE)
        set_cell(row.cells[5], lesson["homework"], size=TABLE_FONT_SIZE)

    # Удаляем лишние пустые строки шаблона.
    for row in list(table.rows)[2 + len(lessons):]:
        table._tbl.remove(row._tr)

    fit_table_width(table, 14700)
    fit_table_width(approval, 14500)

    # Информационное обеспечение.
    for index in (25, 27, 29):
        for run in doc.paragraphs[index].runs:
            set_run_size(run, 12)
    set_paragraph_lines(
        doc.paragraphs[26],
        [f"{i}. {item}" for i, item in enumerate(MAIN_LITERATURE, 1)],
        size=12,
    )
    set_paragraph_lines(
        doc.paragraphs[28],
        [f"{i}. {item}" for i, item in enumerate(ADDITIONAL_LITERATURE, 1)],
        size=12,
    )
    set_paragraph_lines(
        doc.paragraphs[30],
        [f"{i}. {item}" for i, item in enumerate(INTERNET_RESOURCES, 1)],
        size=12,
    )

    # В бланке после подписи остаются пустые абзацы, из-за которых
    # появляется лишняя страница. Убираем их, сохраняя подпись.
    for paragraph in list(doc.paragraphs)[34:]:
        if not paragraph.text.strip():
            paragraph._element.getparent().remove(paragraph._element)

    doc.save(str(DOCX_PATH))


def main() -> int:
    ktp = load_ktp()
    errors = validate(ktp)
    if errors:
        for error in errors:
            print(f"ERROR: {error}", file=sys.stderr)
        return 1
    write_markdown(ktp)
    build_docx(ktp)
    print("OK: ktp.md и ktp.docx собраны")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
