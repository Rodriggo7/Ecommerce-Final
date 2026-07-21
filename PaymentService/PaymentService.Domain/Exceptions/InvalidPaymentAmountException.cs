namespace PaymentService.Domain.Exceptions;

public class InvalidPaymentAmountException : Exception
{
    public InvalidPaymentAmountException(decimal amount) 
        : base($"El monto del pago no puede ser menor o igual a cero. Monto recibido: {amount}")
    {
    }
}