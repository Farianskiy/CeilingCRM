using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Measurers;

public sealed class Measurer
{
    private Measurer(Guid id, MeasurerName name, DateTimeOffset createdAtUtc)
    {
        Id = id;
        Name = name;
        CreatedAtUtc = createdAtUtc;
        IsActive = true;
    }

    public Guid Id { get; }

    public MeasurerName Name { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; }

    /// <summary>
    /// Создаёт активного замерщика с новым идентификатором версии 7.
    /// </summary>
    /// <param name="fullName">Полное имя замерщика.</param>
    /// <param name="createdAtUtc">Дата и время создания в UTC.</param>
    /// <returns>Успешный результат с замерщиком либо ошибку имени.</returns>
    public static Result<Measurer, DomainError> Create(
        string fullName,
        DateTimeOffset createdAtUtc)
    {
        var nameResult = MeasurerName.Create(fullName);

        if (nameResult.IsFailure)
        {
            return nameResult.Error;
        }

        return new Measurer(Guid.CreateVersion7(), nameResult.Value, createdAtUtc);
    }

    /// <summary>
    /// Изменяет имя замерщика после его проверки.
    /// </summary>
    /// <param name="fullName">Новое полное имя.</param>
    /// <returns>Успешный результат либо ошибку имени.</returns>
    public UnitResult<DomainError> Rename(string fullName)
    {
        var nameResult = MeasurerName.Create(fullName);

        if (nameResult.IsFailure)
        {
            return nameResult.Error;
        }

        Name = nameResult.Value;
        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Делает замерщика активным.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Делает замерщика неактивным.
    /// </summary>
    public void Deactivate() => IsActive = false;
}

