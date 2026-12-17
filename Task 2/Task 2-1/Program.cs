using System.Globalization;

namespace Task_2_1;

/// <summary>Длина дуги и площадь сектора. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Виды расчётов для окружности.</summary>
    enum CalculationType
    {
        ArcLength = 1,
        SectorArea = 2
    }

    /// <summary>Проверяет параметры и выполняет выбранный расчёт.</summary>
    static void Main()
    {
        try
        {
            CalculationType calculation = GetCalculationType();
            double radius = GetDouble("Введите радиус окружности: ");
            if (radius <= 0)
            {
                Console.WriteLine("Ошибка: радиус должен быть положительным.");
                return;
            }

            double angleDegrees = GetDouble("Введите центральный угол в градусах: ");
            if (angleDegrees < 0 || angleDegrees > 360)
            {
                Console.WriteLine("Ошибка: допустим угол от 0 до 360 градусов.");
                return;
            }

            double angleRadians = angleDegrees * Math.PI / 180;
            switch (calculation)
            {
                case CalculationType.ArcLength:
                    PrintResult("Длина дуги", GetArcLength(radius, angleRadians));
                    break;
                case CalculationType.SectorArea:
                    PrintResult("Площадь сектора", GetSectorArea(radius, angleRadians));
                    break;
            }
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Ошибка: {error.Message}");
        }
    }

    /// <summary>Предлагает пользователю выбрать формулу.</summary>
    /// <returns>Выбранная операция.</returns>
    /// <exception cref="FormatException">Нет операции с таким номером.</exception>
    static CalculationType GetCalculationType()
    {
        Console.Write("1 — длина дуги, 2 — площадь сектора. Введите номер: ");
        if (!int.TryParse(Console.ReadLine(), out int choice) || !Enum.IsDefined(typeof(CalculationType), choice))
        {
            throw new FormatException("Выберите 1 или 2.");
        }

        return (CalculationType)choice;
    }

    /// <summary>Вычисляет длину дуги окружности.</summary>
    /// <param name="radius">Радиус окружности.</param>
    /// <param name="angleRadians">Центральный угол в радианах.</param>
    /// <returns>Длина дуги.</returns>
    static double GetArcLength(double radius, double angleRadians)
    {
        return radius * angleRadians;
    }

    /// <summary>Вычисляет площадь кругового сектора.</summary>
    /// <param name="radius">Радиус окружности.</param>
    /// <param name="angleRadians">Центральный угол в радианах.</param>
    /// <returns>Площадь сектора.</returns>
    static double GetSectorArea(double radius, double angleRadians)
    {
        return radius / 2 * GetArcLength(radius, angleRadians);
    }

    /// <summary>Выводит результат или сообщает о переполнении.</summary>
    /// <param name="label">Название величины.</param>
    /// <param name="result">Вычисленное значение.</param>
    static void PrintResult(string label, double result)
    {
        if (double.IsFinite(result))
        {
            Console.WriteLine($"{label} = {result:G15}");
        }
        else
        {
            Console.WriteLine("Ошибка: результат превышает диапазон типа double.");
        }
    }

    /// <summary>Считывает конечное вещественное число с точкой или запятой.</summary>
    /// <param name="prompt">Подсказка для пользователя.</param>
    /// <returns>Введённое число.</returns>
    /// <exception cref="FormatException">Строка не задаёт конечное число.</exception>
    static double GetDouble(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Replace(',', '.');
        if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
            || !double.IsFinite(number))
        {
            throw new FormatException("Введите конечное вещественное число.");
        }

        return number;
    }
}
