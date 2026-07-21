// Archivo: Commands/ProcessPaymentCommand.cs
using MediatR;
using PaymentService.Application.DTOs;

namespace PaymentService.Application.Commands;

public record ProcessPaymentCommand(
    Guid OrderId, 
    decimal Amount
) : IRequest<PaymentResponseDto>;