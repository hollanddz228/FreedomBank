using System;
using NUnit.Framework;
using FreedomBank;

namespace FreedomBank.Tests;

/// <summary>
/// Тестовый набор для Лабораторной работы №8:
/// Тестирование методом «черного ящика» (Black-Box Testing).
/// Реализует классы эквивалентности, анализ граничных значений и таблицы принятия решений.
/// </summary>
[TestFixture]
[Category("Regression")] // ЛР13: весь набор — полный регрессионный прогон
public class FreedomBankBlackBoxTests
{
    // =========================================================================
    // 1. ВАРИАНТ 1: ПРОВЕРКА ВОЗРАСТА КЛИЕНТА (КЛАССЫ ЭКВИВАЛЕНТНОСТИ И ГРАНИЦЫ)
    // Допустимый класс: [18..65]
    // Недопустимые классы: [<18], [>65], отрицательные, [>120]
    // =========================================================================

    [TestCase(18, true, TestName = "BlackBox_Age_Boundary_LowerExact18_Valid")]
    [TestCase(19, true, TestName = "BlackBox_Age_Boundary_LowerPlusOne19_Valid")]
    [TestCase(30, true, TestName = "BlackBox_Age_Equivalence_MiddleValid")]
    [TestCase(64, true, TestName = "BlackBox_Age_Boundary_UpperMinusOne64_Valid")]
    [TestCase(65, true, TestName = "BlackBox_Age_Boundary_UpperExact65_Valid")]
    public void BlackBox_AgeValidation_ValidClassesAndBoundaries_ReturnsTrue(int age, bool expected)
    {
        bool result = BlackBoxModule.ValidateClientAge(age);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(17, TestName = "BlackBox_Age_Boundary_LowerMinusOne17_Throws")]
    [TestCase(0, TestName = "BlackBox_Age_Boundary_Infant_Throws")]
    [TestCase(-5, TestName = "BlackBox_Age_Equivalence_NegativeAge_Throws")]
    [TestCase(66, TestName = "BlackBox_Age_Boundary_UpperPlusOne66_Throws")]
    [TestCase(90, TestName = "BlackBox_Age_Equivalence_TooOld_Throws")]
    [TestCase(150, TestName = "BlackBox_Age_Equivalence_PhysiologicallyImpossible_Throws")]
    public void BlackBox_AgeValidation_InvalidClassesAndBoundaries_ThrowsException(int invalidAge)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            BlackBoxModule.ValidateClientAge(invalidAge);
        });
    }

    // =========================================================================
    // 2. ВАРИАНТ 2: ПРОВЕРКА ПАРОЛЯ SUPERAPP (ГРАНИЦЫ ДЛИНЫ И СОСТАВ)
    // Классы: длина 8..20, наличие цифры, заглавной буквы, отсутствие пробелов.
    // =========================================================================

    [TestCase("Pass1234", true, TestName = "BlackBox_Password_Boundary_ExactLength8_Valid")]
    [TestCase("FreedomBank2026Super", true, TestName = "BlackBox_Password_Boundary_ExactLength20_Valid")]
    [TestCase("ValidP12", true, TestName = "BlackBox_Password_Equivalence_Valid8Chars")]
    [TestCase("Short1A", false, TestName = "BlackBox_Password_Boundary_Length7_TooShort")]
    [TestCase("SuperLongPassword2026A", false, TestName = "BlackBox_Password_Boundary_Length22_TooLong")]
    [TestCase("alllowercase123", false, TestName = "BlackBox_Password_Equivalence_NoUppercase")]
    [TestCase("ALLUPPERCASEPASS", false, TestName = "BlackBox_Password_Equivalence_NoDigits")]
    [TestCase("Pass with Space1", false, TestName = "BlackBox_Password_Equivalence_ContainsSpace")]
    [TestCase("", false, TestName = "BlackBox_Password_Boundary_EmptyString")]
    [TestCase(null, false, TestName = "BlackBox_Password_Boundary_NullString")]
    public void BlackBox_PasswordValidation_EquivalenceClassesAndBoundaries(string? password, bool expected)
    {
        bool actual = BlackBoxModule.ValidatePassword(password);
        Assert.That(actual, Is.EqualTo(expected));
    }

    // =========================================================================
    // 3. ВАРИАНТ 3: РАСЧЕТ СКИДКИ / КЕШБЭКА (ГРАНИЧНЫЙ АНАЛИЗ ДИАПАЗОНОВ СУММ)
    // Класс 1: [0..4999.99] -> 0%
    // Класс 2: [5000.00..20000.00] -> 5%
    // Класс 3: [> 20000.00] -> 10%
    // =========================================================================

    [TestCase(0, 0.00, TestName = "BlackBox_Discount_Boundary_MinZero_0Percent")]
    [TestCase(4999, 0.00, TestName = "BlackBox_Discount_Boundary_4999_0Percent")]
    [TestCase(5000, 0.05, TestName = "BlackBox_Discount_Boundary_5000_ExactThreshold5Percent")]
    [TestCase(5001, 0.05, TestName = "BlackBox_Discount_Boundary_5001_5Percent")]
    [TestCase(19999, 0.05, TestName = "BlackBox_Discount_Boundary_19999_5Percent")]
    [TestCase(20000, 0.05, TestName = "BlackBox_Discount_Boundary_20000_ExactThreshold5Percent")]
    [TestCase(20001, 0.10, TestName = "BlackBox_Discount_Boundary_20001_10Percent")]
    [TestCase(100000, 0.10, TestName = "BlackBox_Discount_Equivalence_LargeAmount_10Percent")]
    public void BlackBox_DiscountCalculation_BoundaryValueAnalysis(decimal amount, decimal expectedDiscount)
    {
        decimal actual = BlackBoxModule.CalculateDiscount(amount);
        Assert.That(actual, Is.EqualTo(expectedDiscount));
    }

    [Test]
    public void BlackBox_DiscountCalculation_NegativeAmount_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            BlackBoxModule.CalculateDiscount(-1m);
        });
    }

    // =========================================================================
    // 4. ТАБЛИЦА ПРИНЯТИЯ РЕШЕНИЙ (DECISION TABLE)
    // 8 правил кредитного андеррайтинга (R1 - R8)
    // =========================================================================

    [TestCase(true, true, true, "Одобрен Premium", TestName = "BlackBox_DecisionTable_Rule1_AllConditionsMet")]
    [TestCase(true, true, false, "Одобрен Standard", TestName = "BlackBox_DecisionTable_Rule2_GoodCreditAndIncome_NoDeposit")]
    [TestCase(true, false, true, "Одобрен со сниженным лимитом", TestName = "BlackBox_DecisionTable_Rule3_GoodCreditLowIncome_HasDeposit")]
    [TestCase(true, false, false, "Отказ (недостаточный доход)", TestName = "BlackBox_DecisionTable_Rule4_GoodCreditLowIncome_NoDeposit")]
    [TestCase(false, true, true, "Одобрен под залог (Restricted)", TestName = "BlackBox_DecisionTable_Rule5_BadCreditHighIncome_HasCollateral")]
    [TestCase(false, true, false, "Отказ (плохая кредитная история)", TestName = "BlackBox_DecisionTable_Rule6_BadCreditHighIncome_NoCollateral")]
    [TestCase(false, false, true, "Отказ (высокий совокупный риск)", TestName = "BlackBox_DecisionTable_Rule7_BadCreditLowIncome_HasDeposit")]
    [TestCase(false, false, false, "Категорический отказ", TestName = "BlackBox_DecisionTable_Rule8_AllConditionsFailed")]
    public void BlackBox_DecisionTable_CreditUnderwriting_AllRulesCovered(
        bool creditHistory,
        bool sufficientIncome,
        bool hasDeposit,
        string expectedDecision)
    {
        string actual = BlackBoxModule.DecideCreditUnderwriting(creditHistory, sufficientIncome, hasDeposit);
        Assert.That(actual, Is.EqualTo(expectedDecision));
    }

    // =========================================================================
    // 5. ВАРИАНТЫ 4 И 5: ТРЕУГОЛЬНИК И БАЛЛЫ
    // =========================================================================

    [TestCase(5, 5, 5, "Равносторонний", TestName = "BlackBox_Triangle_Equilateral")]
    [TestCase(5, 5, 8, "Равнобедренный", TestName = "BlackBox_Triangle_Isosceles")]
    [TestCase(3, 4, 5, "Разносторонний", TestName = "BlackBox_Triangle_Scalene")]
    [TestCase(1, 2, 10, "Не существует", TestName = "BlackBox_Triangle_NonExistent_SumCondition")]
    [TestCase(-1, 5, 5, "Не существует", TestName = "BlackBox_Triangle_NegativeSide")]
    public void BlackBox_TriangleClassification_EquivalenceClasses(double a, double b, double c, string expected)
    {
        string actual = BlackBoxModule.DetermineTriangleType(a, b, c);
        Assert.That(actual, Is.EqualTo(expected));
    }

    [TestCase(0, "2")]
    [TestCase(49, "2")]
    [TestCase(50, "3")]
    [TestCase(69, "3")]
    [TestCase(70, "4")]
    [TestCase(89, "4")]
    [TestCase(90, "5")]
    [TestCase(100, "5")]
    public void BlackBox_ScoreToGrade_BoundaryValues(int score, string expectedGrade)
    {
        string actual = BlackBoxModule.ScoreToGrade(score);
        Assert.That(actual, Is.EqualTo(expectedGrade));
    }
}

