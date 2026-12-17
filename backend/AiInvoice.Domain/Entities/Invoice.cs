using AiInvoice.Domain.Common;
using AiInvoice.Domain.Enums;

namespace AiInvoice.Domain.Entities;

public class Invoice : BaseEntity
{
    public string FileName { get; private set; } = string.Empty;
    public string? InvoiceNumber { get; private set; }
    public string? SupplierName { get; private set; }
    public DateTime? InvoiceDate { get; private set; }
    public decimal? TotalAmount { get; private set; }
    public string Currency { get; private set; } = "MYR";
    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Uploaded;
    public string? RejectionReason { get; private set; }

    public Invoice(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("File name is required.", nameof(fileName));
        }
        FileName = fileName;
    }

    public void UpdateExtractedData(string? invoiceNumber, string? supplierName, DateTime? invoiceDate, decimal? totalAmount, string currency)
    {
        if (Status != InvoiceStatus.Uploaded &&
            Status != InvoiceStatus.Processing)
        {
            throw new InvalidOperationException("Invoice data can only be updated before review.");
        }

        if (totalAmount < 0)
        {
            throw new ArgumentException("Invoice amount cannot be negative.", nameof(totalAmount));
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency is required.", nameof(currency));
        }

        InvoiceNumber = invoiceNumber;
        SupplierName = supplierName;
        InvoiceDate = invoiceDate;
        TotalAmount = totalAmount;
        Currency = currency.Trim().ToUpperInvariant();
        Status = InvoiceStatus.PendingReview;

        MarkAsUpdated();
    }

    public void Approve()
    {
        if (Status != InvoiceStatus.PendingReview)
        {
            throw new InvalidOperationException("Only invoices pending review can be approved.");
        }

        Status = InvoiceStatus.Approved;
        MarkAsUpdated();
    }

    public void Reject(string reason)
    {
        if (Status != InvoiceStatus.PendingReview)
        {
            throw new InvalidOperationException("Only invoices pending review can be rejected.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Rejection reason is required.", nameof(reason));
        }

        RejectionReason = reason.Trim();
        Status = InvoiceStatus.Rejected;

        MarkAsUpdated();
    }
}
