using PaymentService.Domain.Entities;

namespace PaymentService.Application.Interfaces;

public interface IPaymentRepository
{
    Task AddAsync(PaymentRecord payment);
    Task SaveChangesAsync();
}