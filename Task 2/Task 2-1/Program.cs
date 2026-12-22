namespace Task_2_1;

/// <summary>Длина дуги или площадь сектора. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Вид расчёта.</summary>
    enum CalculationType
    {
        /// <summary>Операция не выбрана.</summary>
        None = 0,

        /// <summary>Длина дуги.</summary>
        ArcLength = 1,

        /// <summary>Площадь сектора.</summary>
        SectorArea = 2
    }

    /// <summary>Коды завершения программы.</summary>
    enum ErrorCode
    {
        /// <summary>Успешное завершение.</summary>
        None = 0,

        /// <summary>Не удалось получить конечное вещественное число.</summary>
        ConvertToDouble = 1,

        /// <summary>Недопустимый вид расчёта.</summary>
        InvalidCalculation = 2,

        /// <summary>Неположительный радиус.</summary>
        InvalidRadius = 3,

        /// <summary>Угол вне допустимого диапазона.</summary>
        InvalidAngle = 4
    }

    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        CalculationType calculation = GetCalculationType();
        double radius = GetRadius();
        double angleDegrees = GetAngleDegrees();
        double angleRadians = ConvertToRadians(angleDegrees);

        switch (calculation)
        {
            case CalculationType.ArcLength:
                double arcLength = GetArcLength(radius, angleRadians);
                Console.WriteLine($"Длина дуги: {arcLength}");
                break;
            case CalculationType.SectorArea:
                double sectorArea = GetSectorArea(radius, angleRadians);
                Console.WriteLine($"Площадь сектора: {sectorArea}");
                break;
            default:
                Console.WriteLine("Ошибка: такая операция не предусмотрена.");
                Environment.Exit((int)ErrorCode.InvalidCalculation);
                break;
        }
    }

    /// <summary>Предлагает выбрать операцию по номеру или имени.</summary>
    /// <returns>Выбранное значение перечисления.</returns>
    static CalculationType GetCalculationType()
    {
        Console.WriteLine($"{(int)CalculationType.ArcLength} — длина дуги ({CalculationType.ArcLength})");
        Console.WriteLine($"{(int)CalculationType.SectorArea} — площадь сектора ({CalculationType.SectorArea})");
        Console.Write("Введите номер или имя операции: ");
        if (!Enum.TryParse(Console.ReadLine(), ignoreCase: true, out CalculationType calculation))
        {
            Console.WriteLine("Ошибка: не удалось распознать операцию.");
            Environment.Exit((int)ErrorCode.InvalidCalculation);
        }

        return calculation;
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

    /// <summary>Проверяет радиус окружности.</summary>
    /// <returns>Положительный радиус.</returns>
    static double GetRadius()
    {
        double radius = GetDouble("Введите радиус окружности: ");
        if (radius <= 0)
        {
            Console.WriteLine("Ошибка: радиус должен быть положительным.");
            Environment.Exit((int)ErrorCode.InvalidRadius);
        }

        return radius;
    }

    /// <summary>Проверяет центральный угол.</summary>
    /// <returns>Угол в градусах.</returns>
    static double GetAngleDegrees()
    {
        double angleDegrees = GetDouble("Введите угол в градусах: ");
        if (angleDegrees <= 0 || angleDegrees > 360)
        {
            Console.WriteLine("Ошибка: угол должен быть больше 0° и не больше 360°.");
            Environment.Exit((int)ErrorCode.InvalidAngle);
        }

        return angleDegrees;
    }

    /// <summary>Переводит градусы в радианы.</summary>
    /// <param name="angleDegrees">Угол в градусах.</param>
    /// <returns>Угол в радианах.</returns>
    static double ConvertToRadians(double angleDegrees)
    {
        return angleDegrees * Math.PI / 180;
    }

    /// <summary>Вычисляет длину дуги.</summary>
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
}
