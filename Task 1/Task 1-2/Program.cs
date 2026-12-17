using System.Globalization;

namespace Task_1_2;

/// <summary>Перевод скорости из км/ч в м/с. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Вводит данные и выводит результат расчёта.</summary>
    static void Main()
    {
        double speed = GetNumber("Введите скорость в км/ч = ");
        double result = GetResult(speed);
        Console.WriteLine($"{speed} км/ч = {result} м/с");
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

    /// <summary>Перевод скорости из км/ч в м/с.</summary>
    /// <param name="speed">Скорость в километрах в час.</param>
    /// <returns>Скорость в метрах в секунду.</returns>
    static double GetResult(double speed)
    {
        return speed / 3.6;
    }
}
