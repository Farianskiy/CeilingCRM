namespace CeilingCRM.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    /// <summary>
    /// Сохраняет накопленные изменения одной транзакцией.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Количество сохранённых записей.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

