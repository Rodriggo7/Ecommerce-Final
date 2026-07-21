namespace ECommerce.Application.ExternalServices.Payment.DTOs;

public record PaymentRequestDto(Guid OrderId, decimal Amount);