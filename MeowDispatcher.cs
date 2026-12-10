namespace Lab6;

/// <summary>
/// Запускает мяуканье для набора объектов.
/// </summary>
public static class MeowDispatcher
{
    /// <summary>
    /// Вызывает мяуканье у каждого переданного объекта.
    /// </summary>
    /// <param name="meowables">Набор мяукающих объектов.</param>
    public static void MeowAll(
        IEnumerable<IMeowable> meowables)
    {
        if (meowables is null)
        {
            throw new ArgumentNullException(
                nameof(meowables),
                "Набор объектов не задан.");
        }

        foreach (IMeowable item in meowables)
        {
            if (item is not null)
            {
                item.Meow();
            }
        }
    }
}