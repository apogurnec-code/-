using System.Globalization;

namespace Task_1_1;

/// <summary>Вычисление функции. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Вводит данные и выводит результат расчёта.</summary>
    static void Main()
    {
        try
        {
            const double rootCoefficient = 1;
            const double sineCoefficient = 2;
            const double modulusCoefficient = 3;

            double argument = GetNumber("Введите x = ");
            double functionValue = GetResult(rootCoefficient, sineCoefficient, modulusCoefficient, argument);
            Console.WriteLine($"x = {argument}; y = {functionValue}");
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Ошибка: {error.Message}");
        }
    }

    /// <summary>Читает вещественное число с клавиатуры.</summary>
    /// <param name="message">Приглашение к вводу.</param>
    /// <returns>Число, введённое пользователем.</returns>
    /// <exception cref="FormatException">Нет данных или введено некорректное число.</exception>
    static double GetNumber(string message)
    {
        Console.Write(message);
        string? input = Console.ReadLine()?.Replace(',', '.');
        if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
            || !double.IsFinite(number))
        {
            throw new FormatException("Введите конечное вещественное число.");
        }

        return number;
    }

    /// <summary>Вычисление функции.</summary>
    /// <param name="rootCoefficient">Коэффициент первого слагаемого.</param>
    /// <param name="sineCoefficient">Коэффициент при квадрате синуса.</param>
    /// <param name="modulusCoefficient">Коэффициент при модуле разности.</param>
    /// <param name="argument">Аргумент в радианах.</param>
    /// <returns>Значение функции.</returns>
    static double GetResult(double rootCoefficient, double sineCoefficient,
                            double modulusCoefficient, double argument)
    {
        return 3.0 / 2.0 * rootCoefficient * Math.Cbrt(Math.Abs(argument * argument * argument))
            + sineCoefficient * Math.Pow(Math.Sin(argument), 2)
            + modulusCoefficient * Math.Abs(argument * argument - 3);
    }
}
