import docx
from docx.shared import Pt, Inches
from docx.enum.text import WD_ALIGN_PARAGRAPH

doc = docx.Document()

# Настройка полей по ГОСТу (левое 3 см, правое 1.5 см, верх/низ 2 см)
for section in doc.sections:
    section.top_margin = Inches(0.79)
    section.bottom_margin = Inches(0.79)
    section.left_margin = Inches(1.18)
    section.right_margin = Inches(0.59)

def add_heading(text, level=1):
    p = doc.add_paragraph()
    run = p.add_run(text)
    run.font.name = 'Times New Roman'
    run.font.bold = True
    run.font.size = Pt(14 if level == 1 else 12)
    p.paragraph_format.space_before = Pt(10)
    p.paragraph_format.space_after = Pt(4)
    return p

def add_p(text):
    p = doc.add_paragraph()
    p.paragraph_format.space_after = Pt(4)
    p.paragraph_format.line_spacing = 1.15
    run = p.add_run(text)
    run.font.name = 'Times New Roman'
    run.font.size = Pt(12)
    return p

# Шапка отчета
p_top = doc.add_paragraph()
p_top.alignment = WD_ALIGN_PARAGRAPH.CENTER
r1 = p_top.add_run("МИНИСТЕРСТВО НАУКИ И ВЫСШЕГО ОБРАЗОВАНИЯ РЕСПУБЛИКИ КАЗАХСТАН\n\n")
r1.font.bold = True
r1.font.name = 'Times New Roman'

p_title = doc.add_paragraph()
p_title.alignment = WD_ALIGN_PARAGRAPH.CENTER
r2 = p_title.add_run("ОТЧЁТ ПО ЛАБОРАТОРНОЙ РАБОТЕ №3\n«Интеграционное тестирование»\n\n")
r2.font.bold = True
r2.font.size = Pt(15)
r2.font.name = 'Times New Roman'

p_info = doc.add_paragraph()
p_info.paragraph_format.left_indent = Inches(3.2)
r3 = p_info.add_run("Выполнил: ст. гр. Аж45\nТабидулла Абылайхан\nДисциплина: Анализ, тестирование и отладка приложений\nСреда: VS Code (.NET 9.0 SDK, NUnit)\n2026 г.\n\n")
r3.font.name = 'Times New Roman'

add_heading("1. Цель работы")
add_p("Овладение навыками интеграционного тестирования межмодульного взаимодействия и архитектуры программного комплекса на примере банковского сервиса Freedom Bank.")

add_heading("2. Краткие теоретические сведения")
add_p("Интеграционное тестирование (тестирование архитектуры) — этап проверки ПО, на котором оценивается корректность взаимодействия между скомпонованными модулями, базами данных и внешними сервисами.")
add_p("В работе применён восходящий метод (Bottom-up): сначала реализован низкоуровневый модуль хранения данных (AccountRepository), к которому затем подключён высокоуровневый модуль бизнес-логики (FreedomBankService).")

add_heading("3. Архитектура интеграции и ход работы")
add_p("1. Инициализировано решение FreedomBank.sln и два проекта: FreedomBank (библиотека классов) и FreedomBank.Tests (NUnit-тесты).\n2. Реализованы классы:\n   • Account.cs — модель счёта (AccountId, Balance).\n   • AccountRepository.cs — хранилище данных (SaveAccount, GetAccount, UpdateBalance).\n   • FreedomBankService.cs — бизнес-логика перевода средств (ExecuteTransfer) и конвертации монет Freedom Coins (ConvertAndDepositFreedom).\n3. В проекте FreedomBank.Tests создан класс FreedomBankIntegrationTests.cs, проверяющий сквозное сохранение изменений в репозитории при выполнении транзакций.")

add_heading("4. Результаты выполнения dotnet test")
add_p("Результаты прогона интеграционных тестов в CLI (.NET 9.0):\n• Всего тестов: 3\n• Успешно пройдено: 3 (100%)\n• Ошибок / Пропущено: 0\n• Длительность: 24 ms\n\nТестовые сценарии:\n1. ExecuteTransfer_IntegrationWithRepository_UpdatesBothAccountsInDatabase — PASSED (перевод 3 000 KZT с обновлением балансов в БД до 7 000 KZT и 5 000 KZT).\n2. ExecuteTransfer_InsufficientBalance_DoesNotChangeDatabaseState — PASSED (блокировка перевода при нехватке средств и целостность остатков 10 000 KZT и 2 000 KZT).\n3. ConvertAndDepositFreedom_Integration_UpdatesAccountBalanceCorrectly — PASSED (конвертация 10 F по курсу 1 F = 7.38 KZT и пополнение счёта до 10 073.8 KZT).")

add_heading("5. Выводы по работе")
add_p("В ходе работы успешно освоены навыки проведения интеграционного тестирования архитектуры системы методом Bottom-up. Написанный комплекс тестов подтвердил полную сохранность транзакций и корректность межмодульного взаимодействия между FreedomBankService и AccountRepository.")

doc.save("Отчет_Лабораторная_3_Табидулла.docx")
print("Файл 'Отчет_Лабораторная_3_Табидулла.docx' успешно сгенерирован!")
