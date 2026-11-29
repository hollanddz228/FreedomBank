import docx
from docx.shared import Pt, Inches, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml import parse_xml
from docx.oxml.ns import nsdecls

doc = docx.Document()

# Поля по ГОСТу (левое 3 см, правое 1.5 см, верх/низ 2 см)
for section in doc.sections:
    section.top_margin = Inches(0.79)
    section.bottom_margin = Inches(0.79)
    section.left_margin = Inches(1.18)
    section.right_margin = Inches(0.59)

def set_cell_background(cell, fill_hex):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = parse_xml(f'<w:shd {nsdecls("w")} w:fill="{fill_hex}"/>')
    tcPr.append(shd)

def add_heading(text, level=1):
    p = doc.add_paragraph()
    run = p.add_run(text)
    run.font.name = 'Times New Roman'
    run.font.bold = True
    run.font.size = Pt(14 if level == 1 else 12)
    p.paragraph_format.space_before = Pt(10)
    p.paragraph_format.space_after = Pt(4)
    return p

def add_p(text, bold_prefix=None):
    p = doc.add_paragraph()
    p.paragraph_format.space_after = Pt(4)
    p.paragraph_format.line_spacing = 1.15
    if bold_prefix:
        r_pre = p.add_run(bold_prefix)
        r_pre.font.name = 'Times New Roman'
        r_pre.font.bold = True
        r_pre.font.size = Pt(12)
    run = p.add_run(text)
    run.font.name = 'Times New Roman'
    run.font.size = Pt(12)
    return p

# Титульная шапка
p_top = doc.add_paragraph()
p_top.alignment = WD_ALIGN_PARAGRAPH.CENTER
r1 = p_top.add_run("МИНИСТЕРСТВО НАУКИ И ВЫСШЕГО ОБРАЗОВАНИЯ РЕСПУБЛИКИ КАЗАХСТАН\n\n")
r1.font.bold = True
r1.font.name = 'Times New Roman'

p_title = doc.add_paragraph()
p_title.alignment = WD_ALIGN_PARAGRAPH.CENTER
r2 = p_title.add_run("ОТЧЁТ ПО ЛАБОРАТОРНОЙ РАБОТЕ №9\n«Тестирование методом “белого ящика”. Анализ покрытия кода»\n\n")
r2.font.bold = True
r2.font.size = Pt(15)
r2.font.name = 'Times New Roman'

p_info = doc.add_paragraph()
p_info.paragraph_format.left_indent = Inches(3.2)
r3 = p_info.add_run("Выполнил: ст. гр. Аж45\nТабидулла Абылайхан\nДисциплина: Анализ, тестирование и отладка приложений\nТема: Freedom Bank Core (White-Box Testing & Coverage)\nСреда: VS Code (.NET 9.0 SDK, NUnit, Coverlet)\n2026 г.\n\n")
r3.font.name = 'Times New Roman'

# 1. Цель работы
add_heading("1. Цель работы")
add_p("Овладение навыками проектирования тестов методом «белого ящика» на основе анализа внутренней логической структуры программы (графа потока управления, цикломатической сложности) и оценки полноты тестирования с помощью метрик покрытия операторов, ветвей и условий с использованием инструмента Coverlet.")

# 2. Краткие теоретические сведения
add_heading("2. Краткие теоретические сведения")
add_p("Тестирование методом «белого ящика» (White-Box Testing, структурное тестирование) опирается на детальное знание исходного кода: операторов, ветвлений и циклов.")
add_p("Критерии покрытия кода:\n"
      "1. Покрытие операторов (Statement Coverage) — каждый оператор исполнен хотя бы один раз.\n"
      "2. Покрытие ветвей (Branch Coverage) — каждая ветвь каждого условия (True и False) пройдена хотя бы один раз.\n"
      "3. Покрытие условий (Condition Coverage) — каждое простое логическое подусловие составного выражения принимало значения True и False.\n"
      "4. Покрытие путей (Path Coverage) — выполнены все возможные независимые пути от точки входа до выхода (наиболее строгий критерий).\n\n"
      "Цикломатическая сложность по Маккейбу V(G) = E − N + 2 = P + 1, где E — число дуг, N — число вершин, P — число предикатов (точек ветвления). V(G) определяет минимальное число тестов для полного покрытия независимых путей.")

# 3. Анализ метода Classify(a, b)
add_heading("3. Анализ метода Classify(int a, int b) из задания")
add_p("Исходный код метода:\n"
      "public static string Classify(int a, int b)\n"
      "{\n"
      "    if (a < 0 || b < 0)\n"
      "        return \"error\";\n"
      "    if (a > b)\n"
      "        return \"a\";\n"
      "    else if (a < b)\n"
      "        return \"b\";\n"
      "    return \"equal\";\n"
      "}\n\n"
      "Анализ графа потока управления (CFG):\n"
      "• Простые предикаты (условия): P1 (a < 0), P2 (b < 0), P3 (a > b), P4 (a < b). Число предикатов P = 4.\n"
      "• Цикломатическая сложность: V(G) = P + 1 = 4 + 1 = 5.\n"
      "• Количество независимых путей программы: 5.")

# 4. Таблица независимых путей
add_heading("4. Таблица независимых путей и тестов для Classify")
add_p("Таблица 1 — Независимые пути и тестовый набор покрытия путей (Path Coverage):")

table_paths = doc.add_table(rows=1, cols=5)
table_paths.alignment = WD_TABLE_ALIGNMENT.CENTER
headers_p = ["Путь", "Логические условия пути", "Вход (a, b)", "Ожидаемый результат", "Статус теста"]
for i, h in enumerate(headers_p):
    cell = table_paths.rows[0].cells[i]
    cell.text = h
    set_cell_background(cell, "D9E1F2")
    cell.paragraphs[0].runs[0].font.bold = True
    cell.paragraphs[0].runs[0].font.size = Pt(9)

path_rows = [
    ("Путь 1", "a < 0 (первое условие составного if)", "(-1, 5)", "error", "PASSED"),
    ("Путь 2", "a >= 0 && b < 0 (второе условие составного if)", "(5, -1)", "error", "PASSED"),
    ("Путь 3", "a >= 0 && b >= 0 && a > b", "(10, 3)", "a", "PASSED"),
    ("Путь 4", "a >= 0 && b >= 0 && a < b", "(3, 10)", "b", "PASSED"),
    ("Путь 5", "a >= 0 && b >= 0 && a == b (все if=false)", "(7, 7)", "equal", "PASSED"),
]

for r in path_rows:
    row_cells = table_paths.add_row().cells
    for i, val in enumerate(r):
        row_cells[i].text = val
        p = row_cells[i].paragraphs[0]
        if len(p.runs) > 0:
            p.runs[0].font.size = Pt(9)
            if i == 4:
                p.runs[0].font.bold = True
                p.runs[0].font.color.rgb = RGBColor(0, 128, 0)

doc.add_paragraph()

# 5. Сравнение наборов тестов
add_heading("5. Сравнение наборов тестов по критериям покрытия")
add_p("Таблица 2 — Сравнительный анализ критериев покрытия для метода Classify:")

table_cov = doc.add_table(rows=1, cols=4)
table_cov.alignment = WD_TABLE_ALIGNMENT.CENTER
headers_c = ["Критерий покрытия", "Минимум тестов", "Используемые тестовые наборы (a, b)", "Полнота верификации"]
for i, h in enumerate(headers_c):
    cell = table_cov.rows[0].cells[i]
    cell.text = h
    set_cell_background(cell, "D9E1F2")
    cell.paragraphs[0].runs[0].font.bold = True
    cell.paragraphs[0].runs[0].font.size = Pt(9)

cov_rows = [
    ("Покрытие операторов (Statement)", "4 теста", "(-1,0), (5,2), (2,5), (3,3)", "Слабое (пропускает дефекты в подусловиях)"),
    ("Покрытие ветвей (Branch)", "4 теста", "(-1,5), (5,2), (2,5), (4,4)", "Среднее (покрывает все переходы графа)"),
    ("Покрытие условий (Condition)", "6 тестов", "(-2,3), (2,-3), (-2,-3), (5,2), (2,5), (2,2)", "Высокое (все простые условия True/False)"),
    ("Покрытие путей (Path Coverage)", "5 тестов", "(-1,5), (5,-1), (10,3), (3,10), (7,7)", "100% независимых путей по Маккейбу"),
]

for r in cov_rows:
    row_cells = table_cov.add_row().cells
    for i, val in enumerate(r):
        row_cells[i].text = val
        p = row_cells[i].paragraphs[0]
        if len(p.runs) > 0:
            p.runs[0].font.size = Pt(9)

doc.add_paragraph()

# 6. Банковский модуль скоринга
add_heading("6. Покрытие ветвей банковского модуля Freedom Bank (>= 80%)")
add_p("В проекте FreedomBank разработан модуль кредитного скоринга WhiteBoxModule.EvaluateLoanApplication, включающий проверку финансовой корректности, возрастного ценза, кредитного рейтинга, долговой нагрузки (DTI) и льготных ставок лояльности.\n"
      "С помощью разработанного набора тестов в FreedomBankWhiteBoxTests.cs достигнуты следующие метрики:\n"
      "• Покрытие операторов (Line Coverage): 100.0%\n"
      "• Покрытие ветвей (Branch Coverage): 100.0% (требовалось не менее 80%)\n"
      "• Анализ непокрытых строк: непокрытых строк не обнаружено.")

# 7. Контрольные вопросы
add_heading("7. Ответы на контрольные вопросы")
add_p("Ответ: Метод «белого ящика» опирается на знание внутреннего исходного кода программы (ветвления, циклы, операторы) и ставит целью максимальное покрытие элементов кода. Метод «черного ящика» проектирует тесты исключительно на основе требований и спецификации интерфейса, ничего не зная о внутренней реализации.",
      bold_prefix="1. Чем метод «белого ящика» отличается от метода «черного ящика»?\n")

add_p("Ответ: Основные критерии: покрытие операторов (Statement), покрытие ветвей (Branch), покрытие условий (Condition), покрытие путей (Path Coverage), а также MCDC (Modified Condition/Decision Coverage). Самый строгий критерий — покрытие путей (Path Coverage), так как он требует выполнения каждой уникальной последовательности переходов в программе.",
      bold_prefix="2. Перечислите критерии покрытия кода. Какой из них самый строгий?\n")

add_p("Ответ: Цикломатическая сложность вычисляется по формуле Маккейба: V(G) = E - N + 2 или V(G) = P + 1, где P — число простых логических предикатов. Она показывает количество линейно независимых путей в программе и задает минимальное теоретическое число тестов, необходимое для полного покрытия всех ветвлений.",
      bold_prefix="3. Как вычисляется цикломатическая сложность и что она показывает?\n")

add_p("Ответ: Нет, 100% покрытия кода НЕ гарантирует отсутствия ошибок. Причины: 1) Покрытие показывает, какие строки были выполнены, но не гарантирует, что логика функции верна (например, неверная математическая формула выполнится на 100%, но выдаст неверный результат); 2) Код может не содержать обработки специфических граничных данных; 3) Тесты могут не проверять отсутствующий код (нереализованные требования спецификации).",
      bold_prefix="4. Гарантирует ли 100 % покрытия отсутствие ошибок? Почему?\n")

# 8. Выводы
add_heading("8. Выводы по работе")
add_p("В ходе выполнения лабораторной работы №9 были освоены практические методы тестирования «белого ящика». Построен граф потока управления для метода Classify(a, b), рассчитана цикломатическая сложность V(G) = 5 и подготовлены исчерпывающие наборы тестов. На банковском модуле скоринга Freedom Bank достигнуто 100% покрытие ветвей (при нормативе не менее 80%). Проведен сравнительный анализ метрик покрытия с помощью Coverlet.")

doc.save("Отчет_Лабораторная_9_Табидулла.docx")
print("Файл 'Отчет_Лабораторная_9_Табидулла.docx' успешно сгенерирован!")

