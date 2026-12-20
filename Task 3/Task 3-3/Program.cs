namespace Task_3_3;

/// <summary>Подсчёт чисел, кратных трём. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Получает верхнюю границу и выводит количество кратных трём.</summary>
    static void Main()
    {
        int? upperBound = GetUpperBound();
        if (upperBound.HasValue)
        {
            int multipleCount = CountMultiplesOfThree(upperBound.Value);
            Console.WriteLine($"Количество чисел от 1 до {upperBound}, кратных 3: {multipleCount}");
        }
    }

    /// <summary>Повторяет запрос, пока не введена натуральная граница или не завершён ввод.</summary>
    /// <returns>Положительное число либо null при завершении ввода.</returns>
    static int? GetUpperBound()
    {
        for (int attempt = 1; ; attempt++)
        {
            Console.Write($"Попытка {attempt}. Введите натуральное число n: ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            if (int.TryParse(input, out int upperBound) && upperBound > 0)
            {
                return upperBound;
            }

            Console.WriteLine($"Ошибка: введите целое число от 1 до {int.MaxValue}.");
        }
    }

    /// <summary>В каждом полном блоке из трёх последовательных чисел есть одно кратное трём.</summary>
    /// <param name="upperBound">Верхняя граница включительно.</param>
    /// <returns>Количество кратных трём от единицы до верхней границы.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Граница меньше единицы.</exception>
    static int CountMultiplesOfThree(int upperBound)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(upperBound);
        return upperBound / 3;
    }
}
