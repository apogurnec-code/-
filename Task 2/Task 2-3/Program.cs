using System.Globalization;

namespace Task_2_3;

/// <summary>Вычисление функции с проверкой области определения. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Проверяет область определения и выводит значение функции.</summary>
    static void Main()
    {
        try
        {
            const double denominatorTolerance = 1e-12;
            double argument = GetDouble("Введите аргумент x: ");
            if (argument < 1)
            {
                Console.WriteLine("Ошибка: при x < 1 подкоренное выражение отрицательно.");
            }
            else if (Math.Abs(argument - 3) < denominatorTolerance)
            {
                Console.WriteLine("Ошибка: деление на ноль или слишком малый знаменатель.");
            }
            else
            {
                double functionValue = GetFunctionValue(argument);
                Console.WriteLine($"Значение функции y = {functionValue:G15}");
            }
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Ошибка: {error.Message}");
        }
    }

    /// <summary>Вычисляет функцию для допустимого аргумента.</summary>
    /// <param name="argument">Число не меньше единицы, отличное от трёх.</param>
    /// <returns>Частное от деления квадратного корня на разность аргумента и трёх.</returns>
    static double GetFunctionValue(double argument)
    {
        double numerator = Math.Sqrt(argument - 1);
        // Положительный ноль при нижней границе области определения.
        return numerator > 0 ? numerator / (argument - 3) : 0;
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
