namespace Task_3_1;

/// <summary>Таблица значений функции. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Коэффициент формулы, используемый также при проверке знаменателя.</summary>
    const double a = 1;

    /// <summary>Коды завершения программы.</summary>
    enum ErrorCode
    {
        /// <summary>Успешное завершение.</summary>
        None = 0,

        /// <summary>Не удалось получить конечное вещественное число.</summary>
        ConvertToDouble = 1,

        /// <summary>Неверные границы отрезка.</summary>
        InvalidRange = 2,

        /// <summary>Недопустимый шаг.</summary>
        InvalidStep = 3
    }

    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        const double tolerance = 1e-15;
        double left = GetDouble("Введите левую границу: ");
        double right = GetDouble("Введите правую границу: ");
        CheckRange(left, right);
        double step = GetPositiveNumber("Введите шаг: ");
        Iterate(left, right, step, tolerance);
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

    /// <summary>Проверяет порядок границ.</summary>
    /// <param name="left">Левая граница.</param>
    /// <param name="right">Правая граница.</param>
    static void CheckRange(double left, double right)
    {
        if (left >= right)
        {
            Console.WriteLine("Ошибка: левая граница должна быть меньше правой.");
            Environment.Exit((int)ErrorCode.InvalidRange);
        }
    }

    /// <summary>Вводит положительное число.</summary>
    /// <param name="message">Приглашение к вводу.</param>
    /// <returns>Положительное число.</returns>
    static double GetPositiveNumber(string message)
    {
        double number = GetDouble(message);
        if (number <= 0)
        {
            Console.WriteLine("Ошибка: шаг должен быть положительным.");
            Environment.Exit((int)ErrorCode.InvalidStep);
        }

        return number;
    }

    /// <summary>Выводит таблицу значений с заданным шагом.</summary>
    /// <param name="left">Левая граница.</param>
    /// <param name="right">Правая граница.</param>
    /// <param name="step">Положительный шаг аргумента.</param>
    /// <param name="tolerance">Допуск при проверке границы и знаменателя.</param>
    static void Iterate(double left, double right, double step, double tolerance)
    {
        Console.WriteLine("Таблица значений функции");
        Console.WriteLine($"{"x",24} {"y",24}");
        double boundaryTolerance = Math.Min(tolerance * Math.Abs(right), step / 2);
        int index = 0;
        double x = left;
        while (x <= right)
        {
            if (IsExist(x, tolerance))
            {
                double y = GetResult(x);
                Console.WriteLine($"{x,24} {y,24}");
            }
            else
            {
                Console.WriteLine($"{x,24} {"Нет значения",24}");
            }

            if (Math.Abs(x - right) <= boundaryTolerance)
            {
                return;
            }

            // Отсчёт от левой границы уменьшает накопление ошибок округления.
            index++;
            double next = left + index * step;
            if (next <= x)
            {
                Console.WriteLine("Ошибка: шаг слишком мал для изменения аргумента.");
                Environment.Exit((int)ErrorCode.InvalidStep);
            }

            // При шаге 0,1 третья точка может оказаться чуть выше 0,3.
            if (Math.Abs(next - right) <= boundaryTolerance)
            {
                next = right;
            }

            x = next;
        }
    }

    /// <summary>Проверяет, определена ли функция в точке.</summary>
    /// <param name="x">Аргумент функции.</param>
    /// <param name="tolerance">Допуск при сравнении знаменателя с нулём.</param>
    /// <returns>Истина, если знаменатель отличен от нуля с заданной точностью.</returns>
    static bool IsExist(double x, double tolerance)
    {
        return Math.Abs(x * x - a) > tolerance;
    }

    /// <summary>Вычисляет функцию варианта 22.</summary>
    /// <param name="x">Допустимый аргумент в радианах.</param>
    /// <returns>Значение функции.</returns>
    static double GetResult(double x)
    {
        const double b = 2;
        const double c = 3;
        // Для квадрата синуса достаточно одного вызова Math.Sin и умножения результата на себя.
        double sine = Math.Sin(x);
        return 3.0 / 2.0 * a * Math.Cbrt(Math.Abs(x * x * x))
            + b * sine * sine
            + c * Math.Abs(x * x - 3) / (x * x - a);
    }
}
