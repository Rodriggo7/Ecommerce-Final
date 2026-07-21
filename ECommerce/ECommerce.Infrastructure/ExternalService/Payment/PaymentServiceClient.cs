using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Application.Interfaces;
using ECommerce.Application.ExternalServices.Payment.DTOs;

namespace ECommerce.Infrastructure.ExternalServices.Payment;

public class PaymentServiceClient : IPaymentService
{
    private readonly HttpClient _httpClient;

    public PaymentServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaymentResponseDto> ProcessPaymentAsync(PaymentRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/payments/process", request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new Exception($"El servicio de pagos rechazó la solicitud: {errorContent}");
            }

            var paymentResult = await response.Content.ReadFromJsonAsync<PaymentResponseDto>(cancellationToken: cancellationToken);
            
            return paymentResult ?? throw new Exception("No se pudo deserializar la respuesta del servicio de pagos.");
        }
        catch (HttpRequestException ex)
        {
            // Traduce errores de red en una excepción de indisponibilidad del servicio de pagos.
            throw new Exception("El servicio de pagos no se encuentra disponible en este momento. Intente más tarde.", ex);
        }
    }
}
