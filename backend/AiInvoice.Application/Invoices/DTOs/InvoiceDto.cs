using AiInvoice.Domain.Enums;

namespace AiInvoice.Application.Invoices.DTOs;

public class InvoiceDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? InvoiceNumber { get; set; }
    public string? SupplierName { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public decimal? TotalAmount { get; set; }
    public string Currency { get; set; } = "MYR";
    public InvoiceStatus Status { get; set; }
    public string? RejectionReason { get; set; }
}
