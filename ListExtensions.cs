namespace Lab6;

/// <summary>
/// Содержит расширяющие методы для списков чисел.
/// </summary>
public static class ListExtensions
{
    /// <summary>
    /// Возвращает сумму чётных чисел из списка.
    /// </summary>
    /// <param name="numbers">Список целых чисел.</param>
    /// <returns>Сумма всех чётных элементов списка.</returns>
    public static int SumEven(this List<int> numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        int sum = 0;

        foreach (int number in numbers)
        {
            if (IsEven(number))
            {
                sum = checked(sum + number);
            }
        }

        return sum;
    }

    /// <summary>
    /// Проверяет, является ли целое число чётным.
    /// </summary>
    /// <param name="value">Проверяемое число.</param>
    /// <returns>True, если число делится на 2 без остатка.</returns>
    private static bool IsEven(int value)
    {
        return value % 2 == 0;
    }
}