namespace Task_3_3;

/// <summary>Подсчёт чисел, кратных трём. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Коды завершения программы.</summary>
    enum ErrorCode
    {
        /// <summary>Успешное завершение.</summary>
        None = 0,

        /// <summary>Не удалось получить целое число.</summary>
        ConvertToInt = 1,

        /// <summary>Введено неположительное число.</summary>
        NonPositiveNumber = 2
    }

    /// <summary>Точка входа в программу.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    static void Main(string[] args)
    {
        int upperBound = GetPositiveInt($"Введите целое число от 1 до {int.MaxValue}: ");
        int count = CountMultiplesOfThree(upperBound);
        Console.WriteLine($"Количество чисел, кратных трём, от 1 до {upperBound}: {count}");
    }

    /// <summary>Вводит целое число.</summary>
    /// <param name="message">Приглашение к вводу.</param>
    /// <returns>Введённое целое число.</returns>
    static int GetInt(string message)
    {
        Console.Write(message);
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Ошибка: требуется целое число типа int.");
            Environment.Exit((int)ErrorCode.ConvertToInt);
        }

        return number;
    }

    /// <summary>Проверяет положительность введённого числа.</summary>
    /// <param name="message">Приглашение к вводу.</param>
    /// <returns>Положительное целое число.</returns>
    static int GetPositiveInt(string message)
    {
        int number = GetInt(message);
        if (number <= 0)
        {
            Console.WriteLine("Ошибка: верхняя граница должна быть положительной.");
            Environment.Exit((int)ErrorCode.NonPositiveNumber);
        }

        return number;
    }

    /// <summary>Подсчитывает кратные трём числа от единицы до верхней границы включительно.</summary>
    /// <param name="upperBound">Положительная верхняя граница диапазона.</param>
    /// <returns>Количество чисел, кратных трём.</returns>
    static int CountMultiplesOfThree(int upperBound)
    {
        int count = 0;
        for (int index = 0; index < upperBound; index++)
        {
            int number = index + 1;
            if (number % 3 == 0)
            {
                count++;
            }
        }

        return count;
    }
}
