#!/usr/bin/env python3
"""Сборка syllabus/rp.docx из syllabus/rp.md.

Шаблон templates/rp-pm.docx не содержит плейсхолдеров docxtpl, поэтому
документ собирается из размеченного текста с сохранением структуры бланка:
титульный лист, содержание, разделы 1–5, таблицы. Отклонение фиксируется
в docs/rp-review.md.
"""

from __future__ import annotations

import re
import sys
from pathlib import Path

from docx import Document
from docx.enum.section import WD_ORIENT
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

ROOT = Path(__file__).resolve().parent.parent
MD = ROOT / "syllabus" / "rp.md"
OUT = ROOT / "syllabus" / "rp.docx"


def set_cell_shading(cell, color: str) -> None:
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear")
    shd.set(qn("w:color"), "auto")
    shd.set(qn("w:fill"), color)
    tc_pr.append(shd)


def set_repeat_table_header(row) -> None:
    tr_pr = row._tr.get_or_add_trPr()
    tbl_header = OxmlElement("w:tblHeader")
    tbl_header.set(qn("w:val"), "true")
    tr_pr.append(tbl_header)


def set_row_cant_split(row) -> None:
    tr_pr = row._tr.get_or_add_trPr()
    cant_split = OxmlElement("w:cantSplit")
    cant_split.set(qn("w:val"), "true")
    tr_pr.append(cant_split)


def add_page_field(paragraph) -> None:
    run = paragraph.add_run()
    fld_char1 = OxmlElement("w:fldChar")
    fld_char1.set(qn("w:fldCharType"), "begin")
    instr_text = OxmlElement("w:instrText")
    instr_text.set(qn("xml:space"), "preserve")
    instr_text.text = " PAGE "
    fld_char2 = OxmlElement("w:fldChar")
    fld_char2.set(qn("w:fldCharType"), "end")
    run._r.append(fld_char1)
    run._r.append(instr_text)
    run._r.append(fld_char2)


def add_runs(paragraph, text: str) -> None:
    """Добавляет текст с поддержкой **жирного**."""
    parts = re.split(r"(\*\*.+?\*\*)", text)
    for part in parts:
        if not part:
            continue
        if part.startswith("**") and part.endswith("**"):
            run = paragraph.add_run(part[2:-2])
            run.bold = True
        else:
            paragraph.add_run(part)


def style_paragraph(paragraph, style_name: str) -> None:
    try:
        paragraph.style = style_name
    except KeyError:
        pass


def add_heading(doc, text: str, level: int):
    p = doc.add_paragraph()
    style_paragraph(p, f"Heading {level}")
    run = p.add_run(text)
    run.bold = True
    run.font.name = "Times New Roman"
    run._element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")
    if level == 1:
        run.font.size = Pt(16)
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(12)
    elif level == 2:
        run.font.size = Pt(14)
        p.paragraph_format.space_before = Pt(12)
        p.paragraph_format.space_after = Pt(6)
        p.paragraph_format.keep_with_next = True
    elif level == 3:
        run.font.size = Pt(12)
        p.paragraph_format.space_before = Pt(10)
        p.paragraph_format.space_after = Pt(4)
        p.paragraph_format.keep_with_next = True
    else:
        run.font.size = Pt(12)
        run.italic = False
        p.paragraph_format.space_before = Pt(8)
        p.paragraph_format.space_after = Pt(3)
        p.paragraph_format.keep_with_next = True
    return p


def add_body(doc, text: str, first_indent: bool = True):
    p = doc.add_paragraph()
    style_paragraph(p, "Normal")
    add_runs(p, text)
    pf = p.paragraph_format
    pf.space_before = Pt(0)
    pf.space_after = Pt(6)
    pf.line_spacing_rule = WD_LINE_SPACING.SINGLE
    pf.line_spacing = 1.15
    if first_indent:
        pf.first_line_indent = Cm(1.25)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    return p


def add_bullet(doc, text: str):
    p = doc.add_paragraph(style="List Bullet")
    add_runs(p, text)
    pf = p.paragraph_format
    pf.space_before = Pt(0)
    pf.space_after = Pt(2)
    pf.line_spacing = 1.15
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    return p


def parse_table(lines: list[str]):
    rows = []
    for line in lines:
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if all(re.fullmatch(r":?-{3,}:?", c) for c in cells if c):
            continue
        rows.append(cells)
    return rows


def add_table(doc, rows: list[list[str]]):
    if not rows:
        return
    ncols = max(len(r) for r in rows)
    rows = [r + [""] * (ncols - len(r)) for r in rows]
    table = doc.add_table(rows=len(rows), cols=ncols)
    table.style = "Table Grid"
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = True

    for ri, row in enumerate(rows):
        for ci, text in enumerate(row):
            cell = table.cell(ri, ci)
            cell.text = ""
            p = cell.paragraphs[0]
            p.paragraph_format.space_before = Pt(1)
            p.paragraph_format.space_after = Pt(1)
            p.paragraph_format.line_spacing = 1.0
            run = p.add_run(text)
            run.font.name = "Times New Roman"
            run._element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")
            run.font.size = Pt(7 if ncols >= 8 else (8 if ncols >= 6 else (8.5 if ncols == 3 else 9)))
            if ri == 0:
                run.bold = True
                set_cell_shading(cell, "E7E6E6")
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            else:
                p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    set_repeat_table_header(table.rows[0])
    for row in table.rows:
        set_row_cant_split(row)
    widths = {
        2: [12.0, 5.5],
        3: [4.6, 8.4, 4.8],
        4: [3.3, 10.2, 1.8, 2.3],
        5: [0.9, 3.2, 9.1, 1.2, 3.0],
        6: [1.1, 1.8, 8.3, 1.1, 3.2, 1.7],
        8: [1.8, 3.4, 1.3, 2.2, 2.2, 2.5, 1.7, 2.7],
        9: [2.6, 3.6, 1.2, 1.3, 1.7, 2.6, 1.4, 1.4, 1.7],
    }
    if ncols in widths:
        table.autofit = False
        for idx, width in enumerate(widths[ncols]):
            table.columns[idx].width = Cm(width)
        for row in table.rows:
            for idx, width in enumerate(widths[ncols]):
                row.cells[idx].width = Cm(width)
        tbl_pr = table._tbl.tblPr
        layout = OxmlElement("w:tblLayout")
        layout.set(qn("w:type"), "fixed")
        tbl_pr.append(layout)
    doc.add_paragraph().paragraph_format.space_after = Pt(2)
    return table


def build(page_numbers: dict[str, str] | None = None) -> None:
    page_numbers = page_numbers or {}
    text = MD.read_text(encoding="utf-8")
    lines = text.splitlines()

    doc = Document()
    section = doc.sections[0]
    section.orientation = WD_ORIENT.PORTRAIT
    section.page_width = Cm(21.0)
    section.page_height = Cm(29.7)
    section.top_margin = Cm(1.8)
    section.bottom_margin = Cm(1.8)
    section.left_margin = Cm(2.0)
    section.right_margin = Cm(1.2)

    normal = doc.styles["Normal"]
    normal.font.name = "Times New Roman"
    normal.font.size = Pt(12)
    normal.element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")

    # Колонтитул с номером страницы.
    footer_p = section.footer.paragraphs[0]
    footer_p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    add_page_field(footer_p)
    for run in footer_p.runs:
        run.font.name = "Times New Roman"
        run.font.size = Pt(10)

    doc.core_properties.title = (
        "Рабочая программа ПМ.01 «Разработка модулей программного обеспечения "
        "для компьютерных систем»"
    )
    doc.core_properties.subject = "09.02.07, группа ИБ-243, 2026/2027"
    doc.core_properties.author = "ГБПОУ СКС"

    i = 0
    title_mode = True
    while i < len(lines):
        line = lines[i].rstrip()
        stripped = line.strip()

        if not stripped:
            i += 1
            continue

        # Таблицы.
        if stripped.startswith("|") and stripped.endswith("|"):
            block = []
            while i < len(lines):
                s = lines[i].strip()
                if s.startswith("|") and s.endswith("|"):
                    block.append(s)
                    i += 1
                else:
                    break
            add_table(doc, parse_table(block))
            continue

        # Заголовки.
        if stripped.startswith("#"):
            level = len(stripped) - len(stripped.lstrip("#"))
            heading_text = stripped[level:].strip()
            if heading_text == "СОДЕРЖАНИЕ":
                doc.add_page_break()
                add_heading(doc, heading_text, 2)
                # Статическое содержание: разделы и номера страниц.
                contents = [
                    ("1. Паспорт рабочей программы профессионального модуля", "1"),
                    ("2. Результаты освоения профессионального модуля", "2"),
                    ("3. Структура и содержание профессионального модуля", "3"),
                    ("4. Условия реализации программы профессионального модуля", "4"),
                    ("5. Контроль и оценка результатов освоения профессионального модуля", "5"),
                ]
                table = doc.add_table(rows=1, cols=2)
                table.style = "Table Grid"
                table.alignment = WD_TABLE_ALIGNMENT.CENTER
                hdr = table.rows[0]
                hdr.cells[0].text = "Раздел"
                hdr.cells[1].text = "Страница"
                for cell in hdr.cells:
                    for p in cell.paragraphs:
                        for r in p.runs:
                            r.bold = True
                            r.font.name = "Times New Roman"
                            r.font.size = Pt(11)
                for title, fallback in contents:
                    row = table.add_row()
                    row.cells[0].text = title
                    row.cells[1].text = page_numbers.get(title, fallback)
                    for cell in row.cells:
                        for p in cell.paragraphs:
                            p.paragraph_format.space_before = Pt(2)
                            p.paragraph_format.space_after = Pt(2)
                            for r in p.runs:
                                r.font.name = "Times New Roman"
                                r.font.size = Pt(11)
                doc.add_paragraph()
                i += 1
                # Пропускаем текстовый список содержания из Markdown:
                # в DOCX он заменён таблицей с номерами страниц.
                while i < len(lines) and not lines[i].strip().startswith("#"):
                    i += 1
                continue

            if level == 1:
                p = add_heading(doc, heading_text, 1)
                title_mode = False
            elif level == 2:
                # Перед каждым крупным разделом — новая страница.
                if re.match(r"^[1-5]\.", heading_text):
                    doc.add_page_break()
                add_heading(doc, heading_text, 2)
            elif level == 3:
                add_heading(doc, heading_text, 3)
            else:
                add_heading(doc, heading_text, 4)
            i += 1
            continue

        # Списки.
        if stripped.startswith("- "):
            add_bullet(doc, stripped[2:].strip())
            i += 1
            continue

        # Подзаголовок и специальность титульного листа.
        if stripped.startswith("**ПМ.01"):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            add_runs(p, stripped)
            for r in p.runs:
                r.font.name = "Times New Roman"
                r.font.size = Pt(14)
            i += 1
            continue
        if stripped.startswith("специальности"):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            r = p.add_run(stripped)
            r.font.name = "Times New Roman"
            r.font.size = Pt(14)
            i += 1
            continue

        # Титульный лист: выравнивание по центру/справа.
        if title_mode:
            if stripped.startswith("МИНИСТЕРСТВО"):
                p = doc.add_paragraph()
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
                r = p.add_run(stripped)
                r.bold = True
                r.font.name = "Times New Roman"
                r.font.size = Pt(12)
            elif stripped.startswith("Государственное бюджетное"):
                p = doc.add_paragraph()
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
                r = p.add_run(stripped)
                r.font.name = "Times New Roman"
                r.font.size = Pt(12)
            elif (
                stripped == "УТВЕРЖДАЮ"
                or stripped.startswith("Заместитель директора")
                or stripped.startswith("________________ Е.В.")
                or stripped.startswith("«____»")
            ):
                p = doc.add_paragraph()
                p.alignment = WD_ALIGN_PARAGRAPH.RIGHT
                r = p.add_run(stripped)
                r.font.name = "Times New Roman"
                r.font.size = Pt(12)
            elif stripped.startswith("специальности"):
                p = doc.add_paragraph()
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
                r = p.add_run(stripped)
                r.font.name = "Times New Roman"
                r.font.size = Pt(14)
            elif stripped.startswith("**ПМ.01"):
                p = doc.add_paragraph()
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
                add_runs(p, stripped)
                for r in p.runs:
                    r.font.name = "Times New Roman"
                    r.font.size = Pt(14)
            else:
                add_body(doc, stripped, first_indent=False)
            i += 1
            continue

        add_body(doc, stripped)
        i += 1

    OUT.parent.mkdir(parents=True, exist_ok=True)
    doc.save(OUT)
    print(f"written {OUT}")


if __name__ == "__main__":
    nums = {}
    if len(sys.argv) > 1 and Path(sys.argv[1]).exists():
        import json

        nums = json.loads(Path(sys.argv[1]).read_text(encoding="utf-8"))
    build(nums)
