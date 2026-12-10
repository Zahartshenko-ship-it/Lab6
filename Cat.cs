namespace Lab6;

/// <summary>
/// Представляет кота, который умеет мяукать.
/// </summary>
public class Cat : IMeowable
{
    /// <summary>
    /// Имя кота.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Создаёт нового кота с указанным именем.
    /// </summary>
    /// <param name="name">Имя кота.</param>
    public Cat(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Имя кота не может быть пустым.",
                nameof(name));
        }

        Name = name.Trim();
    }

    /// <summary>
    /// Возвращает строковое представление кота.
    /// </summary>
    /// <returns>Строка вида «кот: Имя».</returns>
    public override string ToString()
    {
        return $"кот: {Name}";
    }

    /// <summary>
    /// Выводит однократное мяуканье кота.
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"{Name}: мяу!");
    }

    /// <summary>
    /// Выводит мяуканье указанное число раз.
    /// </summary>
    /// <param name="count">Количество повторений.</param>
    public void Meow(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "Число повторений должно быть больше нуля.");
        }

        string meows = BuildMeowChain(count);
        Console.WriteLine($"{Name}: {meows}!");
    }

    /// <summary>
    /// Формирует цепочку из «мяу» через дефис.
    /// </summary>
    /// <param name="count">Число повторений.</param>
    /// <returns>Строка с повторениями слова «мяу».</returns>
    private static string BuildMeowChain(int count)
    {
        string result = "мяу";

        for (int i = 1; i < count; i++)
        {
            result = $"{result}-мяу";
        }

        return result;
    }
}