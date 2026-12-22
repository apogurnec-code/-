namespace Task_2_2;

/// <summary>Проверка пересечения двух отрезков на плоскости. Вариант 22.</summary>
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
        double xA = GetDouble("Введите x точки A: ");
        double yA = GetDouble("Введите y точки A: ");
        double xB = GetDouble("Введите x точки B: ");
        double yB = GetDouble("Введите y точки B: ");

        double xC = GetDouble("Введите x точки C: ");
        double yC = GetDouble("Введите y точки C: ");
        double xD = GetDouble("Введите x точки D: ");
        double yD = GetDouble("Введите y точки D: ");

        if (AreSegmentsIntersecting(xA, yA, xB, yB, xC, yC, xD, yD))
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

    /// <summary>Проверяет пересечение проекций двух отрезков на одну ось.</summary>
    /// <param name="a">Координата точки A.</param>
    /// <param name="b">Координата точки B.</param>
    /// <param name="c">Координата точки C.</param>
    /// <param name="d">Координата точки D.</param>
    /// <returns>Истина, если проекции имеют общую точку.</returns>
    static bool AreProjectionsIntersecting(double a, double b, double c, double d)
    {
        return Math.Min(a, b) <= Math.Max(c, d) && Math.Min(c, d) <= Math.Max(a, b);
    }

    /// <summary>Определяет положение точки P относительно направленной прямой AB.</summary>
    /// <param name="xA">Абсцисса точки A.</param>
    /// <param name="yA">Ордината точки A.</param>
    /// <param name="xB">Абсцисса точки B.</param>
    /// <param name="yB">Ордината точки B.</param>
    /// <param name="xP">Абсцисса точки P.</param>
    /// <param name="yP">Ордината точки P.</param>
    /// <returns>1 слева, −1 справа, 0 на прямой или при совпадении A и B.</returns>
    static int GetSide(double xA, double yA, double xB, double yB, double xP, double yP)
    {
        const double tolerance = 1e-15;
        double firstProduct = (xB - xA) * (yP - yA);
        double secondProduct = (yB - yA) * (xP - xA);
        double crossProduct = firstProduct - secondProduct;
        double scale = Math.Max(Math.Abs(firstProduct), Math.Abs(secondProduct));
        if (Math.Abs(crossProduct) <= tolerance * scale)
        {
            return 0;
        }

        return Math.Sign(crossProduct);
    }

    /// <summary>Проверяет, есть ли у отрезков AB и CD общая точка на плоскости.</summary>
    /// <param name="xA">Абсцисса точки A.</param>
    /// <param name="yA">Ордината точки A.</param>
    /// <param name="xB">Абсцисса точки B.</param>
    /// <param name="yB">Ордината точки B.</param>
    /// <param name="xC">Абсцисса точки C.</param>
    /// <param name="yC">Ордината точки C.</param>
    /// <param name="xD">Абсцисса точки D.</param>
    /// <param name="yD">Ордината точки D.</param>
    /// <returns>Истина при пересечении, касании или наложении отрезков.</returns>
    static bool AreSegmentsIntersecting(double xA, double yA, double xB, double yB,
        double xC, double yC, double xD, double yD)
    {
        if (!AreProjectionsIntersecting(xA, xB, xC, xD)
            || !AreProjectionsIntersecting(yA, yB, yC, yD))
        {
            return false;
        }

        int sideC = GetSide(xA, yA, xB, yB, xC, yC);
        int sideD = GetSide(xA, yA, xB, yB, xD, yD);
        int sideA = GetSide(xC, yC, xD, yD, xA, yA);
        int sideB = GetSide(xC, yC, xD, yD, xB, yB);

        // Концы каждого отрезка должны лежать по разные стороны другой прямой или на ней.
        return sideC * sideD <= 0 && sideA * sideB <= 0;
    }
}
