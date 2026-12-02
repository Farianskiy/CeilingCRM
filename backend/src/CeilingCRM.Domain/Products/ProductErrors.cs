using CeilingCRM.Domain.Common.Errors;

namespace CeilingCRM.Domain.Products;

public static class ProductErrors
{
    /// <summary>
    /// Создаёт ошибку использования неактивного товара.
    /// </summary>
    /// <param name="productId">Идентификатор товара.</param>
    /// <returns>Доменная ошибка неактивного товара.</returns>
    public static DomainError IsInactive(Guid productId) => new(
        "product.inactive",
        $"Product '{productId}' is inactive.");
}

