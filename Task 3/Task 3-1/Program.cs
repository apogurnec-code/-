using System.Globalization;

namespace Task_3_1;

/// <summary>Таблица значений функции. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Получает границы и шаг, запускает вычисления.</summary>
    static void Main()
    {
        try
        {
            // Для сетки используем decimal: при шаге 0,1 точно попадаем в точки
            // −1 и 1, где знаменатель равен нулю. Math.Sin и Math.Cbrt принимают double.
            decimal left = GetNumber("Левая граница: ");
            decimal right = GetNumber("Правая граница: ");
            CheckRange(left, right);
            decimal step = GetPositiveNumber("Шаг: ");
            Iterate(left, right, step);
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Ошибка: {error.Message}");
        }
    }

    /// <summary>Читает десятичное число с точкой или запятой.</summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённое число.</returns>
    static decimal GetNumber(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Replace(',', '.');
        if (!decimal.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal number))
        {
            throw new FormatException("Введите число в диапазоне decimal.");
        }

        return number;
    }

    /// <summary>Проверяет порядок границ отрезка.</summary>
    /// <param name="left">Левая граница.</param>
    /// <param name="right">Правая граница.</param>
    static void CheckRange(decimal left, decimal right)
    {
        if (left >= right)
        {
            throw new FormatException("Левая граница должна быть меньше правой.");
        }
    }

    /// <summary>Читает положительный шаг таблицы.</summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Шаг больше нуля.</returns>
    static decimal GetPositiveNumber(string prompt)
    {
        decimal step = GetNumber(prompt);
        if (step <= 0)
        {
            throw new FormatException("Шаг должен быть положительным.");
        }

        return step;
    }

    /// <summary>Выводит таблицу, последовательно прибавляя шаг.</summary>
    /// <param name="left">Первая точка.</param>
    /// <param name="right">Верхняя граница.</param>
    /// <param name="step">Шаг аргумента.</param>
    static void Iterate(decimal left, decimal right, decimal step)
    {
        Console.WriteLine($"{"x",18} {"y",22}");
        decimal argument = left;
        while (argument <= right)
        {
            string result = IsExist(argument) ? GetResult(argument).ToString("G12") : "Нет значения";
            Console.WriteLine($"{argument,18:G29} {result,22}");

            if (argument == right || argument > decimal.MaxValue - step)
            {
                break;
            }

            decimal nextArgument = argument + step;
            if (nextArgument == argument)
            {
                throw new FormatException("Шаг слишком мал для заданного диапазона.");
            }

            argument = nextArgument;
        }
    }

    /// <summary>Проверяет, что знаменатель отличен от нуля.</summary>
    /// <param name="argument">Точка вычисления.</param>
    /// <returns>Истина для всех точек, кроме −1 и 1.</returns>
    static bool IsExist(decimal argument)
    {
        return argument != -1 && argument != 1;
    }

    /// <summary>Вычисляет функцию варианта 22 при допустимом аргументе.</summary>
    /// <param name="argument">Аргумент в радианах.</param>
    /// <returns>Значение функции.</returns>
    static double GetResult(decimal argument)
    {
        const double rootCoefficient = 1;
        const double sineCoefficient = 2;
        const double fractionCoefficient = 3;
        double value = (double)argument;
        // Разность квадратов сохраняет точность вблизи обеих запрещённых точек.
        double denominator = Math.Abs(value) < 2
            ? (double)(argument - 1) * (double)(argument + 1)
            : value * value - rootCoefficient;
        return 3.0 / 2.0 * rootCoefficient * Math.Cbrt(Math.Abs(value * value * value))
            + sineCoefficient * Math.Pow(Math.Sin(value), 2)
            + fractionCoefficient * Math.Abs(value * value - 3) / denominator;
    }
}
