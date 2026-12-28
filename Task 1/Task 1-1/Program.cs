namespace Task_1_1;

/// <summary>Вычисление функции. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        const double a = 1;
        const double b = 2;
        const double c = 3;

        double x = GetNumber("Введите x = ");
        double y = GetResult(a, b, c, x);
        Console.WriteLine($"x = {x}; y = {y}");
    }

    /// <summary>Получает вещественное число.</summary>
    /// <param name="message">Приглашение к вводу.</param>
    /// <returns>Введённое число.</returns>
    static double GetNumber(string message = "")
    {
        Console.Write(message);
        string input = Console.ReadLine()!;
        return double.Parse(input);
    }

    /// <summary>Вычисляет функцию по заданной формуле.</summary>
    /// <param name="a">Коэффициент при кубическом корне.</param>
    /// <param name="b">Коэффициент при квадрате синуса.</param>
    /// <param name="c">Коэффициент при модуле.</param>
    /// <param name="x">Аргумент функции в радианах.</param>
    /// <returns>Значение функции.</returns>
    static double GetResult(double a, double b, double c, double x)
    {
        double sine = Math.Sin(x);
        return 3.0 / 2.0 * a * Math.Cbrt(Math.Abs(x * x * x))
            + b * sine * sine
            + c * Math.Abs(x * x - 3);
    }
}
