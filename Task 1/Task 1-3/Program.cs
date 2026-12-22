namespace Task_1_3;

/// <summary>Расчёт силы трения скольжения. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        double mass = GetNumber("Введите массу бруска в кг: ");
        double frictionCoefficient = GetNumber("Введите коэффициент трения: ");
        double frictionForce = GetFrictionForce(mass, frictionCoefficient);
        Console.WriteLine($"Масса бруска: {mass} кг. Коэффициент трения: {frictionCoefficient}.");
        Console.WriteLine($"Сила трения скольжения: {frictionForce} Н");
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

    /// <summary>Вычисляет силу трения скольжения на горизонтальной поверхности.</summary>
    /// <param name="mass">Масса бруска в килограммах.</param>
    /// <param name="frictionCoefficient">Коэффициент трения скольжения.</param>
    /// <returns>Сила трения скольжения в ньютонах.</returns>
    static double GetFrictionForce(double mass, double frictionCoefficient)
    {
        const double gravity = 9.81;
        return frictionCoefficient * mass * gravity;
    }
}
