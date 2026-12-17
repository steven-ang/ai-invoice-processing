using AiInvoice.Application.Common.Interfaces;
using AiInvoice.Application.Invoices.DTOs;

namespace AiInvoice.Infrastructure.Invoices;

public class MockInvoiceExtractionService : IInvoiceExtractionService
{
    public Task<InvoiceExtractionResult> ExtractAsync(Stream fileStream, CancellationToken cancellationToken = default)
    {
        var result = new InvoiceExtractionResult
        {
            InvoiceNumber = "INV-2026-001",
            SupplierName = "ABC Sdn Bhd",
            InvoiceDate = new DateTime(2026, 12, 1),
            TotalAmount = 1500.50m,
            Currency = "MYR"
        };

        return Task.FromResult(result);
    }
}
