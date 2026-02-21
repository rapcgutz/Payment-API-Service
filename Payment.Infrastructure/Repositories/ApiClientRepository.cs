using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Application.Common.Interfaces;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Repositories;

public class ApiClientRepository : IApiClientRepository
{
    private readonly PaymentDbContext _context;

    public ApiClientRepository(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task<ApiClient?> GetByClientIdAsync(string clientId, CancellationToken cancellationToken = default) =>
        await _context.ApiClients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ClientId == clientId && x.IsActive, cancellationToken);
}
