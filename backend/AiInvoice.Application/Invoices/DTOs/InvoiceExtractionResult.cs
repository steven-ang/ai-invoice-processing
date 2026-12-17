namespace AiInvoice.Application.Invoices.DTOs;

public class InvoiceExtractionResult
{
    public string? InvoiceNumber { get; set; }
    public string? SupplierName { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public decimal? TotalAmount { get; set; }
    public string Currency { get; set; } = "MYR";
}
