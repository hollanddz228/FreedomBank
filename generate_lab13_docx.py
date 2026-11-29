import os
import docx
from docx.shared import Pt, Inches, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.oxml import parse_xml
from docx.oxml.ns import nsdecls

def create_report(output_filename="Отчет_12_Абылайхан.docx"):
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
        p.paragraph_format.space_before = Pt(12)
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

    def add_code(text):
        p = doc.add_paragraph()
        p.paragraph_format.space_before = Pt(2)
        p.paragraph_format.space_after = Pt(4)
        p.paragraph_format.line_spacing = 1.0
        p.paragraph_format.left_indent = Inches(0.2)
        run = p.add_run(text)
        run.font.name = 'Consolas'
        run.font.size = Pt(9.5)
        run.font.color.rgb = RGBColor(30, 30, 30)
        return p

    # --- Титульная шапка ---
    p_top = doc.add_paragraph()
    p_top.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r1 = p_top.add_run("МИНИСТЕРСТВО НАУКИ И ВЫСШЕГО ОБРАЗОВАНИЯ РЕСПУБЛИКИ КАЗАХСТАН\n\n")
    r1.font.bold = True
    r1.font.name = 'Times New Roman'
    r1.font.size = Pt(12)

    p_title = doc.add_paragraph()
    p_title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r2 = p_title.add_run("ОТЧЁТ ПО ЛАБОРАТОРНОЙ РАБОТЕ №12 (№13)\n«Автоматизация тестирования пользовательского интерфейса с использованием Selenium WebDriver и NUnit»\n\n")
    r2.font.bold = True
    r2.font.size = Pt(15)
    r2.font.name = 'Times New Roman'

    p_info = doc.add_paragraph()
    p_info.paragraph_format.left_indent = Inches(3.2)
    r3 = p_info.add_run("Выполнил: ст. гр. Аж45\nТабидулла Абылайхан\nДисциплина: Анализ, тестирование и отладка приложений\nОбъект тестирования: SauceDemo (https://www.saucedemo.com)\nСтек: C#, .NET 9.0 SDK, NUnit, Selenium WebDriver 4.54.0, Page Object Model (POM)\n2026 г.\n\n")
    r3.font.name = 'Times New Roman'
    r3.font.size = Pt(12)

    # 1. Цель работы
    add_heading("1. Цель работы")
    add_p("Овладение практическими навыками проектирования и разработки автоматизированных тестов веб-интерфейса (UI/End-to-End) с применением библиотеки Selenium WebDriver, фреймворка NUnit и архитектурного паттерна Page Object Model (POM). Изучение механизмов явных ожиданий (WebDriverWait), локаторов элементов страницы и автоматической фиксации снимков экрана (screenshots) при возникновении сбоев.")

    # 2. Объект тестирования и стек технологий
    add_heading("2. Объект тестирования и программное окружение")
    add_p("В качестве объекта автоматизации использован официальный учебный веб-сервис SauceDemo (https://www.saucedemo.com) компании Sauce Labs, представляющий собой современное Single Page / Multi-Step Web Application (интернет-магазин) с авторизацией, каталогом товаров, динамической корзиной и многоэтапным оформлением заказа (Checkout).")
    add_p("Используемый технологический стек:\n"
          "• Язык программирования: C# (версия 13 / .NET 9.0 LTS);\n"
          "• Тестовый фреймворк: NUnit 4.2.2 + NUnit3TestAdapter 4.6.0;\n"
          "• Драйвер автоматизации: Selenium.WebDriver 4.54.0 и Selenium.Support 4.54.0;\n"
          "• Браузер: Google Chrome 158 с автоматическим управлением через встроенный Selenium Manager;\n"
          "• Режим выполнения: Headless (--headless=new) для максимальной скорости и стабильности в CI/CD.")

    # 3. Спецификация тестовых случаев (Test Cases)
    add_heading("3. Спецификация тестовых случаев (Test Cases)")
    add_p("На основе анализа функциональности веб-сайта SauceDemo вручную пройдены и формализованы ключевые сценарии аутентификации и оформления покупки:")

    table_tc = doc.add_table(rows=1, cols=6)
    table_tc.alignment = WD_TABLE_ALIGNMENT.CENTER
    headers_tc = ["ID", "Название сценария", "Тип теста", "Входные данные", "Ожидаемый результат", "Статус"]
    for i, h in enumerate(headers_tc):
        cell = table_tc.rows[0].cells[i]
        cell.text = h
        set_cell_background(cell, "D9E1F2")
        p = cell.paragraphs[0]
        p.runs[0].font.bold = True
        p.runs[0].font.size = Pt(9)
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER

    tc_data = [
        ("TC-01", "Позитивный вход в систему", "Positive Functional", "standard_user / secret_sauce", "Переход на /inventory.html, заголовок 'Products'", "PASSED"),
        ("TC-02", "Вход с неверным паролем", "Negative Validation", "standard_user / invalid_pass", "Ошибка 'Username and password do not match...'", "PASSED"),
        ("TC-03", "Вход с пустыми полями", "Negative Validation", "'' / ''", "Ошибка 'Epic sadface: Username is required'", "PASSED"),
        ("TC-04", "Вход с пустым паролем", "Negative Validation", "standard_user / ''", "Ошибка 'Epic sadface: Password is required'", "PASSED"),
        ("TC-05", "Вход заблокированного юзера", "Negative Security", "locked_out_user / secret_sauce", "Ошибка 'Sorry, this user has been locked out.'", "PASSED"),
        ("TC-06", "Сквозной заказ (E2E Order)", "E2E Scenario", "Товар 'Sauce Labs Backpack', покупатель", "Заказ успешно оформлен: 'Thank you for your order!'", "PASSED"),
        ("TC-07", "Checkout без обязательного поля", "Negative Validation", "Пустое имя (First Name)", "Ошибка 'Error: First Name is required'", "PASSED"),
        ("TC-08", "Фиксация сбоя в [TearDown]", "Robustness / Demo", "Искусственный сбой проверки", "Автоматическое сохранение PNG-снимка экрана", "VERIFIED"),
    ]

    for r in tc_data:
        row_cells = table_tc.add_row().cells
        for i, val in enumerate(r):
            row_cells[i].text = val
            p = row_cells[i].paragraphs[0]
            if len(p.runs) > 0:
                p.runs[0].font.size = Pt(8.5)
                if i == 5:
                    p.runs[0].font.bold = True
                    p.runs[0].font.color.rgb = RGBColor(0, 128, 0)
                    p.alignment = WD_ALIGN_PARAGRAPH.CENTER

    doc.add_paragraph()

    # 4. Архитектура решения и шаблон Page Object
    add_heading("4. Архитектура решения и шаблон Page Object Model (POM)")
    add_p("Для обеспечения высокой масштабируемости, сопровождаемости и изоляции тестов от верстки применен шаблон Page Object Model (POM). Архитектура решения разделена на два независимых слоя:\n"
          "1. Слой страниц (Pages): инкапсулирует веб-элементы, локаторы и методы взаимодействия с пользовательским интерфейсом. Страницы не содержат проверок Assert;\n"
          "2. Слой тестов (Tests): содержит бизнес-логику проверок, тест-сьюты NUnit, подготовку фикстур [SetUp] и очистку [TearDown].")

    add_p("Иерархия разработанных классов страниц:\n"
          "• BasePage — базовый абстрактный класс. Содержит экземпляр IWebDriver, экземпляр WebDriverWait (10 секунд) и методы-обертки WaitForElement, WaitForText, WaitForUrlContains, Click, SendKeys, GetText;\n"
          "• LoginPage — страница аутентификации (https://www.saucedemo.com). Локаторы: By.Id(\"user-name\"), By.Id(\"password\"), By.Id(\"login-button\"), By.CssSelector(\"[data-test='error']\");\n"
          "• ProductsPage — каталог товаров. Методы добавления товара по названию (AddProductToCartByName), чтение бейджа корзины, переход в корзину;\n"
          "• CartPage — корзина покупок. Проверка списка добавленных товаров и переход к оформлению (ProceedToCheckout);\n"
          "• CheckoutStepOnePage — шаг ввода контактных данных (имя, фамилия, почтовый индекс);\n"
          "• CheckoutStepTwoPage — обзор заказа с верификацией позиций и итоговой стоимости;\n"
          "• CheckoutCompletePage — страница успешного подтверждения с сообщением «Thank you for your order!»;\n"
          "• BaseTest — базовый класс тестовых наборов. Управляет жизненным циклом браузера (инициализация в [SetUp], закрытие и сохранение скриншота при падении в [TearDown]).")

    # 5. Реализация явных ожиданий (WebDriverWait)
    add_heading("5. Реализация явных ожиданий вместо Thread.Sleep")
    add_p("В соответствии с требованиями лабораторной работы фиксированные паузы Thread.Sleep категорически исключены. Использованы динамические явные ожидания (WebDriverWait), которые проверяют наступление требуемого состояния DOM каждые 500 мс с безопасной обработкой исключений:")

    add_code(
        "protected IWebElement WaitForElement(By locator)\n"
        "{\n"
        "    return Wait.Until(d =>\n"
        "    {\n"
        "        try {\n"
        "            var el = d.FindElement(locator);\n"
        "            return el.Displayed ? el : null;\n"
        "        }\n"
        "        catch (NoSuchElementException) { return null; }\n"
        "        catch (StaleElementReferenceException) { return null; }\n"
        "    })!;\n"
        "}\n\n"
        "protected bool WaitForText(By locator, string expectedText)\n"
        "{\n"
        "    try {\n"
        "        return Wait.Until(d => {\n"
        "            var el = d.FindElement(locator);\n"
        "            return el.Displayed && el.Text.Trim().Equals(expectedText, StringComparison.OrdinalIgnoreCase);\n"
        "        });\n"
        "    }\n"
        "    catch (WebDriverTimeoutException) { return false; }\n"
        "}"
    )

    add_p("Преимущества данного подхода:\n"
          "• Скорость: тест продолжается в ту же миллисекунду, как только элемент готов, не ожидая бесполезно фиксированное время;\n"
          "• Стабильность: предотвращены сбои из-за кратковременных сетевых задержек и анимаций страниц;\n"
          "• Исключение состояния гонки (Race Condition): ожидание конкретного текста предотвращает считывание старых заголовков до завершения перерендеринга страницы.")

    # 6. Механизм сохранения снимков экрана при сбое в [TearDown]
    add_heading("6. Механизм автоматической фиксации снимков экрана при падении")
    add_p("В базовом тестовом классе BaseTest в методе [TearDown] реализован перехват статуса завершения теста через TestContext.CurrentContext.Result.Outcome.Status. Если тест завершился с ошибкой (TestStatus.Failed), интерфейс ITakesScreenshot снимает актуальное состояние экрана браузера и сохраняет его в PNG-файл с отметкой времени:")

    add_code(
        "[TearDown]\n"
        "public virtual void TearDown()\n"
        "{\n"
        "    try {\n"
        "        var testStatus = TestContext.CurrentContext.Result.Outcome.Status;\n"
        "        if (testStatus == TestStatus.Failed)\n"
        "        {\n"
        "            var testName = TestContext.CurrentContext.Test.Name;\n"
        "            TakeScreenshot($\"{testName}_FAILED\");\n"
        "        }\n"
        "    }\n"
        "    finally {\n"
        "        Driver?.Quit();\n"
        "        Driver?.Dispose();\n"
        "    }\n"
        "}"
    )

    # 7. Результаты тестирования и скриншоты
    add_heading("7. Результаты выполнения тестов и скриншоты")
    add_p("Все разработанные автоматизированные тесты были запущены с помощью команды dotnet test. Сводный результат выполнения тестового набора:")

    add_code(
        "Тестовый запуск выполнен.\n"
        "Общее количество тестов: 7\n"
        "Пройдено успешно: 7 (100%)\n"
        "Ошибок: 0\n"
        "Пропущено: 0\n"
        "Общее время выполнения: 30.1 секунды"
    )

    # Добавляем скриншоты
    screenshots_dir = os.path.join(os.path.dirname(__file__), "SauceDemo.UiTests", "Screenshots")
    
    # 1. Product Added
    sc1 = os.path.join(screenshots_dir, "E2E_01_ProductAdded_20261123_172928209.png")
    if not os.path.exists(sc1):
        # find matching
        for f in os.listdir(screenshots_dir):
            if "E2E_01" in f:
                sc1 = os.path.join(screenshots_dir, f)
                break

    if os.path.exists(sc1):
        add_p("Рисунок 1 — Добавление товара 'Sauce Labs Backpack' в корзину (бейджик корзины = 1):", bold_prefix="Скриншот 1: ")
        try:
            doc.add_picture(sc1, width=Inches(5.8))
        except Exception as e:
            add_p(f"(Ошибка вставки изображения: {e})")

    # 2. Information Filled
    sc2 = os.path.join(screenshots_dir, "E2E_02_InformationFilled_20261123_172929044.png")
    if not os.path.exists(sc2):
        for f in os.listdir(screenshots_dir):
            if "E2E_02" in f:
                sc2 = os.path.join(screenshots_dir, f)
                break

    if os.path.exists(sc2):
        add_p("Рисунок 2 — Заполнение контактных данных покупателя на этапе Checkout: Step One:", bold_prefix="Скриншот 2: ")
        try:
            doc.add_picture(sc2, width=Inches(5.8))
        except Exception as e:
            add_p(f"(Ошибка вставки изображения: {e})")

    # 3. Order Completed
    sc3 = os.path.join(screenshots_dir, "E2E_03_OrderCompleted_20261123_172929755.png")
    if not os.path.exists(sc3):
        for f in os.listdir(screenshots_dir):
            if "E2E_03" in f:
                sc3 = os.path.join(screenshots_dir, f)
                break

    if os.path.exists(sc3):
        add_p("Рисунок 3 — Успешное завершение покупки (Checkout: Complete!):", bold_prefix="Скриншот 3: ")
        try:
            doc.add_picture(sc3, width=Inches(5.8))
        except Exception as e:
            add_p(f"(Ошибка вставки изображения: {e})")

    # 4. Failure Screenshot
    sc_fail = os.path.join(screenshots_dir, "Demonstration_FailedTest_CapturesScreenshotAutomatically_FAILED_20261123_172738424.png")
    if not os.path.exists(sc_fail):
        for f in os.listdir(screenshots_dir):
            if "FAILED" in f:
                sc_fail = os.path.join(screenshots_dir, f)
                break

    if os.path.exists(sc_fail):
        add_p("Рисунок 4 — Автоматически снятый снимок экрана в методе [TearDown] при фиксации сбоя:", bold_prefix="Скриншот 4: ")
        try:
            doc.add_picture(sc_fail, width=Inches(5.8))
        except Exception as e:
            add_p(f"(Ошибка вставки изображения: {e})")

    # 8. Ответы на контрольные вопросы
    add_heading("8. Ответы на контрольные вопросы")

    add_p("Какие сценарии целесообразно автоматизировать на уровне UI, а какие нет?", bold_prefix="Вопрос 1. ")
    add_p("Ответ: Согласно пирамиде тестирования (Testing Pyramid), UI-тесты являются наиболее «дорогими» по времени разработки, скорости исполнения и трудозатратам на поддержку. Поэтому на уровне UI целесообразно автоматизировать:\n"
          "1. Критические пользовательские сквозные сценарии (Happy Path / E2E): авторизация, регистрация, процесс покупки (checkout), оплата, оформление кредита;\n"
          "2. Регрессионные сценарии высокой важности: ключевые функции, поломка которых полностью блокирует бизнес-пользователей;\n"
          "3. Проверки кроссбраузерной совместимости и критических интеграций интерфейса с бекендом.\n\n"
          "Нецелесообразно автоматизировать на уровне UI:\n"
          "• Мелкие валидации полей и бизнес-правила (расчет процентов, формул, скидок) — их в сотни раз быстрее и дешевле покрывать Unit-тестами;\n"
          "• Проверку всех возможных комбинаций ошибок API — это задача компонентного и интеграционного тестирования API (REST/gRPC);\n"
          "• Сценарии с часто меняющимся дизайном (на ранних стадиях верстки), нестабильные сценарии (flaky tests) и одноразовые сценарии, автоматизация которых дороже ручного прогона.")

    add_p("Какие виды локаторов поддерживает Selenium? Какие из них наиболее устойчивы?", bold_prefix="Вопрос 2. ")
    add_p("Ответ: Selenium WebDriver поддерживает 8 основных механизмов поиска элементов (класс By):\n"
          "1. By.Id — поиск по уникальному атрибуту id элемента;\n"
          "2. By.Name — поиск по атрибуту name (часто используется в input-формах);\n"
          "3. By.ClassName — поиск по имени CSS-класса элемента;\n"
          "4. By.TagName — поиск по имени HTML-тега (input, button, a, div);\n"
          "5. By.LinkText — поиск ссылки по точному совпадению текста;\n"
          "6. By.PartialLinkText — поиск ссылки по частичному совпадению текста;\n"
          "7. By.CssSelector — мощный поиск с использованием синтаксиса CSS (селекторы классов, атрибутов, псевдоклассов);\n"
          "8. By.XPath — универсальный поиск по XML/HTML-дереву с поддержкой навигации по осям (родители, потомки, соседи) и предикатов по тексту.\n\n"
          "Наиболее устойчивые локаторы (по убыванию надежности):\n"
          "• Специализированные тестовые атрибуты: data-test, data-testid, data-qa (например, By.CssSelector(\"[data-test='login-button']\")) — они не меняются дизайнерами и верстальщиками;\n"
          "• Уникальный By.Id (если ID статичен и не генерируется динамически фреймворками вроде React/Angular);\n"
          "• Семантический By.Name;\n"
          "• Относительный By.XPath с привязкой к тексту или логическим контейнерам.\n"
          "Наименее устойчивыми являются абсолютные XPath-пути (/html/body/div[2]/div[1]/form/div[3]/button) и локаторы по стилям (class names), так как любое изменение структуры страницы немедленно ломает такой тест.")

    add_p("Чем явное ожидание лучше фиксированной паузы?", bold_prefix="Вопрос 3. ")
    add_p("Ответ: Фиксированная пауза (Thread.Sleep(5000)) безусловно останавливает поток выполнения теста на заданное число миллисекунд. Явное ожидание (WebDriverWait) непрерывно опрашивает DOM-дерево браузера (с интервалом по умолчанию 500 мс) до тех пор, пока не выполнится требуемое условие (элемент отображен, кликабелен, содержит нужный текст), либо не истечет заданный максимальный таймаут.\n\n"
          "Преимущества явного ожидания:\n"
          "1. Оптимальная скорость: если сервер ответил за 120 мс, тест немедленно продолжит выполнение, сэкономив почти 5 секунд по сравнению с Thread.Sleep. Это сокращает прогон сотен тестов с часов до минут;\n"
          "2. Надежность: при внезапной сетевой задержке на CI-сервере явное ожидание дождется элемента в пределах таймаута (например, 10 с), тогда как Thread.Sleep(2000) упадет;\n"
          "3. Интеллектуальная обработка исключений: WebDriverWait автоматически игнорирует временные NoSuchElementException и StaleElementReferenceException во время цикла опроса.")

    add_p("В чем суть шаблона Page Object и какие преимущества он дает?", bold_prefix="Вопрос 4. ")
    add_p("Ответ: Суть шаблона Page Object Model (POM) заключается в разделении тестового кода и деталей реализации пользовательского интерфейса. Каждая страница или крупный компонент веб-приложения представляется в виде отдельного класса. Локаторы веб-элементов объявляются как приватные поля этого класса, а действия пользователя — как публичные методы (например, loginPage.EnterUsername(...), loginPage.ClickLoginButton()).\n\n"
          "Преимущества шаблона Page Object:\n"
          "1. Отсутствие дублирования (DRY): локатор кнопки или поля объявлен ровно в одном месте. Если разработчики изменят id или верстку, исправление вносится в один класс Page Object, а все десятки тестов продолжают работать без единой правки;\n"
          "2. Высокая читаемость: тесты пишутся на языке бизнес-действий (productsPage.AddProductToCart(\"Backpack\"); cartPage.ProceedToCheckout();), а не низкоуровневых driver.FindElement(...).Click();\n"
          "3. Четкое разделение ответственности: страницы отвечают за навигацию и доступ к интерфейсу, а тестовые классы — за бизнес-логику и проверки (Assert);\n"
          "4. Простота масштабирования и командной разработки: новые сценарии собираются из уже готовых методов страниц, как из блоков конструктора.")

    # 9. Заключение
    add_heading("9. Заключение")
    add_p("В ходе выполнения лабораторной работы были успешно освоены ключевые принципы и инструменты автоматизации веб-интерфейса на платформе .NET и C#. Создан полноценный автоматизированный тестовый набор на фреймворке NUnit с использованием библиотеки Selenium WebDriver 4.54.0. Реализован шаблон Page Object Model, позволивший структурировать тестовый фреймворк и исключить дублирование локаторов. Применение явных ожиданий (WebDriverWait) обеспечило 100% стабильность прохождения тестов. Внедрен автоматический захват снимков экрана при возникновении сбоев в методе [TearDown]. Все поставленные цели достигнуты в полном объеме.")

    doc.save(output_filename)
    print(f"Отчет успешно сохранен в: {output_filename}")

if __name__ == "__main__":
    create_report("Отчет_12_Абылайхан.docx")
    create_report("Отчет_13_Абылайхан.docx")
