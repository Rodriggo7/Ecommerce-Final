using MediatR;
using PaymentService.Application.DTOs;
using PaymentService.Application.Interfaces;
using PaymentService.Domain.Entities;
using PaymentService.Domain.ValueObjects;

namespace PaymentService.Application.Commands;

public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand, PaymentResponseDto>
{
    private readonly IPaymentRepository _repository;

    public ProcessPaymentCommandHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaymentResponseDto> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
    {
        // 1. Instanciar Value Object (lanza excepción si el monto es <= 0)
        var moneyAmount = new Money(request.Amount);

        // 2. LA REGLA DE NEGOCIO (Menor a 100k = Aprobado)
        var paymentRecord = PaymentRecord.Create(request.OrderId, moneyAmount);

        // 4. Guardar a través de la abstracción
        await _repository.AddAsync(paymentRecord);
        await _repository.SaveChangesAsync();

        // 5. Retornar DTO (Regla cumplida: no exponer dominio)
        return new PaymentResponseDto(
            TransactionId: paymentRecord.Id,
            Status: paymentRecord.Status.ToString(),
            ProcessedAt: paymentRecord.ProcessedAt
        );
    }
}
