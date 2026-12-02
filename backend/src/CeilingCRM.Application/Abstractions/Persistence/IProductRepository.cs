using CeilingCRM.Domain.Products;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Application.Abstractions.Persistence;

public interface IProductRepository
{
    /// <summary>
    /// Ищет позицию каталога по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор товара или работы.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Позиция каталога либо отсутствие значения.</returns>
    Task<Maybe<Product>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}

