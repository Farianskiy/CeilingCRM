using CeilingCRM.Domain.Common.Errors;
using CeilingCRM.Domain.Products;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Calculations;

public sealed class CalculationItem
{
    private CalculationItem(
        Guid id,
        Guid productId,
        ProductName productName,
        UnitOfMeasure unit,
        Quantity quantity,
        Money unitPrice)
    {
        Id = id;
        ProductId = productId;
        ProductName = productName;
        Unit = unit;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Guid Id { get; }

    public Guid ProductId { get; }

    public ProductName ProductName { get; }

    public UnitOfMeasure Unit { get; }

    public Quantity Quantity { get; private set; }

    public Money UnitPrice { get; }

    public Money Total => UnitPrice.Multiply(Quantity.Value);

    /// <summary>
    /// Создаёт позицию расчёта со снимком названия, единицы и цены товара.
    /// </summary>
    /// <param name="product">Активная позиция каталога.</param>
    /// <param name="quantity">Количество товара или работы.</param>
    /// <returns>Успешный результат с позицией расчёта либо доменную ошибку.</returns>
    public static Result<CalculationItem, DomainError> Create(
        Product product,
        decimal quantity)
    {
        if (product is null)
        {
            return GeneralErrors.ValueIsRequired(nameof(product));
        }

        if (!product.IsActive)
        {
            return ProductErrors.IsInactive(product.Id);
        }

        var quantityResult = Quantity.Create(quantity);

        if (quantityResult.IsFailure)
        {
            return quantityResult.Error;
        }

        return new CalculationItem(
            Guid.CreateVersion7(),
            product.Id,
            product.Name,
            product.Unit,
            quantityResult.Value,
            product.Price);
    }

    /// <summary>
    /// Изменяет количество в позиции расчёта.
    /// </summary>
    /// <param name="quantity">Новое количество.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> ChangeQuantity(decimal quantity)
    {
        var quantityResult = Quantity.Create(quantity);

        if (quantityResult.IsFailure)
        {
            return quantityResult.Error;
        }

        Quantity = quantityResult.Value;
        return UnitResult.Success<DomainError>();
    }
}

