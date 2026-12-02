using CeilingCRM.Domain.Measurers;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Application.Abstractions.Persistence;

public interface IMeasurerRepository
{
    /// <summary>
    /// Ищет замерщика по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор замерщика.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Замерщик либо отсутствие значения.</returns>
    Task<Maybe<Measurer>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет нового замерщика в хранилище.
    /// </summary>
    /// <param name="measurer">Созданный замерщик.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task AddAsync(
        Measurer measurer,
        CancellationToken cancellationToken = default);
}

