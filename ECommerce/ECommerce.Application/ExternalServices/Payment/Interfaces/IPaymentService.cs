using ECommerce.Application.ExternalServices.Payment.DTOs;

namespace ECommerce.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponseDto> ProcessPaymentAsync(PaymentRequestDto request, CancellationToken cancellationToken = default);
}