namespace Lab6;

/// <summary>
/// Содержит базовые операции и метод вычисления.
/// </summary>
public class Calculator
{
    /// <summary>
    /// Складывает два целых числа.
    /// </summary>
    /// <param name="a">Первое слагаемое.</param>
    /// <param name="b">Второе слагаемое.</param>
    /// <returns>Сумма двух чисел.</returns>
    public int Add(int a, int b)
    {
        return checked(a + b);
    }

    /// <summary>
    /// Вычитает второе число из первого.
    /// </summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Разность двух чисел.</returns>
    public int Subtract(int a, int b)
    {
        return checked(a - b);
    }

    /// <summary>
    /// Умножает два целых числа.
    /// </summary>
    /// <param name="a">Первый множитель.</param>
    /// <param name="b">Второй множитель.</param>
    /// <returns>Произведение двух чисел.</returns>
    public int Multiply(int a, int b)
    {
        return checked(a * b);
    }

    /// <summary>
    /// Вызывает переданный делегат операции.
    /// </summary>
    /// <param name="a">Первый операнд.</param>
    /// <param name="b">Второй операнд.</param>
    /// <param name="op">Делегат операции.</param>
    /// <returns>Результат вычисления.</returns>
    public int Calculate(int a, int b, MathOperation op)
    {
        ArgumentNullException.ThrowIfNull(op);
        return op(a, b);
    }
}