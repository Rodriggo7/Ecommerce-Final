using PaymentService.Domain.Enums;
using PaymentService.Domain.ValueObjects;

namespace PaymentService.Domain.Entities;

public class PaymentRecord
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Money Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public DateTime ProcessedAt { get; private set; }

    // Constructor para uso en la lógica
    private PaymentRecord(Guid orderId, Money amount, PaymentStatus status)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        Amount = amount;
        Status = status;
        ProcessedAt = DateTime.UtcNow;
    }

    public static PaymentRecord Create(Guid orderId, Money amount)
    {
        var status = amount.Value < 100000m
            ? PaymentStatus.Approved
            : PaymentStatus.Rejected;

        return new PaymentRecord(orderId, amount, status);
    }
    
    // Constructor vacío requerido por EF Core
    protected PaymentRecord()
    {
        Amount = null!;
    }
}
