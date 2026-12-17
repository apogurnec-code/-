using System.Globalization;

namespace Task_1_3;

/// <summary>Расчёт силы трения скольжения. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Вводит данные и выводит результат расчёта.</summary>
    static void Main()
    {
        double mass = GetNumber("Введите массу бруска в кг = ");
        double mu = GetNumber("Введите коэффициент трения = ");
        double force = GetResult(mass, mu);
        Console.WriteLine($"Сила трения скольжения = {force:G12} Н");
    }

    /// <summary>Читает вещественное число с клавиатуры.</summary>
    /// <param name="message">Приглашение к вводу.</param>
    /// <returns>Число, введённое пользователем.</returns>
    static double GetNumber(string message)
    {
        Console.Write(message);
        string input = Console.ReadLine() ?? throw new EndOfStreamException();
        return double.Parse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture);
    }

    /// <summary>Расчёт силы трения скольжения.</summary>
    /// <param name="mass">Масса бруска в килограммах.</param>
    /// <param name="mu">Коэффициент трения скольжения.</param>
    /// <returns>Модуль силы трения в ньютонах.</returns>
    static double GetResult(double mass, double mu)
    {
        const double g = 9.81;
        return mu * mass * g;
    }
}
