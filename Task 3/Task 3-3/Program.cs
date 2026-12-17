namespace Task_3_3;

/// <summary>Подсчёт чисел, кратных трём. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Получает верхнюю границу и выводит количество кратных трём.</summary>
    static void Main()
    {
        try
        {
            int upperBound = GetUpperBound();
            int multipleCount = CountMultiplesOfThree(upperBound);
            Console.WriteLine($"Количество чисел от 1 до {upperBound}, кратных 3: {multipleCount}");
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Ошибка: {error.Message}");
        }
    }

    /// <summary>Проверяет, что введена натуральная верхняя граница.</summary>
    /// <returns>Положительное целое число.</returns>
    static int GetUpperBound()
    {
        Console.Write("Введите натуральное число n: ");
        if (!int.TryParse(Console.ReadLine(), out int upperBound) || upperBound < 1)
        {
            throw new FormatException("Введите целое число от 1 до 2147483647.");
        }

        return upperBound;
    }

    /// <summary>Перебирает положительные кратные трём с шагом три.</summary>
    /// <param name="upperBound">Верхняя граница включительно.</param>
    /// <returns>Количество кратных трём на заданном отрезке.</returns>
    static int CountMultiplesOfThree(int upperBound)
    {
        int multipleCount = 0;
        for (long multiple = 3; multiple <= upperBound; multiple += 3)
        {
            multipleCount++;
        }

        return multipleCount;
    }
}
