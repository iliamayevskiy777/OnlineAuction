namespace OnlineAuction.Api.Services;

/// <summary>
/// Варіант 18 — Клас для роботи з масивами відповідно до Додатку А (ЛР5).
/// </summary>
public static class ArrayUtils
{
    /// <summary>Знаходить максимальний елемент у масиві.</summary>
    public static int FindMax(int[]? array)
    {
        if (array is null || array.Length == 0)
            throw new ArgumentException("Масив не може бути порожнім або null.", nameof(array));

        var max = array[0];
        for (var i = 1; i < array.Length; i++)
        {
            if (array[i] > max)
                max = array[i];
        }
        return max;
    }

    /// <summary>Знаходить мінімальний елемент у масиві.</summary>
    public static int FindMin(int[]? array)
    {
        if (array is null || array.Length == 0)
            throw new ArgumentException("Масив не може бути порожнім або null.", nameof(array));

        var min = array[0];
        for (var i = 1; i < array.Length; i++)
        {
            if (array[i] < min)
                min = array[i];
        }
        return min;
    }

    /// <summary>Обчислює середнє арифметичне значення елементів масиву.</summary>
    public static double GetAverage(int[]? array)
    {
        if (array is null || array.Length == 0)
            throw new ArgumentException("Масив не може бути порожнім або null.", nameof(array));

        long sum = 0;
        foreach (var val in array)
            sum += val;

        return (double)sum / array.Length;
    }

    /// <summary>Фільтрує масив, повертаючи лише додатні елементи (> 0).</summary>
    public static int[] FilterPositive(int[]? array)
    {
        if (array is null)
            throw new ArgumentNullException(nameof(array), "Масив не може бути null.");

        return array.Where(x => x > 0).ToArray();
    }

    /// <summary>Формує підсумковий текстовий опис масиву.</summary>
    public static string FormatSummary(int[]? array)
    {
        if (array is null || array.Length == 0)
            throw new ArgumentException("Масив не може бути порожнім або null.", nameof(array));

        var min = FindMin(array);
        var max = FindMax(array);
        var avg = GetAverage(array);

        return string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"Array Summary: Count={array.Length}, Min={min}, Max={max}, Avg={avg:F2}");
    }

    /// <summary>Перевертає копію масиву в зворотному порядку.</summary>
    public static int[] ReverseCopy(int[]? array)
    {
        if (array is null)
            throw new ArgumentNullException(nameof(array), "Масив не може бути null.");

        var copy = (int[])array.Clone();
        Array.Reverse(copy);
        return copy;
    }
}
