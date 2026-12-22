namespace Task_2_3;

/// <summary>Вычисление функции с проверкой области определения. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Коды завершения программы.</summary>
    enum ErrorCode
    {
        /// <summary>Успешное завершение.</summary>
        None = 0,

        /// <summary>Не удалось получить конечное вещественное число.</summary>
        ConvertToDouble = 1,

        /// <summary>Отрицательное подкоренное выражение.</summary>
        NegativeRadicand = 2,

        /// <summary>Нулевой знаменатель.</summary>
        ZeroDenominator = 3
    }

    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        double x = GetArgument();
        double y = GetFunctionValue(x);
        Console.WriteLine($"x = {x}; y = {y}");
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

    /// <summary>Проверяет принадлежность аргумента области определения.</summary>
    /// <returns>Допустимый аргумент.</returns>
    static double GetArgument()
    {
        const double denominatorTolerance = 1e-15;
        double x = GetDouble("Введите x = ");
        if (x < 1)
        {
            Console.WriteLine("Ошибка: подкоренное выражение отрицательно.");
            Environment.Exit((int)ErrorCode.NegativeRadicand);
        }

        if (Math.Abs(x - 3) < denominatorTolerance)
        {
            Console.WriteLine("Ошибка: знаменатель равен нулю с заданной точностью.");
            Environment.Exit((int)ErrorCode.ZeroDenominator);
        }

        return x;
    }

    /// <summary>Вычисляет значение функции.</summary>
    /// <param name="x">Аргумент из области определения.</param>
    /// <returns>Значение функции.</returns>
    static double GetFunctionValue(double x)
    {
        return Math.Sqrt(x - 1) / (x - 3);
    }
}
