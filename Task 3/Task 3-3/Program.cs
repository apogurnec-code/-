namespace Task_3_3;

/// <summary>Подсчёт чисел, кратных трём. Вариант 22.</summary>
internal static class Program
{
    /// <summary>Коды завершения программы.</summary>
    enum ErrorCode
    {
        /// <summary>Успешное завершение.</summary>
        None = 0,

        /// <summary>Поток ввода закрыт до получения числа.</summary>
        EndOfInput = 1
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
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine("Ввод завершён.");
                Environment.Exit((int)ErrorCode.EndOfInput);
            }

            if (int.TryParse(input, out int number))
            {
                return number;
            }

            Console.WriteLine("Ошибка: требуется целое число типа int.");
        }
    }

    /// <summary>Проверяет положительность введённого числа.</summary>
    /// <param name="message">Приглашение к вводу.</param>
    /// <returns>Положительное целое число.</returns>
    static int GetPositiveInt(string message)
    {
        while (true)
        {
            int number = GetInt(message);
            if (number > 0)
            {
                return number;
            }

            Console.WriteLine("Ошибка: верхняя граница должна быть положительной.");
        }
    }

    /// <summary>Проверяет кратность числа трём.</summary>
    /// <param name="number">Проверяемое число.</param>
    /// <returns>Истина, если число делится на три без остатка.</returns>
    static bool IsMultipleOfThree(int number)
    {
        return number % 3 == 0;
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
            if (IsMultipleOfThree(number))
            {
                count++;
            }
        }

        return count;
    }
}
