namespace AiInvoice.Domain.Enums;

public enum InvoiceStatus
{
    Uploaded = 1,
    Processing = 2,
    PendingReview = 3,
    Approved = 4,
    Rejected = 5,
    Failed = 6
}
