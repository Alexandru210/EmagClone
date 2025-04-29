namespace Domain.Enums;

public enum OrderStatus
{
    Pending,            // Order placed but payment not confirmed
    Processing,         // Payment confirmed, preparing for shipment
    Shipped,           // Order has been shipped
    Delivered,         // Order has been delivered
    Cancelled,         // Order was cancelled
    Returned           // Order was returned
}
