namespace ECommerce.Application.Exceptions;

public class PaymentServiceUnavailableException : Exception
{
    public PaymentServiceUnavailableException(string message) : base(message)
    {
    }
}