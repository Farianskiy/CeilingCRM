using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Calculations;

public sealed record Quantity
{
    private Quantity(decimal value)
    {
        Value = Math.Round(value, 3, MidpointRounding.AwayFromZero);
    }

    public decimal Value { get; }

    /// <summary>
    /// Создаёт положительное количество с точностью до трёх знаков.
    /// </summary>
    /// <param name="value">Количество товара или работы.</param>
    /// <returns>Успешный результат с количеством либо доменную ошибку.</returns>
    public static Result<Quantity, DomainError> Create(decimal value)
    {
        if (value <= 0m)
        {
            return GeneralErrors.ValueMustBePositive(nameof(value));
        }

        return new Quantity(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString("0.###");
}

