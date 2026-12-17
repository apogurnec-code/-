using System.Globalization;

namespace Task_1_1;

/// <summary>Вычисление функции. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Вводит данные и выводит результат расчёта.</summary>
    static void Main()
    {
        const double a = 1;
        const double b = 2;
        const double c = 3;

        double x = GetNumber("Введите x = ");
        double y = GetResult(a, b, c, x);
        Console.WriteLine($"x = {x}; y = {y}");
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

    /// <summary>Вычисление функции.</summary>
    /// <param name="a">Коэффициент первого слагаемого.</param>
    /// <param name="b">Коэффициент при квадрате синуса.</param>
    /// <param name="c">Коэффициент при модуле разности.</param>
    /// <param name="x">Аргумент в радианах.</param>
    /// <returns>Значение функции y.</returns>
    static double GetResult(double a, double b, double c, double x)
    {
        return 1.5 * a * Math.Cbrt(Math.Abs(x * x * x))
            + b * Math.Pow(Math.Sin(x), 2)
            + c * Math.Abs(x * x - 3);
    }
}
