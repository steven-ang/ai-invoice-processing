using AiInvoice.Domain.Entities;

namespace AiInvoice.Application.Common.Interfaces;

public interface IInvoiceRepository
{
    Task AddSync(
        Invoice invoice,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<Invoice>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Invoice?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
