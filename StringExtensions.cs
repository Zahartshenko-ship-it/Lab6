namespace Lab6;

/// <summary>
/// Содержит расширяющие методы для работы со строками.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом.
    /// </summary>
    /// <param name="text">Проверяемая строка.</param>
    /// <returns>True, если строка является палиндромом.</returns>
    public static bool IsPalindrome(this string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        int length = text.Length;
        if (length == 0)
        {
            return false;
        }

        int left = 0;
        int right = length - 1;

        while (left < right)
        {
            char leftChar = ToLowerAscii(text[left]);
            char rightChar = ToLowerAscii(text[right]);

            if (leftChar != rightChar)
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    /// <summary>
    /// Переводит заглавную латинскую букву в нижний регистр.
    /// </summary>
    /// <param name="symbol">Исходный символ.</param>
    /// <returns>Символ в нижнем регистре.</returns>
    private static char ToLowerAscii(char symbol)
    {
        if (symbol >= 'A' && symbol <= 'Z')
        {
            return (char)(symbol + ('a' - 'A'));
        }

        if (symbol >= 'А' && symbol <= 'Я')
        {
            return (char)(symbol + ('а' - 'А'));
        }

        if (symbol == 'Ё')
        {
            return 'ё';
        }

        return symbol;
    }
}
