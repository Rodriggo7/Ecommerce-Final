namespace PaymentService.Application.DTOs;

public record PaymentRequestDto(
    Guid OrderId,
    decimal Amount
);