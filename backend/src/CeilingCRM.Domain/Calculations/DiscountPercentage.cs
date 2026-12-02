using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Calculations;

public sealed record DiscountPercentage
{
    private const decimal MinValue = 0m;
    private const decimal MaxValue = 100m;

    private DiscountPercentage(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; }

    public static DiscountPercentage Zero { get; } = new(0m);

    /// <summary>
    /// Создаёт процентную скидку от 0 до 100 процентов.
    /// </summary>
    /// <param name="value">Размер скидки в процентах.</param>
    /// <returns>Успешный результат со скидкой либо доменную ошибку.</returns>
    public static Result<DiscountPercentage, DomainError> Create(decimal value)
    {
        if (value is < MinValue or > MaxValue)
        {
            return GeneralErrors.ValueIsOutOfRange(nameof(value), MinValue, MaxValue);
        }

        return new DiscountPercentage(value);
    }

    /// <inheritdoc />
    public override string ToString() => $"{Value}%";
}

