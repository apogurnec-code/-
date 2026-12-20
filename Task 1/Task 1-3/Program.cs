using System.Globalization;

namespace Task_1_3;

/// <summary>Расчёт силы трения скольжения. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Вводит данные и выводит результат расчёта.</summary>
    static void Main()
    {
        try
        {
            double mass = GetNumber("Введите массу бруска в кг = ");
            double frictionCoefficient = GetNumber("Введите коэффициент трения = ");
            double force = GetResult(mass, frictionCoefficient);
            Console.WriteLine($"Сила трения скольжения = {force:G12} Н");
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

    /// <summary>Расчёт силы трения скольжения.</summary>
    /// <param name="mass">Масса бруска в килограммах.</param>
    /// <param name="frictionCoefficient">Коэффициент трения скольжения.</param>
    /// <returns>Модуль силы трения в ньютонах.</returns>
    static double GetResult(double mass, double frictionCoefficient)
    {
        const double gravityAcceleration = 9.81;
        return frictionCoefficient * mass * gravityAcceleration;
    }
}
