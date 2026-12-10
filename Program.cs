using System.Globalization;

namespace Lab6;

/// <summary>
/// Содержит меню и точку входа лабораторной работы.
/// </summary>
internal class Program
{
    /// <summary>
    /// Запускает меню выбора заданий лабораторной работы.
    /// </summary>
    private static void Main()
    {
        bool isRunning = true;

        int choice = 0;

        while (isRunning)
        {
            PrintMenu();
            choice = ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    RunTask1();
                    break;
                case 2:
                    RunTask2();
                    break;
                case 3:
                    RunTask3();
                    break;
                case 4:
                    RunTask4();
                    break;
                case 0:
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Нет такого задания.");
                    break;
            }
        }
    }

    /// <summary>
    /// Выводит список доступных заданий и выход.
    /// </summary>
    private static void PrintMenu()
    {
        Console.WriteLine("\n=== Лабораторная работа №6 ===");
        Console.WriteLine("1. Калькулятор");
        Console.WriteLine("2. Расширяющие методы");
        Console.WriteLine("3. Анонимные типы");
        Console.WriteLine("4. Кот");
        Console.WriteLine("0 - Выход");
    }

    /// <summary>
    /// Запускает логику первого задания с вводом данных.
    /// </summary>
    private static void RunTask1()
    {
        int a = ReadInt("Введите первое число: ");
        int b = ReadInt("Введите второе число: ");

        Calculator calc = new();
        MathOperation addOp = calc.Add;
        MathOperation subOp = calc.Subtract;
        MathOperation mulOp = calc.Multiply;

        Console.WriteLine("Выберите операцию:");
        Console.WriteLine("1. Сложение");
        Console.WriteLine("2. Вычитание");
        Console.WriteLine("3. Умножение");

        int choiceOp = ReadInt("Введите номер операции: ");

        switch (choiceOp)
        {
            case 1:
                Console.WriteLine($"Ответ: {addOp(a, b)}");
                int rAdd = calc.Calculate(a, b, calc.Add);
                Console.WriteLine($"Calculate: {rAdd}");
                break;
            case 2:
                Console.WriteLine($"Ответ: {subOp(a, b)}");
                int rSub = calc.Calculate(a, b, calc.Subtract);
                Console.WriteLine($"Calculate: {rSub}");
                break;
            case 3:
                Console.WriteLine($"Ответ: {mulOp(a, b)}");
                int rMul = calc.Calculate(a, b, calc.Multiply);
                Console.WriteLine($"Calculate: {rMul}");
                break;
            default:
                Console.WriteLine("Неверный номер операции.");
                break;
        }
    }

    /// <summary>
    /// Запускает проверку строки и подсчёт чётных чисел.
    /// </summary>
    private static void RunTask2()
    {
        Console.WriteLine("Введите непустую строку:");
        string? rawInput = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(rawInput))
        {
            Console.WriteLine("Ошибка: строка пустая.");
            Console.WriteLine("Введите непустую строку:");
            rawInput = Console.ReadLine();
        }

        string userString = rawInput.Trim();
        bool isPal = userString.IsPalindrome();

        if (isPal)
        {
            Console.WriteLine("Поздравляю, это палиндром!");
        }
        else
        {
            Console.WriteLine("Это просто слово.");
        }

        int count = ReadPositiveCount(
            "Введите количество чисел в списке: ");
        List<int> numbers = new(count);

        for (int i = 0; i < count; i++)
        {
            int value = ReadInt($"Введите элемент {i + 1}: ");
            numbers.Add(value);
        }

        int evenSum = numbers.SumEven();
        Console.WriteLine($"Сумма чётных чисел: {evenSum}");
    }

    /// <summary>
    /// Запускает работу с книгой и массивом координат.
    /// </summary>
    private static void RunTask3()
    {
        string title = ReadNonEmptyString(
            "Введите название книги: ");
        string author = ReadNonEmptyString(
            "Введите автора книги: ");
        int year = ReadBookYear("Введите год издания: ");

        Book book = new(title, author, year);
        var bookPreview = new
        {
            book.Title,
            book.Author
        };

        Console.WriteLine("\nАнонимный объект книги:");
        Console.WriteLine($"Название: {bookPreview.Title}");
        Console.WriteLine($"Автор: {bookPreview.Author}");

        const int pointCount = 5;
        Random rng = new();
        var points = new[]
        {
            new { X = rng.Next(0, 101), Y = rng.Next(0, 101) },
            new { X = rng.Next(0, 101), Y = rng.Next(0, 101) },
            new { X = rng.Next(0, 101), Y = rng.Next(0, 101) },
            new { X = rng.Next(0, 101), Y = rng.Next(0, 101) },
            new { X = rng.Next(0, 101), Y = rng.Next(0, 101) }
        };

        Console.WriteLine("\nМассив координат:");
        for (int i = 0; i < pointCount; i++)
        {
            var pt = points[i];
            Console.WriteLine($"Точка {i + 1}: X = {pt.X}, Y = {pt.Y}");
        }
    }

    /// <summary>
    /// Запускает проверку задания 4 с вводом данных.
    /// </summary>
    private static void RunTask4()
    {
        Console.WriteLine("--- 4.1. Обычный кот ---");
        string firstName = ReadNonEmptyText(
            "Имя первого кота: ");
        Cat firstCat = new(firstName);
        Console.WriteLine(firstCat);
        firstCat.Meow();

        int count = ReadPositiveInt(
            "Сколько раз помяукать: ");
        firstCat.Meow(count);

        Console.WriteLine("--- 4.2. Набор мяукающих ---");
        string secondName = ReadNonEmptyText(
            "Имя второго кота: ");
        Cat secondCat = new(secondName);

        string botModel = ReadNonEmptyText(
            "Модель робота-кота: ");
        RobotCat bot = new(botModel);

        IMeowable[] pets = [firstCat, secondCat, bot];
        MeowDispatcher.MeowAll(pets);

        Console.WriteLine("--- 4.3. Подсчёт мяуканий ---");
        int careCount = ReadPositiveInt(
            "Сколько раз вызвать мяуканье в счётчике: ");
        MeowCounter counter = new(firstCat);
        IMeowable[] counted = new IMeowable[careCount];
        Array.Fill(counted, counter);

        MeowDispatcher.MeowAll(counted);
        Console.WriteLine(
            $"Кот мяукал {counter.MeowCount} раз");
    }

    /// <summary>
    /// Считывает непустую строку с проверкой ввода.
    /// </summary>
    /// <param name="prompt">Текст приглашения.</param>
    /// <returns>Непустая строка без краевых пробелов.</returns>
    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? raw = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(raw))
            {
                return raw.Trim();
            }

            Console.WriteLine("Ошибка: строка не должна быть пустой.");
        }
    }

    /// <summary>
    /// Считывает непустую строку с консоли.
    /// </summary>
    /// <param name="prompt">Текст приглашения.</param>
    /// <returns>Корректная непустая строка.</returns>
    private static string ReadNonEmptyText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Ошибка: строка пустая.");
        }
    }

    /// <summary>
    /// Считывает целое положительное число.
    /// </summary>
    /// <param name="prompt">Текст приглашения.</param>
    /// <returns>Число больше нуля.</returns>
    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) &&
                value > 0)
            {
                return value;
            }

            Console.WriteLine(
                "Ошибка: введите целое число > 0.");
        }
    }

    /// <summary>
    /// Считывает корректный год издания книги.
    /// </summary>
    /// <param name="prompt">Текст приглашения.</param>
    /// <returns>Год от 1 до текущего года.</returns>
    private static int ReadBookYear(string prompt)
    {
        int maxYear = DateTime.Now.Year;

        while (true)
        {
            int year = ReadInt(prompt);

            if (year >= 1 && year <= maxYear)
            {
                return year;
            }

            Console.WriteLine($"Год должен быть от 1 до {maxYear}.");
        }
    }

    /// <summary>
    /// Считывает целое число больше нуля с проверкой ввода.
    /// </summary>
    /// <param name="prompt">Текст приглашения.</param>
    /// <returns>Положительное целое число.</returns>
    private static int ReadPositiveCount(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value > 0)
            {
                return value;
            }

            Console.WriteLine("Число должно быть больше нуля.");
        }
    }

    /// <summary>
    /// Считывает целое число с проверкой ввода.
    /// </summary>
    /// <param name="prompt">Текст приглашения.</param>
    /// <returns>Корректное целое число.</returns>
    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? raw = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(raw) &&
                int.TryParse(
                    raw.Trim(),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int value))
            {
                return value;
            }

            Console.WriteLine("Неверный ввод. Повторите.");
        }
    }
}
