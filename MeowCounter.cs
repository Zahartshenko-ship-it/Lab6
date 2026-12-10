namespace Lab6;

/// <summary>
/// Подсчитывает количество вызовов мяуканья у объекта.
/// </summary>
public class MeowCounter : IMeowable
{
    private readonly IMeowable _target;

    /// <summary>
    /// Число выполненных мяуканий.
    /// </summary>
    public int MeowCount { get; private set; }

    /// <summary>
    /// Создаёт счётчик вокруг мяукающего объекта.
    /// </summary>
    /// <param name="target">Оборачиваемый объект.</param>
    public MeowCounter(IMeowable target)
    {
        _target = target ?? throw new ArgumentNullException(
            nameof(target),
            "Объект для подсчёта не задан.");
    }

    /// <summary>
    /// Фиксирует мяуканье и передаёт вызов объекту.
    /// </summary>
    public void Meow()
    {
        MeowCount++;
        _target.Meow();
    }
}