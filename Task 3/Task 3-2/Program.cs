namespace Task_3_2;

/// <summary>Среднее арифметическое скоростей. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Коды завершения программы.</summary>
    enum ErrorCode
    {
        /// <summary>Успешное завершение.</summary>
        None = 0,

        /// <summary>Не удалось получить конечное вещественное число.</summary>
        ConvertToDouble = 1
    }

    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        Console.WriteLine("Для завершения ввода укажите отрицательную скорость.");
        double sum = 0;
        int count = 0;
        double speed = 0;
        do
        {
            speed = GetDouble("Введите скорость в км/ч: ");
            if (speed >= 0)
            {
                sum += speed;
                count++;
            }
        }
        while (speed >= 0);

        if (count > 0)
        {
            double averageSpeed = GetAverageSpeed(sum, count);
            Console.WriteLine($"Средняя скорость: {averageSpeed} км/ч");
        }
        else
        {
            Console.WriteLine("Нет данных для вычисления средней скорости.");
        }
    }

    /// <summary>Читает вещественное число и проверяет результат преобразования.</summary>
    /// <param name="message">Приглашение к вводу.</param>
    /// <returns>Введённое число.</returns>
    static double GetDouble(string message)
    {
        Console.Write(message);
        if (!double.TryParse(Console.ReadLine(), out double number) || !double.IsFinite(number))
        {
            Console.WriteLine("Ошибка: требуется конечное вещественное число.");
            Environment.Exit((int)ErrorCode.ConvertToDouble);
        }

        return number;
    }

    /// <summary>Вычисляет среднее арифметическое скоростей.</summary>
    /// <param name="sum">Сумма неотрицательных скоростей.</param>
    /// <param name="count">Положительное количество измерений.</param>
    /// <returns>Средняя скорость в километрах в час.</returns>
    static double GetAverageSpeed(double sum, int count)
    {
        return sum / count;
    }
}
