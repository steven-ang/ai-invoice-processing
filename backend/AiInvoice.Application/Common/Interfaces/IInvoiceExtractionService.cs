using AiInvoice.Application.Invoices.DTOs;

namespace AiInvoice.Application.Common.Interfaces;

public interface IInvoiceExtractionService
{
    Task<InvoiceExtractionResult> ExtractAsync(
        Stream fileStream,
        CancellationToken cancellationToken = default
    );
}
