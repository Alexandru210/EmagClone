namespace Domain.Enums;

public enum PaymentStatus
{
    Pending,            // Payment not yet processed
    Processing,         // Payment is being processed
    Completed,          // Payment successful
    Failed,            // Payment failed
    Refunded           // Payment was refunded
}
