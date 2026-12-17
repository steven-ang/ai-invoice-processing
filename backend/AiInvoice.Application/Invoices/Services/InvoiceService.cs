using AiInvoice.Application.Common.Interfaces;
using AiInvoice.Application.Invoices.DTOs;
using AiInvoice.Domain.Entities;

namespace AiInvoice.Application.Invoices.Services;

public class InvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IInvoiceExtractionService _extractionService;

    public InvoiceService(
        IInvoiceRepository invoiceRepository,
        IInvoiceExtractionService extractionService
    )
    {
        _invoiceRepository = invoiceRepository;
        _extractionService = extractionService;
    }

    public async Task<InvoiceDto> UploadAsync(
        string fileName,
        Stream fileStream,
        CancellationToken cancellationToken = default
    )
    {
        var invoice = new Invoice(fileName);

        var extractionResult = await _extractionService.ExtractAsync(fileStream, cancellationToken);

        invoice.UpdateExtractedData(
            extractionResult.InvoiceNumber,
            extractionResult.SupplierName,
            extractionResult.InvoiceDate,
            extractionResult.TotalAmount,
            extractionResult.Currency
        );

        await _invoiceRepository.AddSync(invoice, cancellationToken);

        return new InvoiceDto
        {
            Id = invoice.Id,
            FileName = invoice.FileName,
            InvoiceNumber = invoice.InvoiceNumber,
            SupplierName = invoice.SupplierName,
            InvoiceDate = invoice.InvoiceDate,
            TotalAmount = invoice.TotalAmount,
            Currency = invoice.Currency,
            Status = invoice.Status
        };
    }

    public async Task<IReadOnlyList<InvoiceDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.GetAllAsync(cancellationToken);

        return invoices.Select(MapToDto).ToList();
    }

    public async Task<InvoiceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id, cancellationToken);

        return invoice == null ? null : MapToDto(invoice);
    }

    private static InvoiceDto MapToDto(Invoice invoice)
    {
        return new InvoiceDto
        {
            Id = invoice.Id,
            FileName = invoice.FileName,
            InvoiceNumber = invoice.InvoiceNumber,
            SupplierName = invoice.SupplierName,
            InvoiceDate = invoice.InvoiceDate,
            TotalAmount = invoice.TotalAmount,
            Currency = invoice.Currency,
            Status = invoice.Status,
            RejectionReason = invoice.RejectionReason
        };
    }

    public async Task<bool> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id, cancellationToken);

        if (invoice == null)
        {
            return false;
        }

        invoice.Approve();

        await _invoiceRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RejectAsync(Guid id, string reason, CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id, cancellationToken);

        if (invoice == null)
        {
            return false;
        }

        invoice.Reject(reason);

        await _invoiceRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
