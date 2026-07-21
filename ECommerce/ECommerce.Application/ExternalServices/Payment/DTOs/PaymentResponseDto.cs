namespace ECommerce.Application.ExternalServices.Payment.DTOs;

public record PaymentResponseDto(Guid TransactionId, string Status, DateTime ProcessedAt);