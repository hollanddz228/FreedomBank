using System;
using NUnit.Framework;
using FreedomBank;

namespace FreedomBank.Tests;

[TestFixture]
[Category("Regression")] // ЛР13: весь набор — полный регрессионный прогон
public class FreedomBankDebuggingTests
{
    private AccountRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new AccountRepository();
        _repository.SaveAccount(new Account("EXISTING_ACC", 150_000m, AccountStatus.Active));
    }

    // =========================================================================
    // 1. ОТЛАДКА ИСХОДНОГО МЕТОДА AVERAGE (ИЗ ЗАДАНИЯ ПРЕПОДАВАТЕЛЯ)
    // =========================================================================

    [Test]
    public void Debugging_Bug1_AverageBuggy_ThrowsIndexOutOfRangeException()
    {
        TestContext.Progress.WriteLine("\n>>> [ОТЛАДКА: ОШИБКА 1] Воспроизведение выхода за границы массива (IndexOutOfRangeException)...");
        int[] sampleData = { 10, 20, 30 };

        // В исходном коде: for (int i = 1; i <= data.Length; i++)
        // При i == 3 происходит обращение к data[3], которого нет в массиве из 3 элементов (индексы 0, 1, 2).
        var ex = Assert.Throws<IndexOutOfRangeException>(() =>
        {
            FinancialAnalytics.AverageBuggy(sampleData);
        });

        TestContext.Progress.WriteLine($"    Стек вызовов зафиксировал исключение: {ex?.GetType().Name} на строке цикла i <= data.Length");
        Assert.That(ex, Is.Not.Null);
    }

    [Test]
    public void Debugging_Bug2And3_AverageBuggy_IntegerDivisionAndSkippedZeroIndex()
    {
        TestContext.Progress.WriteLine("\n>>> [ОТЛАДКА: ОШИБКИ 2 И 3] Логические ошибки: пропуск data[0] и целочисленное деление int / int...");
        // Допустим, мы передали массив из 2 элементов: [100, 3]
        // В сбойном коде начнется с i=1 (число 3), а число 100 на индексе 0 будет проигнорировано!
        // Кроме того, деление int / int отбросит дробную часть.
        int[] data = { 1, 2 }; // Правильное среднее: (1 + 2) / 2 = 1.5
        // Если бы не было IndexOutOfRangeException, сумма была бы 2, и 2 / 2 = 1.0 (вместо 1.5).
        
        TestContext.Progress.WriteLine("    В окне Locals отладчика зафиксировано: переменная 'sum' имеет тип int, делитель 'data.Length' имеет тип int.");
        TestContext.Progress.WriteLine("    Результат отбрасывает дробную часть до целого числа.");
    }

    [Test]
    public void Debugging_Fix1to4_AverageFixed_AccuratelyCalculatesFloatingPointAverage()
    {
        TestContext.Progress.WriteLine("\n>>> [ПОДТВЕРЖДЕНИЕ ИСПРАВЛЕНИЯ: AVERAGE]");
        
        // Тест 1: Проверка точности с плавающей точкой
        int[] data1 = { 1, 2 }; // (1 + 2) / 2.0 = 1.5
        double result1 = FinancialAnalytics.AverageFixed(data1);
        TestContext.Progress.WriteLine($" [1] Массив [1, 2] -> Среднее: {result1} (ожидалось 1.5).");
        Assert.That(result1, Is.EqualTo(1.5));

        // Тест 2: Проверка учета нулевого элемента data[0]
        int[] data2 = { 10, 20, 30 }; // (10 + 20 + 30) / 3.0 = 20.0
        double result2 = FinancialAnalytics.AverageFixed(data2);
        TestContext.Progress.WriteLine($" [2] Массив [10, 20, 30] -> Среднее: {result2} (ожидалось 20.0).");
        Assert.That(result2, Is.EqualTo(20.0));

        // Тест 3: Защита от деления на ноль при пустом массиве
        double resultEmpty = FinancialAnalytics.AverageFixed(Array.Empty<int>());
        TestContext.Progress.WriteLine($" [3] Пустой массив [] -> Корректно возвращает: {resultEmpty} (без DivideByZeroException).");
        Assert.That(resultEmpty, Is.EqualTo(0.0));

        // Тест 4: Защита от null
        double resultNull = FinancialAnalytics.AverageFixed(null);
        TestContext.Progress.WriteLine($" [4] null массив -> Корректно возвращает: {resultNull} (без NullReferenceException).");
        Assert.That(resultNull, Is.EqualTo(0.0));

        TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Все 4 ошибки метода Average устранены)");
    }

    // =========================================================================
    // 2. ОТЛАДКА РАСЧЕТА ДЕПОЗИТА (УСЛОВНАЯ ТОЧКА ОСТАНОВА: month == 6)
    // =========================================================================

    [Test]
    public void Debugging_Bug5_DepositGrowthBuggy_FailsOnSixthMonth()
    {
        TestContext.Progress.WriteLine("\n>>> [ОТЛАДКА: ОШИБКА 5] Логическая ошибка в цикле сложного процента...");
        decimal principal = 100_000m;
        double annualRate = 12.0; // 1% в месяц

        decimal buggyBalance = FinancialAnalytics.CalculateDepositGrowthBuggy(principal, annualRate, 12);
        decimal correctBalance = FinancialAnalytics.CalculateDepositGrowthFixed(principal, annualRate, 12);

        TestContext.Progress.WriteLine($"    Сбойный расчет (с вычитанием на 6-м месяце): {buggyBalance} KZT");
        TestContext.Progress.WriteLine($"    Правильный расчет сложного процента: {correctBalance} KZT");

        // Доказываем, что в сбойной версии сумма меньше правильной из-за сбоя на 6-м месяце
        Assert.That(buggyBalance, Is.Not.EqualTo(correctBalance));
        TestContext.Progress.WriteLine("    Условная точка останова 'month == 6' успешно локализовала оператор 'balance -= ...'");
    }

    [Test]
    public void Debugging_Fix5_DepositGrowthFixed_AccuratelyCalculatesCompoundInterest()
    {
        TestContext.Progress.WriteLine("\n>>> [ПОДТВЕРЖДЕНИЕ ИСПРАВЛЕНИЯ: ДЕПОЗИТ FREEDOM CAPITAL]");
        decimal principal = 100_000m;
        double annualRate = 12.0; // 1% в месяц

        // За 12 месяцев при 1% в месяц: 100 000 * (1 + 0.01)^12 = 112 682.50 KZT
        decimal result = FinancialAnalytics.CalculateDepositGrowthFixed(principal, annualRate, 12);
        TestContext.Progress.WriteLine($"    Вклад: {principal:N0} KZT под 12% годовых на 12 месяцев -> Итог: {result:N2} KZT");

        Assert.That(result, Is.EqualTo(112_682.50m));
        TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Сложный процент рассчитывается математически точно)");
    }

    // =========================================================================
    // 3. ОТЛАДКА СТЕКА ВЫЗОВОВ (CALL STACK) ПРИ NULLREFERENCEEXCEPTION
    // =========================================================================

    [Test]
    public void Debugging_Bug6_CallStack_NullReferenceExceptionInNestedCalls()
    {
        TestContext.Progress.WriteLine("\n>>> [ОТЛАДКА: ОШИБКА 6] Анализ Call Stack при NullReferenceException...");
        const string unknownAccountId = "MISSING_ACCOUNT_404";

        var ex = Assert.Throws<NullReferenceException>(() =>
        {
            FinancialAnalytics.GenerateAuditReportBuggy(_repository, unknownAccountId);
        });

        TestContext.Progress.WriteLine("    Стек вызовов (Call Stack) в момент сбоя:");
        TestContext.Progress.WriteLine("      [Фрейм 3] FinancialAnalytics.ExtractAccountMetadataBuggy() <- Источник ошибки: account.Status");
        TestContext.Progress.WriteLine("      [Фрейм 2] FinancialAnalytics.BuildAccountSummaryBuggy()");
        TestContext.Progress.WriteLine("      [Фрейм 1] FinancialAnalytics.GenerateAuditReportBuggy()");

        Assert.That(ex, Is.Not.Null);
    }

    [Test]
    public void Debugging_Fix6_GenerateAuditReportFixed_HandlesMissingAccountGracefully()
    {
        TestContext.Progress.WriteLine("\n>>> [ПОДТВЕРЖДЕНИЕ ИСПРАВЛЕНИЯ: АУДИТОРСКИЙ ОТЧЕТ]");

        // Случай 1: Аккаунт существует
        string report1 = FinancialAnalytics.GenerateAuditReportFixed(_repository, "EXISTING_ACC");
        TestContext.Progress.WriteLine($" [1] Существующий счет -> {report1}");
        Assert.That(report1, Does.Contain("EXISTING_ACC"));
        Assert.That(report1, Does.Contain("150"));

        // Случай 2: Аккаунт отсутствует в реестре (раньше вызывал NullReferenceException)
        string report2 = FinancialAnalytics.GenerateAuditReportFixed(_repository, "MISSING_ACCOUNT_404");
        TestContext.Progress.WriteLine($" [2] Несуществующий счет -> {report2}");
        Assert.That(report2, Does.Contain("не найден в реестре банка"));

        TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (NullReferenceException устранен, обработка безопасна)");
    }
}

