namespace Lab6;

/// <summary>
/// Представляет робота-кота, способного мяукать.
/// </summary>
public class RobotCat : IMeowable
{
    /// <summary>
    /// Модель или имя робота-кота.
    /// </summary>
    public string Model { get; }

    /// <summary>
    /// Создаёт нового робота-кота.
    /// </summary>
    /// <param name="model">Название модели.</param>
    public RobotCat(string model)
    {
        if (string.IsNullOrWhiteSpace(model))
        {
            throw new ArgumentException(
                "Модель не может быть пустой.",
                nameof(model));
        }

        Model = model.Trim();
    }

    /// <summary>
    /// Выводит электронное мяуканье робота-кота.
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"Робот {Model}: бип-мяу!");
    }
}