using CeilingCRM.Domain.Calculations;
using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Products;

public sealed class Product
{
    private Product(
        Guid id,
        ProductName name,
        UnitOfMeasure unit,
        Money price)
    {
        Id = id;
        Name = name;
        Unit = unit;
        Price = price;
        IsActive = true;
    }

    public Guid Id { get; }

    public ProductName Name { get; private set; }

    public UnitOfMeasure Unit { get; }

    public Money Price { get; private set; }

    public bool IsActive { get; private set; }

    /// <summary>
    /// Создаёт активную позицию каталога с новым идентификатором версии 7.
    /// </summary>
    /// <param name="name">Название товара или работы.</param>
    /// <param name="unit">Единица измерения.</param>
    /// <param name="price">Цена за единицу.</param>
    /// <returns>Успешный результат с товаром либо первую ошибку проверки.</returns>
    public static Result<Product, DomainError> Create(
        string name,
        UnitOfMeasure unit,
        decimal price)
    {
        var nameResult = ProductName.Create(name);

        if (nameResult.IsFailure)
        {
            return nameResult.Error;
        }

        if (!Enum.IsDefined(unit))
        {
            return GeneralErrors.ValueIsInvalid(nameof(unit));
        }

        var priceResult = Money.Create(price);

        if (priceResult.IsFailure)
        {
            return priceResult.Error;
        }

        return new Product(
            Guid.CreateVersion7(),
            nameResult.Value,
            unit,
            priceResult.Value);
    }

    /// <summary>
    /// Изменяет название позиции каталога.
    /// </summary>
    /// <param name="name">Новое название.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> Rename(string name)
    {
        var nameResult = ProductName.Create(name);

        if (nameResult.IsFailure)
        {
            return nameResult.Error;
        }

        Name = nameResult.Value;
        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Изменяет цену за единицу товара или работы.
    /// </summary>
    /// <param name="price">Новая цена.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> ChangePrice(decimal price)
    {
        var priceResult = Money.Create(price);

        if (priceResult.IsFailure)
        {
            return priceResult.Error;
        }

        Price = priceResult.Value;
        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Делает позицию каталога активной.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Исключает позицию из новых расчётов, сохраняя её в существующих заказах.
    /// </summary>
    public void Deactivate() => IsActive = false;
}

