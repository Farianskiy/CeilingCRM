using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Calculations;

public sealed record Money
{
    private Money(decimal amount)
    {
        Amount = Round(amount);
    }

    public decimal Amount { get; }

    public static Money Zero { get; } = new(0m);

    /// <summary>
    /// Создаёт неотрицательную денежную сумму с округлением до копеек.
    /// </summary>
    /// <param name="amount">Сумма в рублях.</param>
    /// <returns>Успешный результат с суммой либо доменную ошибку.</returns>
    public static Result<Money, DomainError> Create(decimal amount)
    {
        if (amount < 0m)
        {
            return GeneralErrors.ValueIsInvalid(nameof(amount));
        }

        return new Money(amount);
    }

    /// <summary>
    /// Складывает две денежные суммы.
    /// </summary>
    /// <param name="other">Прибавляемая сумма.</param>
    /// <returns>Результат сложения.</returns>
    public Money Add(Money other) => new(Amount + other.Amount);

    /// <summary>
    /// Умножает денежную сумму на неотрицательный множитель.
    /// </summary>
    /// <param name="multiplier">Множитель.</param>
    /// <returns>Результат умножения.</returns>
    public Money Multiply(decimal multiplier) => new(Amount * multiplier);

    /// <summary>
    /// Вычитает денежную сумму.
    /// </summary>
    /// <param name="other">Вычитаемая сумма, не превышающая текущую.</param>
    /// <returns>Результат вычитания.</returns>
    public Money Subtract(Money other) => new(Amount - other.Amount);

    /// <summary>
    /// Складывает последовательность денежных сумм.
    /// </summary>
    /// <param name="values">Суммируемые значения.</param>
    /// <returns>Общая сумма.</returns>
    public static Money Sum(IEnumerable<Money> values) =>
        new(values.Sum(value => value.Amount));

    /// <inheritdoc />
    public override string ToString() => Amount.ToString("0.00");

    private static decimal Round(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}

