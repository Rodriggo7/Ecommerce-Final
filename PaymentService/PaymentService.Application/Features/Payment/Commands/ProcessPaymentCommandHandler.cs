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
        var moneyAmount = new Money(request.Amount);

        var paymentRecord = PaymentRecord.Create(request.OrderId, moneyAmount);

        await _repository.AddAsync(paymentRecord);
        await _repository.SaveChangesAsync();

        return new PaymentResponseDto(
            TransactionId: paymentRecord.Id,
            Status: paymentRecord.Status.ToString(),
            ProcessedAt: paymentRecord.ProcessedAt
        );
    }
}
