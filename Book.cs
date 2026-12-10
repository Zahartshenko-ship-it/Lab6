namespace Lab6;

/// <summary>
/// Представляет книгу с названием, автором и годом издания.
/// </summary>
public class Book
{
    /// <summary>
    /// Получает название книги.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Получает автора книги.
    /// </summary>
    public string Author { get; }

    /// <summary>
    /// Получает год издания книги.
    /// </summary>
    public int Year { get; }

    /// <summary>
    /// Инициализирует новый экземпляр класса Book.
    /// </summary>
    /// <param name="title">Название книги.</param>
    /// <param name="author">Автор книги.</param>
    /// <param name="year">Год издания.</param>
    /// <exception cref="ArgumentException">
    /// Если название или автор пустые.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Если год издания меньше 1 или больше текущего.
    /// </exception>
    public Book(string title, string author, int year)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Название не может быть пустым.",
                nameof(title));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException(
                "Автор не может быть пустым.",
                nameof(author));
        }

        if (year < 1 || year > DateTime.Now.Year)
        {
            throw new ArgumentOutOfRangeException(
                nameof(year),
                "Некорректный год издания.");
        }

        Title = title.Trim();
        Author = author.Trim();
        Year = year;
    }
}