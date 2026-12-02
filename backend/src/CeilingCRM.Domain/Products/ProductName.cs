using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Products;

public sealed record ProductName
{
    private const int MaxLength = 200;

    private ProductName(string value)
    {
        Value = value;
    }

    public string Value { get; }

    /// <summary>
    /// Создаёт название товара или работы.
    /// </summary>
    /// <param name="value">Название позиции каталога.</param>
    /// <returns>Успешный результат с названием либо доменную ошибку.</returns>
    public static Result<ProductName, DomainError> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return GeneralErrors.ValueIsRequired(nameof(value));
        }

        var normalized = value.Trim();

        if (normalized.Length > MaxLength)
        {
            return GeneralErrors.ValueIsTooLong(nameof(value), MaxLength);
        }

        return new ProductName(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}

