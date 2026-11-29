using System;

namespace FreedomBank;

public class LoanEvaluationResult
{
    public bool IsApproved { get; set; }
    public decimal ApprovedAmount { get; set; }
    public double InterestRate { get; set; }
    public string DecisionReason { get; set; } = string.Empty;
}

/// <summary>
/// Модуль тестирования методом "белого ящика" (Лабораторная работа №9).
/// Включает метод Classify(a, b) из задания преподавателя
/// и банковский модуль скоринга займов Freedom Bank с полным анализом потока управления.
/// </summary>
public static class WhiteBoxModule
{
    // =========================================================================
    // 1. МЕТОД ИЗ ЗАДАНИЯ ПРЕПОДАВАТЕЛЯ: CLASSIFY(a, b)
    // =========================================================================
    // Граф потока управления (CFG):
    // Узел 1: Вход
    // Узел 2: Условие (a < 0)
    // Узел 3: Условие (b < 0)
    // Узел 4: return "error"
    // Узел 5: Условие (a > b)
    // Узел 6: return "a"
    // Узел 7: Условие (a < b)
    // Узел 8: return "b"
    // Узел 9: return "equal"
    // Узел 10: Конец метода
    //
    // Цикломатическая сложность V(G) по формуле Маккейба:
    // Число простых предикатов P = 4: (a < 0), (b < 0), (a > b), (a < b)
    // V(G) = P + 1 = 4 + 1 = 5.
    // Число независимых путей = 5.
    // =========================================================================
    public static string Classify(int a, int b)
    {
        if (a < 0 || b < 0)
            return "error";
        if (a > b)
            return "a";
        else if (a < b)
            return "b";
        return "equal";
    }

    // =========================================================================
    // 2. БАНКОВСКИЙ МОДУЛЬ: СКОРИНГ КРЕДИТНОЙ ЗАЯВКИ FREEDOM LOAN
    // Разработан для демонстрации покрытия ветвей (Branch Coverage >= 80% / 100%)
    // =========================================================================
    public static LoanEvaluationResult EvaluateLoanApplication(
        int age,
        decimal monthlyIncome,
        decimal requestedAmount,
        int creditScore,
        bool isExistingClient)
    {
        // Ветвь 1: Некорректные входные параметры (границы сумм и дохода)
        if (monthlyIncome <= 0 || requestedAmount <= 0)
        {
            return new LoanEvaluationResult
            {
                IsApproved = false,
                ApprovedAmount = 0m,
                InterestRate = 0.0,
                DecisionReason = "Некорректные финансовые параметры: доход и запрашиваемая сумма должны быть строго больше 0."
            };
        }

        // Ветвь 2: Возрастной ценз (18 <= age <= 65)
        if (age < 18 || age > 65)
        {
            return new LoanEvaluationResult
            {
                IsApproved = false,
                ApprovedAmount = 0m,
                InterestRate = 0.0,
                DecisionReason = "Отказ по возрасту: заявитель должен быть в возрасте от 18 до 65 лет включительно."
            };
        }

        // Ветвь 3: Критически низкий кредитный скоринг (Credit Score < 500)
        if (creditScore < 500)
        {
            return new LoanEvaluationResult
            {
                IsApproved = false,
                ApprovedAmount = 0m,
                InterestRate = 0.0,
                DecisionReason = "Отказ по скорингу: рейтинг ниже допустимого порога 500 пунктов."
            };
        }

        // Ветвь 4: Проверка долговой нагрузки (DTI: сумма займа > 6 месячных доходов)
        decimal maxAllowedAmount = monthlyIncome * 6m;
        decimal finalApprovedAmount = requestedAmount;

        if (requestedAmount > maxAllowedAmount)
        {
            if (isExistingClient && creditScore >= 750)
            {
                // Для надежных лояльных клиентов снижаем сумму до максимально допустимой
                finalApprovedAmount = maxAllowedAmount;
            }
            else
            {
                return new LoanEvaluationResult
                {
                    IsApproved = false,
                    ApprovedAmount = 0m,
                    InterestRate = 0.0,
                    DecisionReason = "Отказ: запрошенная сумма превышает допустимый лимит кредитной нагрузки."
                };
            }
        }

        // Ветвь 5: Определение процентной ставки по шкале скоринга и статуса лояльности
        double baseRate;
        if (creditScore >= 750)
        {
            baseRate = 14.5; // Отличный скоринг
        }
        else if (creditScore >= 650)
        {
            baseRate = 18.0; // Средний скоринг
        }
        else
        {
            baseRate = 22.5; // Минимально допустимый скоринг (500-649)
        }

        // Ветвь 6: Льгота для зарплатных клиентов Freedom Bank (-2.0% годовых)
        if (isExistingClient)
        {
            baseRate -= 2.0;
        }

        return new LoanEvaluationResult
        {
            IsApproved = true,
            ApprovedAmount = finalApprovedAmount,
            InterestRate = Math.Round(baseRate, 2),
            DecisionReason = finalApprovedAmount < requestedAmount
                ? "Одобрен с понижением лимита по правилу долговой нагрузки."
                : "Заявка полностью одобрена на стандартных условиях."
        };
    }
}

