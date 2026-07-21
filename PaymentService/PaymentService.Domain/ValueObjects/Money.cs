using PaymentService.Domain.Exceptions;

namespace PaymentService.Domain.ValueObjects;

public record Money
{
    public decimal Value { get; init; }

    public Money(decimal value)
    {
        if (value <= 0)
            throw new InvalidPaymentAmountException(value);
        
        Value = value;
    }
}