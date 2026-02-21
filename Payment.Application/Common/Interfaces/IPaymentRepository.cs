using Payment.Domain.Entities;

namespace Payment.Application.Common.Interfaces;

public interface IPaymentRepository
{
    Task<PaymentTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaymentTransaction?> GetByReferenceIdAsync(string referenceId, CancellationToken cancellationToken = default);
    Task<IEnumerable<PaymentTransaction>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default);
    Task UpdateAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default);
}
