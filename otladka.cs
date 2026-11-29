// =========================================================================
// ЛАБОРАТОРНАЯ РАБОТА №7: ФРАГМЕНТ ИЗ ЗАДАНИЯ ПРЕПОДАВАТЕЛЯ
// =========================================================================
// Этот код встроен в проект FreedomBank.ManualTester (файл Program.cs),
// чтобы его можно было запускать и отлаживать по клавише F5 в VS Code.
//
// Исходный код с 4 ошибками:
// 1) i = 1 пропускает data[0]
// 2) i <= data.Length вызывает IndexOutOfRangeException при i = 3
// 3) sum / data.Length целочисленное деление int/int
// 4) нет проверки на пустой массив
// =========================================================================

public static class Otladka
{
    // Исходный метод с ошибками (для отладки)
    public static double Average(int[] data)
    {
        int sum = 0;
        for (int i = 1; i <= data.Length; i++)
            sum += data[i]; // <--- Поставьте точку останова (F9) здесь!
        return sum / data.Length;
    }

    // Исправленный метод после отладки
    public static double AverageFixed(int[]? data)
    {
        if (data == null || data.Length == 0)
            return 0.0;

        double sum = 0;
        for (int i = 0; i < data.Length; i++)
            sum += data[i];
        return sum / data.Length;
    }
}
