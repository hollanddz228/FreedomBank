using System;
using System.Text.RegularExpressions;

namespace FreedomBank;

/// <summary>
/// Модуль тестирования методом "черного ящика" (Лабораторная работа №8).
/// Реализует функции согласно вариантам и технику таблиц принятия решений.
/// Все проверки строятся исключительно на требованиях спецификации.
/// </summary>
public static class BlackBoxModule
{
    // =========================================================================
    // ВАРИАНТ 1: ПРОВЕРКА ВОЗРАСТА КЛИЕНТА (18 - 65 ЛЕТ ВКЛЮЧИТЕЛЬНО)
    // Спецификация:
    // - Допустимый класс эквивалентности: 18 <= age <= 65 -> true
    // - Недопустимый класс (несовершеннолетние): age < 18 -> ArgumentOutOfRangeException
    // - Недопустимый класс (пенсионный возраст выше лимита): age > 65 -> ArgumentOutOfRangeException
    // - Аномальный класс (отрицательные числа, свыше 120): age < 0 || age > 120 -> ArgumentOutOfRangeException
    // Граничные значения: 17, 18, 19, 64, 65, 66.
    // =========================================================================
    public static bool ValidateClientAge(int age)
    {
        if (age < 0 || age > 120)
            throw new ArgumentOutOfRangeException(nameof(age), "Недопустимый физиологический возраст человека.");

        if (age < 18)
            throw new ArgumentOutOfRangeException(nameof(age), "Регистрация доступна только лицам, достигшим 18 лет.");

        if (age > 65)
            throw new ArgumentOutOfRangeException(nameof(age), "Регистрация кредитного продукта ограничена возрастом 65 лет.");

        return true;
    }

    // =========================================================================
    // ВАРИАНТ 2: ПРОВЕРКА ПАРОЛЯ FREEDOM SUPERAPP
    // Спецификация:
    // - Длина от 8 до 20 символов включительно.
    // - Обязательно наличие хотя бы одной цифры (0-9).
    // - Обязательно наличие хотя бы одной заглавной буквы латиницы/кириллицы.
    // - Запрет пробелов и пустых строк.
    // Граничные значения длины: 7, 8, 9, 19, 20, 21.
    // =========================================================================
    public static bool ValidatePassword(string? password)
    {
        if (string.IsNullOrEmpty(password))
            return false;

        if (password.Contains(' '))
            return false;

        if (password.Length < 8 || password.Length > 20)
            return false;

        bool hasDigit = false;
        bool hasUpper = false;

        foreach (char c in password)
        {
            if (char.IsDigit(c))
                hasDigit = true;
            if (char.IsUpper(c))
                hasUpper = true;
        }

        return hasDigit && hasUpper;
    }

    // =========================================================================
    // ВАРИАНТ 3: РАСЧЕТ СКИДКИ / КЕШБЭКА FREEDOM FINANCE
    // Спецификация:
    // - Сумма до 5 000 тг (0 <= amount < 5 000) -> 0% (0.00)
    // - Сумма от 5 000 до 20 000 тг (5 000 <= amount <= 20 000) -> 5% (0.05)
    // - Сумма свыше 20 000 тг (amount > 20 000) -> 10% (0.10)
    // - Отрицательная сумма -> ArgumentException
    // Граничные значения: -1, 0, 4999, 5000, 5001, 19999, 20000, 20001.
    // =========================================================================
    public static decimal CalculateDiscount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Сумма транзакции не может быть отрицательной.", nameof(amount));

        if (amount < 5000m)
            return 0m;
        
        if (amount <= 20000m)
            return 0.05m;

        return 0.10m;
    }

    // =========================================================================
    // ВАРИАНТ 4: ОПРЕДЕЛЕНИЕ ТИПА ТРЕУГОЛЬНИКА
    // =========================================================================
    public static string DetermineTriangleType(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0)
            return "Не существует";

        if (a + b <= c || a + c <= b || b + c <= a)
            return "Не существует";

        if (Math.Abs(a - b) < 1e-9 && Math.Abs(b - c) < 1e-9)
            return "Равносторонний";

        if (Math.Abs(a - b) < 1e-9 || Math.Abs(a - c) < 1e-9 || Math.Abs(b - c) < 1e-9)
            return "Равнобедренный";

        return "Разносторонний";
    }

    // =========================================================================
    // ВАРИАНТ 5: ПЕРЕВОД БАЛЛОВ В ОЦЕНКУ
    // 0–49 -> "2", 50–69 -> "3", 70–89 -> "4", 90–100 -> "5"
    // =========================================================================
    public static string ScoreToGrade(int score)
    {
        if (score < 0 || score > 100)
            throw new ArgumentOutOfRangeException(nameof(score), "Баллы должны быть в диапазоне от 0 до 100.");

        if (score <= 49)
            return "2";
        if (score <= 69)
            return "3";
        if (score <= 89)
            return "4";
        return "5";
    }

    // =========================================================================
    // ТАБЛИЦА ПРИНЯТИЯ РЕШЕНИЙ (DECISION TABLE)
    // Кредитный андеррайтинг Freedom Bank (Одобрение займа)
    // Условия:
    // C1: Кредитная история положительная (GoodCreditHistory: true/false)
    // C2: Официальный доход >= 250 000 KZT (HasSufficientIncome: true/false)
    // C3: Наличие депозита / залога в Freedom Bank (HasCollateralOrDeposit: true/false)
    //
    // Действия (Решения):
    // R1: (T, T, T) -> "Одобрен Premium"
    // R2: (T, T, F) -> "Одобрен Standard"
    // R3: (T, F, T) -> "Одобрен со сниженным лимитом"
    // R4: (T, F, F) -> "Отказ (недостаточный доход)"
    // R5: (F, T, T) -> "Одобрен под залог (Restricted)"
    // R6: (F, T, F) -> "Отказ (плохая кредитная история)"
    // R7: (F, F, T) -> "Отказ (высокий совокупный риск)"
    // R8: (F, F, F) -> "Категорический отказ"
    // =========================================================================
    public static string DecideCreditUnderwriting(bool goodCreditHistory, bool hasSufficientIncome, bool hasCollateralOrDeposit)
    {
        if (goodCreditHistory)
        {
            if (hasSufficientIncome)
            {
                return hasCollateralOrDeposit ? "Одобрен Premium" : "Одобрен Standard";
            }
            else
            {
                return hasCollateralOrDeposit ? "Одобрен со сниженным лимитом" : "Отказ (недостаточный доход)";
            }
        }
        else
        {
            if (hasSufficientIncome && hasCollateralOrDeposit)
            {
                return "Одобрен под залог (Restricted)";
            }
            if (hasSufficientIncome && !hasCollateralOrDeposit)
            {
                return "Отказ (плохая кредитная история)";
            }
            if (!hasSufficientIncome && hasCollateralOrDeposit)
            {
                return "Отказ (высокий совокупный риск)";
            }
            return "Категорический отказ";
        }
    }
}

