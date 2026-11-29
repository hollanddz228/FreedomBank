import os
import docx
from docx.shared import Pt, Inches, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml import parse_xml
from docx.oxml.ns import nsdecls

HERE = os.path.dirname(os.path.abspath(__file__))


def create_report(output_filename="Отчет_14_Абылайхан.docx", pipeline_png="pipeline.png"):
    doc = docx.Document()

    style = doc.styles['Normal']
    style.font.name = 'Times New Roman'
    style.font.size = Pt(12)

    # Поля по ГОСТу (левое 3 см, правое 1.5 см, верх/низ 2 см)
    for section in doc.sections:
        section.top_margin = Inches(0.79)
        section.bottom_margin = Inches(0.79)
        section.left_margin = Inches(1.18)
        section.right_margin = Inches(0.59)

    def set_cell_background(cell, fill_hex):
        tcPr = cell._tc.get_or_add_tcPr()
        tcPr.append(parse_xml(f'<w:shd {nsdecls("w")} w:val="clear" w:color="auto" w:fill="{fill_hex}"/>'))

    def add_heading(text, level=1):
        p = doc.add_paragraph()
        run = p.add_run(text)
        run.font.name = 'Times New Roman'
        run.font.bold = True
        run.font.size = Pt(14 if level == 1 else 12)
        p.paragraph_format.space_before = Pt(12)
        p.paragraph_format.space_after = Pt(4)
        p.paragraph_format.keep_with_next = True
        return p

    def add_p(text, bold_prefix=None, italic=False):
        p = doc.add_paragraph()
        p.paragraph_format.space_after = Pt(4)
        p.paragraph_format.line_spacing = 1.15
        p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        if bold_prefix:
            r_pre = p.add_run(bold_prefix)
            r_pre.font.name = 'Times New Roman'
            r_pre.font.bold = True
            r_pre.font.size = Pt(12)
        run = p.add_run(text)
        run.font.name = 'Times New Roman'
        run.font.size = Pt(12)
        run.font.italic = italic
        return p

    def add_bullets(items):
        for item in items:
            p = doc.add_paragraph(style='List Bullet')
            p.paragraph_format.space_after = Pt(2)
            p.paragraph_format.line_spacing = 1.15
            r = p.add_run(item)
            r.font.name = 'Times New Roman'
            r.font.size = Pt(12)

    def add_code(text):
        table = doc.add_table(rows=1, cols=1)
        table.alignment = WD_TABLE_ALIGNMENT.CENTER
        cell = table.rows[0].cells[0]
        set_cell_background(cell, "F3F4F6")
        p = cell.paragraphs[0]
        p.paragraph_format.line_spacing = 1.0
        for i, line in enumerate(text.split("\n")):
            run = p.add_run(line)
            run.font.name = 'Consolas'
            run.font.size = Pt(9)
            run.font.color.rgb = RGBColor(30, 30, 30)
            if i < len(text.split("\n")) - 1:
                run.add_break()
        doc.add_paragraph().paragraph_format.space_after = Pt(0)

    def add_table(headers, rows, widths=None, font_size=10):
        table = doc.add_table(rows=1, cols=len(headers))
        table.style = 'Table Grid'
        table.alignment = WD_TABLE_ALIGNMENT.CENTER
        for i, h in enumerate(headers):
            cell = table.rows[0].cells[i]
            cell.text = h
            set_cell_background(cell, "D9E1F2")
            p = cell.paragraphs[0]
            p.runs[0].font.bold = True
            p.runs[0].font.size = Pt(font_size)
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        for row in rows:
            cells = table.add_row().cells
            for i, val in enumerate(row):
                cells[i].text = str(val)
                for r in cells[i].paragraphs[0].runs:
                    r.font.size = Pt(font_size)
                if str(val) in ("PASSED", "FAILED", "SKIPPED") or str(val).startswith(("✔", "✘")):
                    cells[i].paragraphs[0].alignment = WD_ALIGN_PARAGRAPH.CENTER
                if str(val).startswith("FAILED") or str(val).startswith("✘"):
                    set_cell_background(cells[i], "FDE2E2")
                elif str(val).startswith("PASSED") or str(val).startswith("✔"):
                    set_cell_background(cells[i], "E2F5E8")
        if widths:
            table.autofit = False
            for i, w in enumerate(widths):
                table.columns[i].width = Inches(w)
            for row in table.rows:
                for i, w in enumerate(widths):
                    row.cells[i].width = Inches(w)
        doc.add_paragraph().paragraph_format.space_after = Pt(0)
        return table

    def add_screenshot_placeholder(caption, hint):
        table = doc.add_table(rows=1, cols=1)
        table.style = 'Table Grid'
        table.alignment = WD_TABLE_ALIGNMENT.CENTER
        cell = table.rows[0].cells[0]
        set_cell_background(cell, "FFF8E1")
        p = cell.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run("\n[ВСТАВИТЬ СКРИНШОТ]\n")
        r.font.bold = True
        r.font.size = Pt(11)
        r.font.color.rgb = RGBColor(180, 83, 9)
        r2 = p.add_run(hint + "\n")
        r2.font.size = Pt(10)
        r2.font.italic = True
        cap = doc.add_paragraph()
        cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
        rc = cap.add_run(caption)
        rc.font.size = Pt(11)
        rc.font.italic = True

    def add_figure(path, caption, width=6.3):
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.add_run().add_picture(path, width=Inches(width))
        cap = doc.add_paragraph()
        cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
        rc = cap.add_run(caption)
        rc.font.size = Pt(11)
        rc.font.italic = True

    # --- Титульная шапка ---
    p_top = doc.add_paragraph()
    p_top.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r1 = p_top.add_run("МИНИСТЕРСТВО НАУКИ И ВЫСШЕГО ОБРАЗОВАНИЯ РЕСПУБЛИКИ КАЗАХСТАН\n\n")
    r1.font.bold = True
    r1.font.size = Pt(12)

    p_title = doc.add_paragraph()
    p_title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r2 = p_title.add_run("ОТЧЁТ ПО ЛАБОРАТОРНОЙ РАБОТЕ №13 (№14)\n«Регрессионное тестирование и непрерывная интеграция»\n\n")
    r2.font.bold = True
    r2.font.size = Pt(15)

    p_info = doc.add_paragraph()
    p_info.paragraph_format.left_indent = Inches(3.2)
    r3 = p_info.add_run(
        "Выполнил: ст. гр. АЖ45\nТабидулла Абылайхан\n"
        "Дисциплина: Анализ, тестирование и отладка приложений\n"
        "Объект тестирования: FreedomBank (C#, .NET 9.0)\n"
        "Стек: NUnit 4.2.2, Moq, GitHub Actions, Coverlet, ReportGenerator\n"
        "2026 г.\n")
    r3.font.size = Pt(12)

    # 1. Цель
    add_heading("1. Цель работы")
    add_p("Овладение навыками организации регрессионного тестирования и автоматического запуска тестов "
          "в системе непрерывной интеграции (CI): выделение дымового (Smoke) и полного регрессионного (Regression) "
          "наборов, настройка конвейера GitHub Actions, обнаружение внесенной регрессии и сбор отчета о покрытии кода.")

    # 2. Окружение
    add_heading("2. Объект тестирования и программное окружение")
    add_p("Объектом работы является учебная банковская система FreedomBank, разработанная и покрытая тестами "
          "в предыдущих лабораторных работах (черный и белый ящик, системное тестирование, отладка, mock-объекты). "
          "Решение FreedomBank.sln состоит из библиотеки FreedomBank (счета, переводы, оплата с кешбэком, промокоды, "
          "суточные лимиты, кредитный скоринг, обработка заказов) и тестового проекта FreedomBank.Tests (NUnit).")
    add_p("Используемые инструменты:")
    add_bullets([
        "C# / .NET 9.0 SDK, редактор Visual Studio Code;",
        "NUnit 4.2.2 + NUnit3TestAdapter 4.6.0, Moq 4.21.0;",
        "Git и GitHub (репозиторий проекта), GitHub Actions (CI, раннер ubuntu-latest);",
        "coverlet.collector 6.0.2 (сбор покрытия в формате Cobertura) и ReportGenerator (HTML-отчет).",
    ])
    add_p("Адрес репозитория: https://github.com/______________/FreedomBank", bold_prefix="")

    # 3. Регрессионный набор
    add_heading("3. Формирование регрессионного набора тестов")
    add_p("Все ранее разработанные тесты объединены в регрессионный набор: каждому тестовому классу добавлен "
          "атрибут [Category(\"Regression\")]. Из него выделено подмножество дымовых тестов — атрибут "
          "[Category(\"Smoke\")] поставлен на тесты критичной функциональности (аутентификация, перевод, суточный лимит, "
          "статусы карты, оплата заказа). Категории в NUnit наследуются от класса, поэтому smoke-тест одновременно "
          "входит и в полный набор.")
    add_code('[TestFixture]\n[Category("Regression")] // ЛР13: весь набор — полный регрессионный прогон\n'
             'public class FreedomBankDynamicSystemTests\n{\n    [Test]\n    [Category("Smoke")]\n'
             '    public void System_01_Functional_CompleteUserBankingWorkflow() { ... }')
    add_p("Состав регрессионного набора после выполнения работы:")
    add_table(
        ["Тестовый класс", "Что проверяет", "Regression", "Smoke"],
        [
            ("FreedomBankBlackBoxTests", "Эквивалентные классы, граничные значения, таблицы решений", "51", "—"),
            ("FreedomBankWhiteBoxTests", "Покрытие операторов, ветвей, условий, путей", "14", "—"),
            ("FreedomBankGeneratedTests", "Кешбэк, суточный лимит, статусы карты, промокоды", "18", "6"),
            ("FreedomBankDynamicSystemTests", "Системные тесты: функциональный сценарий, нагрузка, безопасность", "7", "2"),
            ("FreedomBankDebuggingTests", "Ошибки, найденные при отладке (ЛР7)", "7", "—"),
            ("FreedomBankMockingTests", "Оплата заказа с mock/stub/fake-объектами (Moq)", "9", "2"),
            ("FreedomBankSmokeTests (новый)", "Вход, перевод, оплата, замороженный счет", "4", "4"),
            ("FreedomBankRegressionBugTests (новый)", "Тесты регрессии REG-001", "4", "1"),
            ("ИТОГО", "", "114", "15"),
        ],
        widths=[2.0, 2.9, 0.8, 0.7], font_size=9.5)
    add_p("Запуск отдельных наборов выполняется фильтром по категории:")
    add_code('dotnet test FreedomBank.Tests --filter "Category=Smoke"       # 15 тестов, ≈0.6 с\n'
             'dotnet test FreedomBank.Tests --filter "Category=Regression"  # 114 тестов, ≈1.3 с')
    add_p("При формировании набора обнаружен и исправлен дефект тестовых данных: случай «9. Лимит: Перевод 500 001 KZT» "
          "на самом деле передавал сумму 40 001 KZT и потому не проверял блокировку при превышении лимита. "
          "Значение исправлено на 500 001 — теперь граница суточного лимита проверяется с обеих сторон (499 999 / 500 000 / 500 001).")

    # 4. Конвейер
    add_heading("4. Настройка конвейера непрерывной интеграции")
    add_p("Конвейер описан в файле .github/workflows/tests.yml и запускается при каждом push, при каждом pull request, "
          "а также вручную (workflow_dispatch). Он состоит из двух последовательных заданий (jobs):")
    add_bullets([
        "smoke — восстановление пакетов, сборка в конфигурации Release и быстрый прогон дымовых тестов. "
        "Если хотя бы один smoke-тест падает, конвейер сразу получает статус failure, а полный прогон не тратит время (skipped);",
        "regression (needs: smoke) — полный регрессионный набор со сбором покрытия Coverlet, построение HTML-отчета "
        "ReportGenerator, вывод сводки покрытия в Job Summary и публикация артефактов сборки.",
    ])
    if os.path.exists(pipeline_png):
        add_figure(pipeline_png, "Рисунок 1 — Схема конвейера CI проекта FreedomBank")
    add_p("Основная часть конфигурации:")
    add_code(
        "name: tests\n"
        "on:\n  push:\n  pull_request:\n  workflow_dispatch:\n"
        "jobs:\n"
        "  smoke:\n"
        "    runs-on: ubuntu-latest\n"
        "    steps:\n"
        "      - uses: actions/checkout@v4\n"
        "      - uses: actions/setup-dotnet@v4\n"
        "        with: { dotnet-version: '9.0.x' }\n"
        "      - run: dotnet restore $TEST_PROJECT\n"
        "      - run: dotnet build $TEST_PROJECT --no-restore -c Release\n"
        "      - run: dotnet test $TEST_PROJECT --no-build -c Release --filter \"Category=Smoke\"\n"
        "  regression:\n"
        "    needs: smoke\n"
        "    runs-on: ubuntu-latest\n"
        "    steps:\n"
        "      ...  # checkout, setup-dotnet, restore, build\n"
        "      - run: >\n"
        "          dotnet test $TEST_PROJECT --no-build -c Release --filter \"Category=Regression\"\n"
        "          --collect \"XPlat Code Coverage\" --settings coverlet.runsettings\n"
        "      - run: reportgenerator -reports:\"**/coverage.cobertura.xml\" -targetdir:CoverageReport\n"
        "      - uses: actions/upload-artifact@v4\n"
        "        with: { name: coverage-report, path: CoverageReport }")
    add_p("В конвейер включен только проект FreedomBank.Tests: UI-тесты SauceDemo.UiTests (ЛР12) обращаются к внешнему сайту "
          "и браузеру, поэтому их нестабильность не должна блокировать интеграцию изменений банковской логики.")

    # 5. Регрессия
    add_heading("5. Внесение регрессии и анализ журнала конвейера")
    add_p("Для проверки конвейера в код внесено изменение, имитирующее неудачный рефакторинг. В методе "
          "FreedomBankService.ExecuteTransfer строгое сравнение при проверке суточного лимита заменено на нестрогое:")
    add_code("// было (корректно): лимит включительно, перевод РОВНО на остаток разрешен\n"
             "if (sender.SpentToday + totalDeduction > sender.DailyLimit)\n\n"
             "// стало (регрессия): перевод ровно на остаток лимита отклоняется\n"
             "if (sender.SpentToday + totalDeduction >= sender.DailyLimit)")
    add_p("Изменение компилируется без предупреждений и внешне выглядит безобидно, однако нарушает бизнес-правило: "
          "клиент с лимитом 500 000 KZT больше не может перевести ровно 500 000 KZT. Последовательность коммитов и результаты конвейера:")
    add_table(
        ["№", "Коммит", "Smoke", "Regression", "Статус"],
        [
            ("1", "ЛР13: проект, категории Smoke/Regression, конвейер CI", "14 / 14", "110 / 110", "✔ success"),
            ("2", "refactor: упрощена проверка суточного лимита (регрессия)", "13 / 14", "не запускался", "✘ failure"),
            ("3", "fix(REG-001): граница лимита включительно + новые тесты", "15 / 15", "114 / 114", "✔ success"),
        ],
        widths=[0.3, 3.1, 0.8, 1.1, 1.0], font_size=9.5)
    add_p("Фрагмент журнала задания smoke для коммита №2 (шаг «Smoke tests»):")
    add_code(
        "  Failed 8. Лимит: Перевод ровно 500 000 KZT (точно на границе лимита) [15 ms]\n"
        "  Error Message:\n"
        "[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n"
        "Сумма перевода 500,000.00 KZT укладывается в суточный лимит 500,000 KZT,\n"
        "но система банка ошибочно отклонила перевод с ошибкой: 'Превышен суточный лимит\n"
        "операций (500000 KZT). Доступный остаток: 500000 KZT.'.\n"
        "  Stack Trace:\n"
        "     at FreedomBank.Tests.FreedomBankGeneratedTests.Generated_DailyLimit_BoundaryAnalysis(...)\n\n"
        "Test Run Failed.\n"
        "Total tests: 14\n     Passed: 13\n     Failed: 1\n"
        "Error: Process completed with exit code 1.")
    add_p("", bold_prefix="Анализ журнала:")
    add_bullets([
        "упал граничный тест «ровно 500 000 KZT», при этом соседние случаи 499 999 и 500 001 прошли — значит, ошибка именно в обработке границы (оператор сравнения);",
        "текст исключения «Доступный остаток: 500000 KZT» противоречит самому отказу: остаток равен сумме перевода, а операция отклонена;",
        "стек вызовов указывает на ExecuteTransfer → проверка суточного лимита; последний коммит менял именно эту строку, поэтому причина регрессии установлена сразу;",
        "задание regression получило статус skipped: дымовой набор остановил конвейер за ≈0.6 с выполнения тестов, не дожидаясь полного прогона.",
    ])

    # 6. Исправление
    add_heading("6. Исправление ошибки и тест, воспроизводящий регрессию")
    add_p("Оператор сравнения возвращен к строгому «>», а в набор добавлен класс FreedomBankRegressionBugTests с тестами REG-001. "
          "Существующий тест проверял только один перевод на всю сумму лимита; новые тесты закрепляют исправление и покрывают "
          "сценарии, которых в наборе раньше не было:")
    add_table(
        ["Тест", "Сценарий", "На коде с регрессией"],
        [
            ("REG001_Transfer_ExactlyRemainingDailyLimit_AfterPreviousTransfers_IsAllowed [Smoke]",
             "300 000 + 200 000 = ровно лимит несколькими переводами", "FAILED"),
            ("REG001_Transfer_UkRegion_AmountPlusFeeExactlyAtLimit_IsAllowed",
             "Регион UK: сумма + комиссия 2% ровно на границе", "FAILED"),
            ("REG001_Transfer_OneTengeOverRemainingDailyLimit_IsRejectedWithoutSideEffects",
             "Превышение на 1 тенге отклоняется, баланс и лимит не меняются (защита от «перекоррекции»)", "PASSED"),
            ("REG001_PayBill_ExactlyRemainingDailyLimit_IsAllowed",
             "Та же граница во втором месте кода — оплате счетов", "PASSED"),
        ],
        widths=[2.9, 2.6, 0.9], font_size=9)
    add_p("Два теста воспроизводят найденную регрессию (падают на ошибочной версии и проходят после исправления), "
          "два — страхуют от смежных ошибок: от исправления «в другую сторону» и от такой же ошибки в методе PayBillWithCashback. "
          "Один из тестов REG-001 включен в дымовой набор, так как суточный лимит относится к критичной функциональности. "
          "После коммита №3 конвейер завершился успешно: smoke 15/15, regression 114/114.")

    # 7. Покрытие
    add_heading("7. Отчет о покрытии кода (Coverlet)")
    add_p("Покрытие собирается коллектором coverlet.collector («XPlat Code Coverage») с настройками из файла coverlet.runsettings "
          "(формат Cobertura, учитывается только сборка FreedomBank). ReportGenerator строит HTML-отчет; он сохраняется как "
          "артефакт coverage-report, а краткая сводка выводится на странице запуска (Job Summary). Итоги для финальной версии:")
    add_table(
        ["Метрика", "Значение"],
        [
            ("Покрытие строк (Line coverage)", "80,0 % (332 из 415)"),
            ("Покрытие ветвей (Branch coverage)", "76,3 % (203 из 266)"),
            ("Покрытие методов (Method coverage)", "74,5 % (41 из 55)"),
            ("FreedomBankService", "76,6 %"),
            ("WhiteBoxModule / BlackBoxModule", "100 % / 98,2 %"),
            ("AccountRepository", "55,5 % (наименьшее — кандидат на новые тесты)"),
        ],
        widths=[3.0, 3.0], font_size=10)

    # 8. Скриншоты
    add_heading("8. Снимки экрана запусков конвейера")
    add_screenshot_placeholder("Рисунок 2 — Успешный запуск конвейера (коммит №1)",
                               "GitHub → Actions → запуск «ЛР13: проект FreedomBank…»: оба задания зеленые")
    add_screenshot_placeholder("Рисунок 3 — Неуспешный запуск конвейера после внесения регрессии (коммит №2)",
                               "Actions → запуск «refactor: …»: smoke — failure, regression — skipped")
    add_screenshot_placeholder("Рисунок 4 — Журнал шага Smoke tests с упавшим тестом",
                               "Раскрыть шаг «Smoke tests»: Failed 8. Лимит: Перевод ровно 500 000 KZT")
    add_screenshot_placeholder("Рисунок 5 — Успешный запуск после исправления (коммит №3)",
                               "Actions → запуск «fix(REG-001): …»: оба задания зеленые, 114 тестов")
    add_screenshot_placeholder("Рисунок 6 — Сводка покрытия и артефакты сборки",
                               "Внизу страницы запуска: Summary с покрытием и раздел Artifacts (coverage-report)")

    # 9. Вопросы
    add_heading("9. Ответы на контрольные вопросы")
    add_p("Регрессия — дефект, при котором ранее корректно работавшая функциональность перестает работать после изменения "
          "программы (исправления ошибки, доработки, рефакторинга, обновления библиотек). Регрессионное тестирование — повторный "
          "запуск ранее пройденных тестов после каждого изменения. Оно нужно потому, что изменения в одном месте часто ломают "
          "связанный код в другом, а разработчик проверяет обычно только то, что менял. В работе это наглядно показано: "
          "«упрощение» одной строки нарушило правило суточного лимита, и сбой поймал тест, написанный несколько лабораторных работ назад.",
          bold_prefix="1. Что такое регрессия и зачем нужно регрессионное тестирование? ")
    add_p("Дымовое тестирование — небольшой быстрый набор проверок самой важной функциональности: «система в принципе работает, "
          "ее можно тестировать дальше». Полное регрессионное тестирование проверяет всю ранее протестированную функциональность, "
          "включая граничные и редкие случаи. Smoke выполняется первым и при каждом изменении, дает ответ за секунды и отсекает "
          "заведомо сломанные сборки; полный набор дольше и дает уверенность в отсутствии регрессий. В проекте: 15 smoke-тестов "
          "против 114 в полном наборе.",
          bold_prefix="2. Чем дымовое тестирование отличается от полного регрессионного? ")
    add_p("Ошибки обнаруживаются сразу после коммита, когда изменение небольшое и автор помнит контекст, — исправлять их дешево; "
          "сборка и тесты всегда выполняются в одинаковом чистом окружении («у меня работает» перестает быть аргументом); "
          "основная ветка постоянно остается в рабочем состоянии; pull request можно проверить до слияния; накапливается история "
          "запусков и артефакты (журналы, отчеты покрытия); снижаются риски и трудозатраты на интеграцию изменений нескольких разработчиков.",
          bold_prefix="3. Какие преимущества дает непрерывная интеграция? ")
    add_p("При каждом push или pull request конвейер: 1) выделяет чистую виртуальную машину (раннер); 2) получает код из репозитория "
          "(checkout); 3) устанавливает окружение — .NET SDK нужной версии; 4) восстанавливает зависимости (dotnet restore); "
          "5) собирает решение (dotnet build); 6) запускает тесты — сначала smoke, затем полный регрессионный набор; 7) собирает "
          "покрытие кода и формирует отчеты; 8) сохраняет артефакты; 9) выставляет статус коммиту/PR (success или failure) и "
          "уведомляет автора о сбое.",
          bold_prefix="4. Какие действия выполняет конвейер CI при каждом изменении кода? ")

    # 10. Выводы
    add_heading("10. Выводы")
    add_p("В ходе работы проект FreedomBank с тестами предыдущих лабораторных размещен в репозитории GitHub, из 114 тестов сформирован "
          "регрессионный набор с выделенным дымовым подмножеством (15 тестов) с помощью атрибута [Category]. Настроен двухэтапный "
          "конвейер GitHub Actions: быстрый smoke-прогон и полный регрессионный прогон со сбором покрытия Coverlet и публикацией "
          "отчета как артефакта сборки.")
    add_p("Эксперимент с внесенной регрессией подтвердил эффективность подхода: замена одного оператора сравнения была обнаружена "
          "автоматически, журнал конвейера сразу указал на метод и граничное значение, а дымовой набор остановил сборку до полного "
          "прогона. После исправления добавлены тесты REG-001, закрепляющие правильное поведение и расширяющие покрытие граничных "
          "сценариев. Покрытие строк составило 80 %, ветвей — 76,3 %; наименее покрытый класс AccountRepository — направление для "
          "дальнейшего развития набора.")

    out = os.path.join(HERE, output_filename)
    doc.save(out)
    print(f"Отчет сохранен: {out}")


if __name__ == "__main__":
    create_report(pipeline_png=os.path.join(HERE, "pipeline.png"))
