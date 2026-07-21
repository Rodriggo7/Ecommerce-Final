namespace PaymentService.Application.DTOs;

public record PaymentResponseDto(
    Guid TransactionId,
    string Status, //  ("Approved" || "Rejected")
    DateTime ProcessedAt
);