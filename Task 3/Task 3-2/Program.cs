using System.Globalization;

namespace Task_3_2;

/// <summary>Среднее арифметическое скоростей. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Выводит среднюю скорость или причину отсутствия результата.</summary>
    static void Main()
    {
        Console.WriteLine("Вводите скорости в км/ч. Для завершения введите отрицательное число.");
        try
        {
            double? averageSpeed = GetAverageSpeed();
            if (averageSpeed.HasValue)
            {
                Console.WriteLine($"Средняя скорость = {averageSpeed.Value:G12} км/ч");
            }
            else
            {
                Console.WriteLine("Нет данных для вычисления средней скорости.");
            }
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Ошибка: {error.Message}");
        }
    }

    /// <summary>Запрашивает скорости до первого отрицательного значения.</summary>
    /// <returns>Среднее неотрицательных скоростей или null при отсутствии данных.</returns>
    static double? GetAverageSpeed()
    {
        long speedCount = 0;
        double averageSpeed = 0;
        do
        {
            double speed = GetSpeed();
            if (speed < 0)
            {
                break;
            }

            speedCount++;
            // Обновляем среднее без накопления потенциально большой суммы.
            averageSpeed += (speed - averageSpeed) / speedCount;
        } while (true);

        return speedCount == 0 ? null : averageSpeed;
    }

    /// <summary>Проверяет ввод очередного измерения.</summary>
    /// <returns>Скорость в км/ч или отрицательный сигнал завершения.</returns>
    static double GetSpeed()
    {
        Console.Write("Скорость в км/ч: ");
        string? input = Console.ReadLine()?.Replace(',', '.');
        if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double speed)
            || !double.IsFinite(speed))
        {
            throw new FormatException("Введите конечное вещественное число.");
        }

        return speed;
    }
}
