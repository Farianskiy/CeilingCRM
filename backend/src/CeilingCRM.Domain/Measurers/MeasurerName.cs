using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Measurers;

public sealed record MeasurerName
{
    private const int MaxLength = 200;

    private MeasurerName(string value)
    {
        Value = value;
    }

    public string Value { get; }

    /// <summary>
    /// Создаёт имя замерщика после нормализации и проверки значения.
    /// </summary>
    /// <param name="value">Имя замерщика.</param>
    /// <returns>Успешный результат с именем либо доменную ошибку.</returns>
    public static Result<MeasurerName, DomainError> Create(string value)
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

        return new MeasurerName(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}

