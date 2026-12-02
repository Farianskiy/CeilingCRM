using CeilingCRM.Domain.Common.Errors;

namespace CeilingCRM.Application.Measurers;

public static class MeasurerErrors
{
    /// <summary>
    /// Создаёт ошибку отсутствующего замерщика.
    /// </summary>
    /// <param name="measurerId">Идентификатор замерщика.</param>
    /// <returns>Ошибка отсутствующего замерщика.</returns>
    public static DomainError NotFound(Guid measurerId) => new(
        "measurer.not_found",
        $"Measurer '{measurerId}' was not found.");

    /// <summary>
    /// Создаёт ошибку неактивного замерщика.
    /// </summary>
    /// <param name="measurerId">Идентификатор замерщика.</param>
    /// <returns>Ошибка неактивного замерщика.</returns>
    public static DomainError IsInactive(Guid measurerId) => new(
        "measurer.inactive",
        $"Measurer '{measurerId}' is inactive.");
}

