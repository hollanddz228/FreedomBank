import docx
from docx.shared import Pt, Inches, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn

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
r2 = p_title.add_run("ОТЧЁТ ПО ЛАБОРАТОРНОЙ РАБОТЕ №5\n«Ручное тестирование, генерация тестов»\n\n")
r2.font.bold = True
r2.font.size = Pt(15)
r2.font.name = 'Times New Roman'

p_info = doc.add_paragraph()
p_info.paragraph_format.left_indent = Inches(3.2)
r3 = p_info.add_run("Выполнил: ст. гр. Аж45\nТабидулла Абылайхан\nДисциплина: Анализ, тестирование и отладка приложений\nТема проекта: Freedom Bank SuperApp Core\nСреда: VS Code (.NET 9.0 SDK, NUnit)\n2026 г.\n\n")
r3.font.name = 'Times New Roman'

# 1. Цель работы
add_heading("1. Цель работы")
add_p("Овладение практическими навыками ручного тестирования программного обеспечения, составления спецификаций тестовых случаев (Test Cases), построения матриц трассируемости требований (Traceability Matrix) и проектирования автоматизированной генерации тестов на основе классов эквивалентности и граничных значений.")

# 2. Общие сведения
add_heading("2. Краткие теоретические сведения")
add_p("Ручное тестирование представляет собой выполнение задокументированной процедуры тестирования человеком-тестировщиком без использования средств автоматизации на этапе выполнения. Основными артефактами ручного тестирования являются Тестовые случаи (Test Cases) и Чек-листы.")
add_p("Для обеспечения полноты тестирования и поддержания тестового набора решаются следующие ключевые задачи:\n"
      "1. Анализ степени покрытия продукта тестами на основании описания тестового набора.\n"
      "2. Трассируемость: поиск тестов по функциям и определение функций, затрагиваемых конкретным тестом (Requirements Traceability Matrix).\n"
      "3. Генерация тестов (Test Generation): проектирование тестов с использованием граничных значений (Boundary Value Analysis) и классов эквивалентности (Equivalence Partitioning).")

# 3. Новая функциональность
add_heading("3. Описание тестируемой бизнес-логики Freedom Bank")
add_p("Для исключения дублирования предыдущих лабораторных работ в ядро Freedom Bank были внедрены новые финансовые модули:\n"
      "• Статусы счетов и карт (AccountStatus: Active, Frozen, Blocked) с возможностью заморозки карты клиентом и блокировки банком.\n"
      "• Программа лояльности Freedom Cashback (PayBillWithCashback): начисление кешбэка при оплате услуг с динамическими ставками (1% – 50%).\n"
      "• Система управления суточными лимитами (DailyLimit и SpentToday) для защиты от мошеннических списаний (Anti-Fraud).\n"
      "• Модуль промокодов SuperApp (ApplyPromoCode): зачисление приветственных бонусов (FREEDOM2026, SUPERAPP, INVESTBONUS).")

# 4. Спецификация тестовых случаев (Таблица)
add_heading("4. Спецификация тестовых случаев для ручного тестирования")
add_p("В соответствии с заданием разработаны детальные тестовые сценарии:")

table_cases = doc.add_table(rows=1, cols=6)
table_cases.alignment = WD_TABLE_ALIGNMENT.CENTER
headers = ["ID", "Название тест-кейса", "Входные данные", "Ожидаемый результат", "Фактический результат", "Статус"]
hdr_cells = table_cases.rows[0].cells
for i, title in enumerate(headers):
    hdr_cells[i].text = title
    set_cell_background(hdr_cells[i], "D9E1F2")
    hdr_cells[i].paragraphs[0].runs[0].font.bold = True
    hdr_cells[i].paragraphs[0].runs[0].font.size = Pt(10)

test_data_rows = [
    ("TC-MAN-01", "Оплата с начислением кешбэка 3%", "Сумма: 15 000 KZT, ставка: 3%", "Списание 15 000 KZT, начисление кешбэка 450 KZT", "Списано 15 000 KZT, кешбэк 450 KZT", "PASSED"),
    ("TC-MAN-02", "Защита при заморозке счета (Card Freeze)", "Попытка перевода 5000 KZT со счета Frozen", "Блокировка операции: InvalidOperationException, баланс неизменен", "Исключение перехвачено, баланс 50 000 KZT сохранен", "PASSED"),
    ("TC-MAN-03", "Проверка суточного лимита (границы)", "Транзакция 1: 100 000 KZT, Транзакция 2: 1 KZT", "Транзакция 1 одобрена, Транзакция 2 заблокирована", "Лимит исчерпан, 2-я операция отклонена", "PASSED"),
    ("TC-MAN-04", "Активация промокода Freedom SuperApp", "Промокод: 'FREEDOM2026'", "Зачисление бонуса 500 KZT, баланс увеличен", "Бонус 500 KZT успешно начислен", "PASSED"),
]

for row in test_data_rows:
    row_cells = table_cases.add_row().cells
    for i, val in enumerate(row):
        row_cells[i].text = val
        p = row_cells[i].paragraphs[0]
        if len(p.runs) > 0:
            p.runs[0].font.size = Pt(9)
            if i == 5:
                p.runs[0].font.bold = True
                p.runs[0].font.color.rgb = RGBColor(0, 128, 0)

doc.add_paragraph()

# 5. Матрица трассируемости (Таблица)
add_heading("5. Матрица трассируемости требований (Requirements Traceability Matrix)")
add_p("Матрица связывает бизнес-требования системы, функции реализации в коде и разработанные тесты:")

table_mat = doc.add_table(rows=1, cols=4)
table_mat.alignment = WD_TABLE_ALIGNMENT.CENTER
mat_headers = ["ID Требования", "Бизнес-требование", "Функция реализации в коде", "Связанные тесты"]
mat_hdr_cells = table_mat.rows[0].cells
for i, title in enumerate(mat_headers):
    mat_hdr_cells[i].text = title
    set_cell_background(mat_hdr_cells[i], "D9E1F2")
    mat_hdr_cells[i].paragraphs[0].runs[0].font.bold = True
    mat_hdr_cells[i].paragraphs[0].runs[0].font.size = Pt(10)

mat_rows = [
    ("REQ-01", "Начисление кешбэка при оплате услуг", "FreedomBankService.PayBillWithCashback()", "TC-MAN-01, Gen_Cashback_* (6 тестов)"),
    ("REQ-02", "Заморозка карты и блокировка списаний", "FreedomBankService.FreezeAccount(), UnfreezeAccount()", "TC-MAN-02, Gen_Status_Frozen"),
    ("REQ-03", "Контроль суточного лимита (Anti-Fraud)", "FreedomBankService.ExecuteTransfer(), PayBillWithCashback()", "TC-MAN-03, Gen_DailyLimit_* (3 теста)"),
    ("REQ-04", "Активация промокодов в SuperApp", "FreedomBankService.ApplyPromoCode()", "TC-MAN-04, Gen_Promo_* (6 тестов)"),
    ("REQ-05", "Блокировка компрометированных счетов", "FreedomBankService.BlockAccount()", "Gen_Status_Blocked"),
]

for row in mat_rows:
    row_cells = table_mat.add_row().cells
    for i, val in enumerate(row):
        row_cells[i].text = val
        p = row_cells[i].paragraphs[0]
        if len(p.runs) > 0:
            p.runs[0].font.size = Pt(9)

doc.add_paragraph()

# 6. Генерация тестов и интерактивный модуль
add_heading("6. Интерактивный модуль ручного тестирования и генерация тестов")
add_p("В проекте реализованы две взаимодополняющие подсистемы:\n"
      "1. Интерактивное консольное приложение FreedomBank.ManualTester (запуск через dotnet run --project FreedomBank.ManualTester) — позволяет человеку-тестировщику вручную в пошаговом режиме проходить тест-кейсы, вводить произвольные параметры, контролировать остатки счетов и фиксировать статусы прохождения.\n"
      "2. Автоматизированная генерация тестов в FreedomBankGeneratedTests.cs с использованием NUnit [TestCaseSource] и [TestCase] — автоматически сгенерировано 18 параметризованных тестов на основе граничных значений (0%, 1%, 2%, 5%, 10%, 50% кешбэка; лимит - 1, лимит, лимит + 1; матрица статусов Active/Frozen/Blocked).")

# 7. Результаты тестирования
add_heading("7. Результаты выполнения автоматизированного прогона")
add_p("Результаты прогона всех тестов (системных и сгенерированных) в тестовом раннере .NET 9.0:\n"
      "• Общее количество тестов в проекте: 25\n"
      "• Пройдено успешно: 25 (100%)\n"
      "• Ошибок / Провалено: 0\n"
      "• Время выполнения: 0.78 сек.\n\n"
      "Все сгенерированные тесты для программы лояльности, лимитов, промокодов и матрицы статусов счетов успешно подтвердили корректность заложенной логики.")

# 8. Выводы
add_heading("8. Выводы по работе")
add_p("В ходе выполнения лабораторной работы №5 были успешно освоены навыки ручного тестирования программного обеспечения. Составлена подробная спецификация тестовых случаев и матрица трассируемости требований, гарантирующая полное покрытие функций. Разработано специализированное интерактивное приложение для ручного тестирования и внедрена система параметризованной генерации тестов по методологии анализа граничных значений и классов эквивалентности.")

doc.save("Отчет_Лабораторная_5_Табидулла.docx")
print("Файл 'Отчет_Лабораторная_5_Табидулла.docx' успешно сгенерирован!")

