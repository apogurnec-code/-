namespace Task_2_2;

/// <summary>Проверка пересечения двух отрезков. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Коды завершения программы.</summary>
    enum ErrorCode
    {
        /// <summary>Успешное завершение.</summary>
        None = 0,

        /// <summary>Не удалось получить конечное вещественное число.</summary>
        ConvertToDouble = 1,

        /// <summary>Неверный порядок границ отрезка.</summary>
        InvalidSegment = 2
    }

    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        double a = GetDouble("Введите начало первого отрезка a = ");
        double b = GetDouble("Введите конец первого отрезка b = ");
        CheckSegment(a, b);

        double c = GetDouble("Введите начало второго отрезка c = ");
        double d = GetDouble("Введите конец второго отрезка d = ");
        CheckSegment(c, d);

        if (AreSegmentsIntersecting(a, b, c, d))
        {
            Console.WriteLine("Отрезки пересекаются.");
        }
        else
        {
            Console.WriteLine("Отрезки не пересекаются.");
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

    /// <summary>Проверяет порядок границ отрезка.</summary>
    /// <param name="left">Начало отрезка.</param>
    /// <param name="right">Конец отрезка.</param>
    static void CheckSegment(double left, double right)
    {
        if (left > right)
        {
            Console.WriteLine("Ошибка: начало отрезка не может быть больше конца.");
            Environment.Exit((int)ErrorCode.InvalidSegment);
        }
    }

    /// <summary>Проверяет, есть ли у отрезков общая точка.</summary>
    /// <param name="a">Начало первого отрезка.</param>
    /// <param name="b">Конец первого отрезка.</param>
    /// <param name="c">Начало второго отрезка.</param>
    /// <param name="d">Конец второго отрезка.</param>
    /// <returns>Истина, если отрезки пересекаются или касаются.</returns>
    static bool AreSegmentsIntersecting(double a, double b, double c, double d)
    {
        return a <= d && c <= b;
    }
}
