using System.Globalization;

namespace Task_2_1;

/// <summary>Длина дуги и площадь сектора. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Виды расчётов для окружности.</summary>
    enum CalculationType
    {
        /// <summary>Операция не выбрана.</summary>
        None = 0,

        /// <summary>Вычисление длины дуги.</summary>
        ArcLength = 1,

        /// <summary>Вычисление площади сектора.</summary>
        SectorArea = 2
    }

    /// <summary>Проверяет параметры и выполняет выбранный расчёт.</summary>
    static void Main()
    {
        try
        {
            CalculationType calculation = GetCalculationType();
            double radius = GetRadius();
            double angleDegrees = GetAngleDegrees();
            double angleRadians = ConvertToRadians(angleDegrees);

            switch (calculation)
            {
                case CalculationType.ArcLength:
                    PrintResult("Длина дуги", GetArcLength(radius, angleRadians));
                    break;
                case CalculationType.SectorArea:
                    PrintResult("Площадь сектора", GetSectorArea(radius, angleRadians));
                    break;
                default:
                    Console.WriteLine("Ошибка: операция не выбрана.");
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
        const int arcChoice = (int)CalculationType.ArcLength;
        const int sectorChoice = (int)CalculationType.SectorArea;
        Console.Write($"{arcChoice} — длина дуги, {sectorChoice} — площадь сектора. Введите номер: ");
        if (!int.TryParse(Console.ReadLine(), out int choice)
            || choice is not (arcChoice or sectorChoice))
        {
            throw new FormatException($"Выберите {arcChoice} или {sectorChoice}.");
        }

        return (CalculationType)choice;
    }

    /// <summary>Вводит и проверяет радиус окружности.</summary>
    /// <returns>Положительный радиус.</returns>
    /// <exception cref="FormatException">Радиус некорректен.</exception>
    static double GetRadius()
    {
        double radius = GetDouble("Введите радиус окружности: ");
        if (radius <= 0)
        {
            throw new FormatException("радиус должен быть положительным.");
        }

        return radius;
    }

    /// <summary>Вводит центральный угол в пределах одного оборота.</summary>
    /// <returns>Угол в градусах.</returns>
    /// <exception cref="FormatException">Угол некорректен.</exception>
    static double GetAngleDegrees()
    {
        const double fullTurnDegrees = 360;
        double angleDegrees = GetDouble("Введите центральный угол в градусах: ");
        if (angleDegrees < 0 || angleDegrees > fullTurnDegrees)
        {
            throw new FormatException($"допустим угол от 0 до {fullTurnDegrees} градусов.");
        }

        return angleDegrees;
    }

    /// <summary>Переводит градусную меру угла в радианную.</summary>
    /// <param name="angleDegrees">Угол в градусах.</param>
    /// <returns>Угол в радианах.</returns>
    static double ConvertToRadians(double angleDegrees)
    {
        const double halfTurnDegrees = 180;
        return angleDegrees * Math.PI / halfTurnDegrees;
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
