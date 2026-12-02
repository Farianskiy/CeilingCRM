namespace CeilingCRM.Domain.Common.Errors;

public static class GeneralErrors
{
    /// <summary>
    /// Создаёт ошибку для отсутствующего обязательного значения.
    /// </summary>
    /// <param name="fieldName">Название поля с отсутствующим значением.</param>
    /// <returns>Доменная ошибка обязательного значения.</returns>
    public static DomainError ValueIsRequired(string fieldName) => new(
        "general.value.required",
        $"Value for '{fieldName}' is required.");

    /// <summary>
    /// Создаёт ошибку для значения, не прошедшего доменную проверку.
    /// </summary>
    /// <param name="fieldName">Название поля с некорректным значением.</param>
    /// <returns>Доменная ошибка некорректного значения.</returns>
    public static DomainError ValueIsInvalid(string fieldName) => new(
        "general.value.invalid",
        $"Value for '{fieldName}' is invalid.");

    /// <summary>
    /// Создаёт ошибку для строки, превышающей допустимую длину.
    /// </summary>
    /// <param name="fieldName">Название проверяемого поля.</param>
    /// <param name="maxLength">Максимально допустимое количество символов.</param>
    /// <returns>Доменная ошибка превышения длины.</returns>
    public static DomainError ValueIsTooLong(string fieldName, int maxLength) => new(
        "general.value.too_long",
        $"Value for '{fieldName}' cannot exceed {maxLength} characters.");

    /// <summary>
    /// Создаёт ошибку для значения, которое должно быть положительным.
    /// </summary>
    /// <param name="fieldName">Название проверяемого поля.</param>
    /// <returns>Доменная ошибка неположительного значения.</returns>
    public static DomainError ValueMustBePositive(string fieldName) => new(
        "general.value.must_be_positive",
        $"Value for '{fieldName}' must be greater than zero.");

    /// <summary>
    /// Создаёт ошибку для значения за пределами допустимого диапазона.
    /// </summary>
    /// <param name="fieldName">Название проверяемого поля.</param>
    /// <param name="minValue">Минимально допустимое значение.</param>
    /// <param name="maxValue">Максимально допустимое значение.</param>
    /// <returns>Доменная ошибка диапазона.</returns>
    public static DomainError ValueIsOutOfRange(
        string fieldName,
        decimal minValue,
        decimal maxValue) => new(
        "general.value.out_of_range",
        $"Value for '{fieldName}' must be between {minValue} and {maxValue}.");
}

