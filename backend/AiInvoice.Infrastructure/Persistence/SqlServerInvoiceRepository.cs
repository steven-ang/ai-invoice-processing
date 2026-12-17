using AiInvoice.Application.Common.Interfaces;
using AiInvoice.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiInvoice.Infrastructure.Persistence;

public class SqlServerInvoiceRepository : IInvoiceRepository
{
    private readonly InvoiceDbContext _context;

    public SqlServerInvoiceRepository(InvoiceDbContext context)
    {
        _context = context;
    }

    public async Task AddSync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        await _context.Invoices.AddAsync(invoice, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Invoice>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Invoices
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Invoices
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
