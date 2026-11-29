using System;
using System.Collections.Generic;

namespace FreedomBank;

/// <summary>
/// Модуль финансовой аналитики и расчетов для Лабораторной работы №7 "Отладка приложений".
/// Содержит методы с демонстрацией типичных ошибок (синтаксические, времени выполнения, логические)
/// и их исправленные версии, подтвержденные отладчиком и модульными тестами.
/// </summary>
public static class FinancialAnalytics
{
    // =========================================================================
    // ОШИБКА 1-4: ИСХОДНЫЙ КОД ИЗ ЗАДАНИЯ ПРЕПОДАВАТЕЛЯ (AVERAGE)
    // =========================================================================

    /// <summary>
    /// Исходный метод со всеми 4 ошибками из задания:
    /// 1. Выход за границы массива: i <= data.Length (IndexOutOfRangeException)
    /// 2. Пропуск первого элемента: i = 1 (вместо i = 0)
    /// 3. Логическая ошибка: целочисленное деление sum / data.Length (отбрасывание дроби)
    /// 4. Деление на ноль при data.Length == 0 (DivideByZeroException)
    /// </summary>
    public static double AverageBuggy(int[] data)
    {
        int sum = 0;
        for (int i = 1; i <= data.Length; i++)
            sum += data[i];
        return sum / data.Length;
    }

    /// <summary>
    /// Исправленный метод Average после работы в отладчике:
    /// - Проверка на null и пустой массив
    /// - Корректный диапазон цикла от 0 до data.Length - 1
    /// - Приведение к типу double для предотвращения потери точности при делении
    /// </summary>
    public static double AverageFixed(int[]? data)
    {
        if (data == null || data.Length == 0)
            return 0.0;

        double sum = 0;
        for (int i = 0; i < data.Length; i++)
        {
            sum += data[i];
        }

        return sum / data.Length;
    }

    // =========================================================================
    // ОШИБКА 5: СЛОЖНЫЙ ПРОЦЕНТ ДЕПОЗИТА (ДЛЯ УСЛОВНОЙ ТОЧКИ ОСТАНОВА CONDITIONAL BREAKPOINT)
    // =========================================================================

    /// <summary>
    /// Ошибка в расчете капитализации процентов депозита Freedom Capital:
    /// На 6-м месяце вместо начисления процента происходит ошибочное вычитание (человеческий фактор / опечатка).
    /// Обнаруживается с помощью Conditional Breakpoint: (month == 6) или (balance < previousBalance).
    /// </summary>
    public static decimal CalculateDepositGrowthBuggy(decimal principal, double annualRate, int months)
    {
        decimal balance = principal;
        decimal monthlyRate = (decimal)(annualRate / 12.0 / 100.0);

        for (int month = 1; month <= months; month++)
        {
            if (month == 6)
            {
                // ЛОГИЧЕСКАЯ ОШИБКА: разработчик случайно вычел комиссию вместо начисления процента
                balance -= balance * monthlyRate;
            }
            else
            {
                balance += balance * monthlyRate;
            }
        }

        return Math.Round(balance, 2);
    }

    /// <summary>
    /// Исправленный расчет сложного процента депозита
    /// </summary>
    public static decimal CalculateDepositGrowthFixed(decimal principal, double annualRate, int months)
    {
        if (principal <= 0)
            throw new ArgumentException("Сумма вклада должна быть больше нуля.", nameof(principal));

        if (annualRate < 0)
            throw new ArgumentException("Ставка по вкладу не может быть отрицательной.", nameof(annualRate));

        if (months <= 0)
            return principal;

        decimal balance = principal;
        decimal monthlyRate = (decimal)(annualRate / 12.0 / 100.0);

        for (int month = 1; month <= months; month++)
        {
            balance += balance * monthlyRate;
        }

        return Math.Round(balance, 2);
    }

    // =========================================================================
    // ОШИБКА 6: ГЛУБОКАЯ ЦЕПОЧКА ВЫЗОВОВ И NULLREFERENCE (АНАЛИЗ CALL STACK)
    // =========================================================================

    /// <summary>
    /// Метод верхнего уровня для генерации аудиторского отчета.
    /// Демонстрирует глубокий стек вызовов:
    /// GenerateAuditReport -> BuildAccountSummary -> ExtractAccountMetadata
    /// </summary>
    public static string GenerateAuditReportBuggy(AccountRepository repository, string accountId)
    {
        return BuildAccountSummaryBuggy(repository, accountId);
    }

    private static string BuildAccountSummaryBuggy(AccountRepository repository, string accountId)
    {
        return ExtractAccountMetadataBuggy(repository, accountId);
    }

    private static string ExtractAccountMetadataBuggy(AccountRepository repository, string accountId)
    {
        var account = repository.GetAccount(accountId);
        // ОШИБКА ВРЕМЕНИ ВЫПОЛНЕНИЯ: Если счет не найден, account == null,
        // обращение к свойству account.Status вызывает NullReferenceException!
        return $"Счет: {account!.AccountId}, Статус: {account.Status.ToString().ToUpperInvariant()}";
    }

    /// <summary>
    /// Исправленная цепочка формирования аудиторского отчета с валидацией null
    /// </summary>
    public static string GenerateAuditReportFixed(AccountRepository repository, string accountId)
    {
        if (repository == null)
            throw new ArgumentNullException(nameof(repository));

        if (string.IsNullOrWhiteSpace(accountId))
            throw new ArgumentException("Идентификатор счёта не может быть пустым.", nameof(accountId));

        var account = repository.GetAccount(accountId);
        if (account == null)
            return $"[АУДИТ] Счет '{accountId}' не найден в реестре банка.";

        return $"[АУДИТ] Счет: {account.AccountId}, Баланс: {account.Balance:N2} KZT, Статус: {account.Status}";
    }
}

