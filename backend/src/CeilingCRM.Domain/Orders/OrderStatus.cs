namespace CeilingCRM.Domain.Orders;

public enum OrderStatus
{
    Draft = 0,
    Calculated = 1,
    Approved = 2,
    InProgress = 3,
    Completed = 4,
    Cancelled = 5,
}

