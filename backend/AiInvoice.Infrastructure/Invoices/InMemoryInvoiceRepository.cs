using System.Collections.Concurrent;
using AiInvoice.Application.Common.Interfaces;
using AiInvoice.Domain.Entities;

namespace AiInvoice.Infrastructure.Invoices;

public class InMemoryInvoiceRepository : IInvoiceRepository
{
    private readonly ConcurrentDictionary<Guid, Invoice> _invoices = new();

    public Task AddSync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_invoices.TryAdd(invoice.Id, invoice))
        {
            throw new InvalidOperationException($"Invoice already exists.");
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Invoice>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<Invoice> invoices = _invoices.Values.ToList();

        return Task.FromResult(invoices);
    }

    public Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _invoices.TryGetValue(id, out var invoice);

        return Task.FromResult(invoice);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // In-memory changes are already reflected in the stored entity.
        return Task.CompletedTask;
    }
}
