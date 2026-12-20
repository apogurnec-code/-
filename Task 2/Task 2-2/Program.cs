using System.Globalization;

namespace Task_2_2;

/// <summary>Пересечение двух отрезков. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Считывает отрезки и сообщает, имеют ли они общие точки.</summary>
    static void Main()
    {
        try
        {
            var firstSegment = GetSegment("первого");
            var secondSegment = GetSegment("второго");
            if (Intersect(firstSegment, secondSegment))
            {
                Console.WriteLine("Отрезки пересекаются.");
            }
            else
            {
                Console.WriteLine("Отрезки не пересекаются.");
            }
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Ошибка: {error.Message}");
        }
    }

    /// <summary>Считывает концы отрезка и упорядочивает их слева направо.</summary>
    /// <param name="ordinal">Номер отрезка словами в родительном падеже.</param>
    /// <returns>Левая и правая границы отрезка.</returns>
    static (double left, double right) GetSegment(string ordinal)
    {
        double firstEndpoint = GetDouble($"Введите начало {ordinal} отрезка: ");
        double secondEndpoint = GetDouble($"Введите конец {ordinal} отрезка: ");
        return (Math.Min(firstEndpoint, secondEndpoint), Math.Max(firstEndpoint, secondEndpoint));
    }

    /// <summary>Проверяет пересечение замкнутых отрезков, включая касание.</summary>
    /// <param name="firstSegment">Границы первого отрезка.</param>
    /// <param name="secondSegment">Границы второго отрезка.</param>
    /// <returns>Истина, если у отрезков есть хотя бы одна общая точка.</returns>
    static bool Intersect((double left, double right) firstSegment,
                          (double left, double right) secondSegment)
    {
        return firstSegment.left <= secondSegment.right && secondSegment.left <= firstSegment.right;
    }

    /// <summary>Считывает конечное вещественное число с точкой или запятой.</summary>
    /// <param name="prompt">Подсказка для пользователя.</param>
    /// <returns>Введённое число.</returns>
    /// <exception cref="FormatException">Строка не задаёт конечное число.</exception>
    static double GetDouble(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Replace(',', '.');
        if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
            || !double.IsFinite(number))
        {
            throw new FormatException("Введите конечное вещественное число.");
        }

        return number;
    }
}
