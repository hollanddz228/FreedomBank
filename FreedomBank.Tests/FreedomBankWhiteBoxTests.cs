using System;
using System.Collections.Generic;
using NUnit.Framework;
using FreedomBank;

namespace FreedomBank.Tests;

/// <summary>
/// Тестовый набор для Лабораторной работы №9:
/// Тестирование методом «белого ящика» (White-Box Testing) и анализ покрытия кода.
/// </summary>
[TestFixture]
[Category("Regression")] // ЛР13: весь набор — полный регрессионный прогон
public class FreedomBankWhiteBoxTests
{
    // =========================================================================
    // 1. МЕТОД CLASSIFY(a, b): ПОКРЫТИЕ ПУТЕЙ (PATH COVERAGE) - ВСЕ 5 НЕЗАВИСИМЫХ ПУТЕЙ
    // Цикломатическая сложность V(G) = 5
    // Путь 1: a < 0 -> "error"
    // Путь 2: a >= 0 && b < 0 -> "error"
    // Путь 3: a >= 0 && b >= 0 && a > b -> "a"
    // Путь 4: a >= 0 && b >= 0 && a < b -> "b"
    // Путь 5: a >= 0 && b >= 0 && a == b -> "equal"
    // =========================================================================
    [TestCase(-1, 5, "error", TestName = "WhiteBox_Classify_Path1_NegativeA")]
    [TestCase(5, -1, "error", TestName = "WhiteBox_Classify_Path2_NegativeB")]
    [TestCase(10, 3, "a", TestName = "WhiteBox_Classify_Path3_AGreaterThanB")]
    [TestCase(3, 10, "b", TestName = "WhiteBox_Classify_Path4_ALessThanB")]
    [TestCase(7, 7, "equal", TestName = "WhiteBox_Classify_Path5_AEqualsB")]
    public void WhiteBox_Classify_PathCoverage_ExecutesAllIndependentPaths(int a, int b, string expected)
    {
        TestContext.Progress.WriteLine($"\n[БЕЛЫЙ ЯЩИК: CLASSIFY] Входные данные: a={a}, b={b} | Ожидается: '{expected}'");

        string actual = WhiteBoxModule.Classify(a, b);

        TestContext.Progress.WriteLine($"   Фактический результат: '{actual}' -> Совпадает с путем графа управления.");
        Assert.That(actual, Is.EqualTo(expected));
    }

    // =========================================================================
    // 2. СРАВНЕНИЕ НАБОРОВ ТЕСТОВ (ОПЕРАТОРЫ, ВЕТВИ, УСЛОВИЯ)
    // =========================================================================

    [Test]
    public void WhiteBox_Classify_StatementCoverage_SetOf4Tests()
    {
        // Покрытие операторов (Statement Coverage) требует выполнить все 4 return:
        // Достаточно 4 тестов: (-1, 0) -> "error", (5, 2) -> "a", (2, 5) -> "b", (3, 3) -> "equal"
        Assert.That(WhiteBoxModule.Classify(-1, 0), Is.EqualTo("error"));
        Assert.That(WhiteBoxModule.Classify(5, 2), Is.EqualTo("a"));
        Assert.That(WhiteBoxModule.Classify(2, 5), Is.EqualTo("b"));
        Assert.That(WhiteBoxModule.Classify(3, 3), Is.EqualTo("equal"));
        TestContext.Progress.WriteLine("[Statement Coverage]: 4 теста покрывают 100% операторов метода Classify.");
    }

    [Test]
    public void WhiteBox_Classify_BranchCoverage_RequiresTrueAndFalseBranches()
    {
        // Покрытие ветвей (Branch Coverage):
        // Каждое ветвление (if) должно принять значение true и false:
        // if1 (a<0 || b<0): True: (-1, 5) или (5, -1); False: (5, 5)
        // if2 (a > b): True: (5, 2); False: (2, 5)
        // if3 (a < b): True: (2, 5); False: (3, 3)
        Assert.That(WhiteBoxModule.Classify(-1, 5), Is.EqualTo("error"));
        Assert.That(WhiteBoxModule.Classify(5, 2), Is.EqualTo("a"));
        Assert.That(WhiteBoxModule.Classify(2, 5), Is.EqualTo("b"));
        Assert.That(WhiteBoxModule.Classify(4, 4), Is.EqualTo("equal"));
        TestContext.Progress.WriteLine("[Branch Coverage]: 4 теста покрывают все ветви переходов графа.");
    }

    [Test]
    public void WhiteBox_Classify_ConditionCoverage_AllAtomicConditionsTested()
    {
        // Покрытие простых условий (Condition Coverage):
        // В составном условии (a < 0 || b < 0) каждое простое условие должно быть True и False:
        // C1: (a < 0) -> True: a = -2; False: a = 2
        // C2: (b < 0) -> True: b = -3; False: b = 3
        Assert.That(WhiteBoxModule.Classify(-2, 3), Is.EqualTo("error")); // C1=T, C2=F
        Assert.That(WhiteBoxModule.Classify(2, -3), Is.EqualTo("error")); // C1=F, C2=T
        Assert.That(WhiteBoxModule.Classify(-2, -3), Is.EqualTo("error")); // C1=T, C2=T
        Assert.That(WhiteBoxModule.Classify(5, 2), Is.EqualTo("a"));      // C1=F, C2=F -> if2 T
        Assert.That(WhiteBoxModule.Classify(2, 5), Is.EqualTo("b"));      // C1=F, C2=F -> if3 T
        Assert.That(WhiteBoxModule.Classify(2, 2), Is.EqualTo("equal"));  // C1=F, C2=F -> else
        TestContext.Progress.WriteLine("[Condition Coverage]: Все простые атомарные условия проверены на True и False.");
    }

    // =========================================================================
    // 3. БАНКОВСКИЙ МОДУЛЬ: 100% ПОКРЫТИЕ ВЕТВЕЙ (BRANCH COVERAGE >= 80%)
    // ДЛЯ МОДУЛЯ СКОРИНГА КРЕДИТНЫХ ЗАЯВОК FREEDOM LOAN
    // =========================================================================

    [Test]
    public void WhiteBox_LoanScoring_Branch1_InvalidFinancialParams()
    {
        // Некорректный доход (0) или отрицательная сумма
        var res1 = WhiteBoxModule.EvaluateLoanApplication(25, 0m, 100_000m, 700, true);
        var res2 = WhiteBoxModule.EvaluateLoanApplication(25, 300_000m, -500m, 700, true);

        Assert.That(res1.IsApproved, Is.False);
        Assert.That(res1.DecisionReason, Does.Contain("Некорректные финансовые параметры"));
        Assert.That(res2.IsApproved, Is.False);
    }

    [Test]
    public void WhiteBox_LoanScoring_Branch2_AgeRestrictions_BoundaryTests()
    {
        // Моложе 18 лет (17) и старше 65 лет (66)
        var underAge = WhiteBoxModule.EvaluateLoanApplication(17, 300_000m, 500_000m, 700, false);
        var overAge = WhiteBoxModule.EvaluateLoanApplication(66, 300_000m, 500_000m, 700, false);

        Assert.That(underAge.IsApproved, Is.False);
        Assert.That(underAge.DecisionReason, Does.Contain("Отказ по возрасту"));
        Assert.That(overAge.IsApproved, Is.False);
        Assert.That(overAge.DecisionReason, Does.Contain("Отказ по возрасту"));
    }

    [Test]
    public void WhiteBox_LoanScoring_Branch3_LowCreditScore_Rejection()
    {
        // Скоринг 499 (меньше 500)
        var result = WhiteBoxModule.EvaluateLoanApplication(30, 400_000m, 1_000_000m, 499, false);

        Assert.That(result.IsApproved, Is.False);
        Assert.That(result.DecisionReason, Does.Contain("Отказ по скорингу"));
    }

    [Test]
    public void WhiteBox_LoanScoring_Branch4A_HighDTI_LoyalClient_ReducedAmount()
    {
        // Запрошено 3 000 000 KZT при доходе 300 000 KZT (максимум 6 * 300 000 = 1 800 000)
        // Лояльный клиент (isExistingClient=true, creditScore=780 >= 750)
        var result = WhiteBoxModule.EvaluateLoanApplication(35, 300_000m, 3_000_000m, 780, true);

        Assert.That(result.IsApproved, Is.True);
        Assert.That(result.ApprovedAmount, Is.EqualTo(1_800_000m));
        Assert.That(result.DecisionReason, Does.Contain("понижением лимита"));
        Assert.That(result.InterestRate, Is.EqualTo(12.5)); // 14.5% - 2.0% скидка лояльности
    }

    [Test]
    public void WhiteBox_LoanScoring_Branch4B_HighDTI_NonLoyalClient_Rejection()
    {
        // Превышение лимита нагрузки нелояльным клиентом
        var result = WhiteBoxModule.EvaluateLoanApplication(35, 300_000m, 3_000_000m, 600, false);

        Assert.That(result.IsApproved, Is.False);
        Assert.That(result.DecisionReason, Does.Contain("превышает допустимый лимит"));
    }

    [Test]
    public void WhiteBox_LoanScoring_Branch5_AllScoreBandsAndLoyaltyDiscounts()
    {
        // Тест диапазона скоринга >= 750, зарплатный клиент (-2.0%)
        var excellent = WhiteBoxModule.EvaluateLoanApplication(28, 500_000m, 1_000_000m, 750, true);
        Assert.That(excellent.IsApproved, Is.True);
        Assert.That(excellent.InterestRate, Is.EqualTo(12.5)); // 14.5 - 2.0

        // Тест диапазона скоринга 650..749, без зарплатного проекта
        var good = WhiteBoxModule.EvaluateLoanApplication(28, 500_000m, 1_000_000m, 700, false);
        Assert.That(good.IsApproved, Is.True);
        Assert.That(good.InterestRate, Is.EqualTo(18.0));

        // Тест диапазона скоринга 500..649, зарплатный клиент
        var fair = WhiteBoxModule.EvaluateLoanApplication(28, 500_000m, 1_000_000m, 550, true);
        Assert.That(fair.IsApproved, Is.True);
        Assert.That(fair.InterestRate, Is.EqualTo(20.5)); // 22.5 - 2.0

        // Тест диапазона скоринга 500..649, новый клиент
        var fairNew = WhiteBoxModule.EvaluateLoanApplication(28, 500_000m, 1_000_000m, 500, false);
        Assert.That(fairNew.IsApproved, Is.True);
        Assert.That(fairNew.InterestRate, Is.EqualTo(22.5));
    }
}

