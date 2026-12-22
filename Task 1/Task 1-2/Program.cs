namespace Task_1_2;

/// <summary>Перевод скорости из км/ч в м/с. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        double speedKmh = GetNumber("Введите скорость в км/ч: ");
        double speedMs = ConvertKmhToMs(speedKmh);
        Console.WriteLine($"Скорость: {speedKmh} км/ч = {speedMs} м/с");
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

    /// <summary>Переводит километры в час в метры в секунду.</summary>
    /// <param name="speedKmh">Скорость в километрах в час.</param>
    /// <returns>Скорость в метрах в секунду.</returns>
    static double ConvertKmhToMs(double speedKmh)
    {
        const double kilometersPerHourPerMeterPerSecond = 3.6;
        return speedKmh / kilometersPerHourPerMeterPerSecond;
    }
}
