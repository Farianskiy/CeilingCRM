using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Orders;

public sealed record CustomerInfo
{
    private CustomerInfo(CustomerName name, PhoneNumber phone)
    {
        Name = name;
        Phone = phone;
    }

    public CustomerName Name { get; }

    public PhoneNumber Phone { get; }

    /// <summary>
    /// Создаёт контактную информацию заказчика.
    /// </summary>
    /// <param name="name">Имя заказчика.</param>
    /// <param name="phone">Телефон заказчика.</param>
    /// <returns>Успешный результат с контактной информацией либо первую ошибку проверки.</returns>
    public static Result<CustomerInfo, DomainError> Create(string name, string phone)
    {
        var nameResult = CustomerName.Create(name);

        if (nameResult.IsFailure)
        {
            return nameResult.Error;
        }

        var phoneResult = PhoneNumber.Create(phone);

        if (phoneResult.IsFailure)
        {
            return phoneResult.Error;
        }

        return new CustomerInfo(nameResult.Value, phoneResult.Value);
    }
}

