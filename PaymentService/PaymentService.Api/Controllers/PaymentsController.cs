// Archivo: Controllers/PaymentsController.cs
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Commands;
using PaymentService.Application.DTOs;

namespace PaymentService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly ISender _sender;

    public PaymentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("process")]
    public async Task<ActionResult<PaymentResponseDto>> ProcessPayment([FromBody] PaymentRequestDto request)
    {
        // Mapeamos el DTO de entrada al Comando
        var command = new ProcessPaymentCommand(request.OrderId, request.Amount);
        
        var response = await _sender.Send(command);
        
        return Ok(response);
    }
}