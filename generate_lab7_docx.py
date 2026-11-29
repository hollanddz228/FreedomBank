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
r2 = p_title.add_run("ОТЧЁТ ПО ЛАБОРАТОРНОЙ РАБОТЕ №7\n«Отладка приложений»\n\n")
r2.font.bold = True
r2.font.size = Pt(15)
r2.font.name = 'Times New Roman'

p_info = doc.add_paragraph()
p_info.paragraph_format.left_indent = Inches(3.2)
r3 = p_info.add_run("Выполнил: ст. гр. Аж45\nТабидулла Абылайхан\nДисциплина: Анализ, тестирование и отладка приложений\nТема проекта: Freedom Bank SuperApp Core\nСреда: Visual Studio / VS Code (.NET 9.0 SDK, NUnit)\n2026 г.\n\n")
r3.font.name = 'Times New Roman'

# 1. Цель работы
add_heading("1. Цель работы")
add_p("Овладение практическими навыками поиска, локализации и устранения синтаксических, логических ошибок и ошибок времени выполнения в программном коде на C# с использованием встроенного интерактивного отладчика среды разработки (точки останова, условные точки останова, пошаговое выполнение, окна Locals/Watch, анализ стека вызовов Call Stack).")

# 2. Краткие теоретические сведения
add_heading("2. Краткие теоретические сведения")
add_p("Отладка (debugging) — процесс обнаружения, локализации и устранения дефектов в ПО. В отличие от тестирования, фиксирующего факт наличия дефекта, отладка отвечает на вопрос: «где именно в коде кроется ошибка и какова ее причина?».")
add_p("Классификация ошибок:\n"
      "1. Синтаксические — несоответствие грамматике языка C#, обнаруживаются компилятором.\n"
      "2. Ошибки времени выполнения (Runtime Errors) — исключения (IndexOutOfRangeException, NullReferenceException, DivideByZeroException).\n"
      "3. Логические ошибки — программа не завершается аварийно, но выдает неверный результат из-за дефекта алгоритма (наиболее сложны в обнаружении).")
add_p("Основные инструменты отладчика:\n"
      "• Точка останова (Breakpoint, F9) — приостановка выполнения программы на целевой строке.\n"
      "• Условная точка останова (Conditional Breakpoint) — прерывание при выполнении условия (например, month == 6 или i == length).\n"
      "• Пошаговое выполнение: Step Into (F11, заход в метод), Step Over (F10, шаг без захода), Step Out (Shift+F11, выход из метода).\n"
      "• Окна переменных: Locals (локальные переменные текущего фрейма), Watch (пользовательские наблюдаемые выражения).\n"
      "• Call Stack (стек вызовов) — цепочка вызовов методов, приведшая к текущему состоянию.")

# 3. Исходный код с дефектами
add_heading("3. Анализ исходного фрагмента кода из задания")
add_p("В задании предложен фрагмент метода вычисления среднего значения массива:\n"
      "static double Average(int[] data)\n"
      "{\n"
      "    int sum = 0;\n"
      "    for (int i = 1; i <= data.Length; i++)\n"
      "        sum += data[i];\n"
      "    return sum / data.Length;\n"
      "}\n\n"
      "В ходе предварительного анализа выявлено 4 критических дефекта: выход за границы массива (i <= data.Length), потеря первого элемента (i = 1), целочисленное деление int / int с отбрасыванием дроби и аварийный сбой при пустом массиве.")

# 4. Сводная таблица ошибок
add_heading("4. Сводная таблица выявленных и исправленных ошибок")
add_p("Результаты пошаговой отладки с использованием отладчика сведены в таблицу:")

table_errors = doc.add_table(rows=1, cols=5)
table_errors.alignment = WD_TABLE_ALIGNMENT.CENTER
headers = ["№", "Симптом ошибки", "Причина дефекта", "Способ обнаружения", "Исправление (код)"]
hdr_cells = table_errors.rows[0].cells
for i, title in enumerate(headers):
    hdr_cells[i].text = title
    set_cell_background(hdr_cells[i], "D9E1F2")
    hdr_cells[i].paragraphs[0].runs[0].font.bold = True
    hdr_cells[i].paragraphs[0].runs[0].font.size = Pt(10)

errors_data = [
    ("1", "IndexOutOfRangeException при обработке массива", "Условие цикла i <= data.Length; на последней итерации происходит обращение к элементу data[Length], которого нет.", "Точка останова (F9) на строке sum += data[i]; просмотр Locals: i=3 при Length=3.", "for (int i = 0; i < data.Length; i++)"),
    ("2", "Искажение суммы: первый элемент массива игнорируется", "Инициализация счетчика с i = 1 вместо i = 0 (нумерация с нуля).", "Пошаговый проход (F10); в окне Watch значение data[0] не суммируется.", "Начало цикла с i = 0: for (int i = 0; ...)"),
    ("3", "Потеря дробной части: (1+2)/2 возвращает 1.0 вместо 1.5", "Целочисленное деление: sum и data.Length имеют тип int, деление отбрасывает остаток.", "Окно Watch: выражение sum / data.Length дает целое число 1.", "Приведение операнда к double: sum / (double)data.Length или double sum = 0;"),
    ("4", "DivideByZeroException при пустом массиве []", "Отсутствие защитной проверки на пустой массив (длина 0) и null.", "Анализ граничных значений; точка останова перед операцией деления.", "if (data == null || data.Length == 0) return 0.0;"),
    ("5", "Депозит на 12-м месяце меньше расчетного", "Логическая ошибка: на 6-м месяце вместо balance += ... стояло balance -= ...", "Условная точка останова (Conditional Breakpoint): условие month == 6.", "balance += balance * monthlyRate; на всех итерациях."),
    ("6", "NullReferenceException при формировании аудита счёта", "Обращение к свойству account.Status у неинициализированной ссылки (account == null).", "Окно Call Stack (3 фрейма вызовов) показало сбой в ExtractAccountMetadata.", "Проверка if (account == null) return \"[АУДИТ] Счет не найден...\";"),
]

for row in errors_data:
    row_cells = table_errors.add_row().cells
    for i, val in enumerate(row):
        row_cells[i].text = val
        p = row_cells[i].paragraphs[0]
        if len(p.runs) > 0:
            p.runs[0].font.size = Pt(9)
            if i == 0:
                p.runs[0].font.bold = True

doc.add_paragraph()

# 5. Модульные тесты
add_heading("5. Подтверждение исправления модульными тестами NUnit")
add_p("В тестовом классе FreedomBankDebuggingTests.cs реализован комплекс модульных тестов, подтверждающих устранение всех дефектов:\n"
      "• Debugging_Bug1_AverageBuggy_ThrowsIndexOutOfRangeException — фиксация исключения выхода за границы.\n"
      "• Debugging_Fix1to4_AverageFixed_AccuratelyCalculatesFloatingPointAverage — проверка работы со всеми граничными случаями (дробные числа, учет нулевого индекса, пустой массив, null-массив) — PASSED.\n"
      "• Debugging_Fix5_DepositGrowthFixed_AccuratelyCalculatesCompoundInterest — проверка начисления сложного процента Freedom Capital — PASSED.\n"
      "• Debugging_Fix6_GenerateAuditReportFixed_HandlesMissingAccountGracefully — проверка безопасной обработки отсутствующих записей счетов — PASSED.\n\n"
      "Всего в проекте выполнено 32 теста: 32 пройдено успешно (100%), 0 ошибок.")

# 6. Ответы на контрольные вопросы
add_heading("6. Ответы на контрольные вопросы")

add_p("Ответ: Тестирование — это процесс проверки соответствия программы требованиям и выявления факта наличия ошибки (отвечает на вопрос «Есть ли ошибка?»). Отладка — это процесс исследования внутреннего состояния программы, поиска причин и точного места дефекта в исходном коде и его устранение (отвечает на вопрос «Где именно ошибка и почему?»). Тестирование может быть полностью автоматизировано, а отладка чаще требует интерактивного вмешательства разработчика.",
      bold_prefix="1. Чем отладка отличается от тестирования?\n")

add_p("Ответ: Выделяют три основных вида ошибок:\n"
      "• Синтаксические ошибки — нарушение правил языка C#, обнаруживаются компилятором на этапе сборки.\n"
      "• Ошибки времени выполнения (Runtime) — исключения во время работы (деление на ноль, выход за границы массива, NullReferenceException).\n"
      "• Логические ошибки — программа успешно компилируется и работает без падений, но производит неверные вычисления или неверное поведение.\n"
      "Сложнее всего обнаружить логические ошибки, так как внешне система кажется исправной, и дефект проявляется только при сравнении ожидаемого результата с фактическим.",
      bold_prefix="2. Какие виды ошибок вы знаете? Какие из них сложнее всего обнаружить?\n")

add_p("Ответ:\n"
      "• Step Into (F11, шаг с заходом) — выполняет текущую строку кода. Если в строке содержится вызов метода, отладчик заходит внутрь тела этого метода на его первую инструкцию.\n"
      "• Step Over (F10, шаг с обходом) — выполняет текущую строку кода. Если в ней вызывается метод, он выполняется целиком без захода внутрь, и отладчик останавливается на следующей строке текущего метода.\n"
      "• Step Out (Shift+F11, шаг с выходом) — продолжает выполнение до тех пор, пока текущий метод не завершится, и останавливается на строке, следующей за вызовом этого метода в вызывающем коде.",
      bold_prefix="3. Чем отличаются команды Step Into, Step Over и Step Out?\n")

add_p("Ответ: Условные точки останова (Conditional Breakpoints) применяются для того, чтобы приостанавливать выполнение программы только тогда, когда выполняется определенное логическое условие (например, счетчик цикла i == 1000, баланс balance < 0 или month == 6), либо когда значение переменной изменилось. Это избавляет разработчика от необходимости вручную нажимать кнопку продолжения тысячи раз в длинных циклах или при обработке больших массивов данных.",
      bold_prefix="4. Для чего применяются условные точки останова?\n")

add_p("Ответ: Окно стека вызовов (Call Stack) отображает цепочку методов в порядке их вызова, которая привела к текущей точке останова или месту возникновения исключения. Для каждого метода (фрейма стека) отображается имя метода, имя класса, передаваемые аргументы, а при наличии отладочных символов (PDB) — имя исходного файла и точный номер строки. Это позволяет локализовать источник сбоя, даже если исключение возникло в глубоко вложенном внутреннем методе.",
      bold_prefix="5. Какую информацию дает окно стека вызовов?\n")

# 7. Выводы
add_heading("7. Выводы по работе")
add_p("В ходе выполнения лабораторной работы №7 были детально освоены инструменты и методики отладки приложений в среде Visual Studio / VS Code. На практике изучены механизмы установки обычных и условных точек останова, пошагового выполнения кода (F10, F11, Shift+F11), инспектирования переменных через окна Locals и Watch, а также анализа стека вызовов (Call Stack). Выявлены и устранены 6 дефектов в расчетных и сервисных модулях Freedom Bank, правильность исправлений всесторонне подтверждена модульными тестами NUnit.")

doc.save("Отчет_Лабораторная_7_Табидулла.docx")
print("Файл 'Отчет_Лабораторная_7_Табидулла.docx' успешно сгенерирован!")

