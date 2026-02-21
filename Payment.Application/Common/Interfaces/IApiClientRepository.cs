using Payment.Domain.Entities;

namespace Payment.Application.Common.Interfaces;

public interface IApiClientRepository
{
    Task<ApiClient?> GetByClientIdAsync(string clientId, CancellationToken cancellationToken = default);
}
