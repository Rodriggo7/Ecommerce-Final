// Archivo: ExternalServices/Payment/PaymentServiceClient.cs
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Application.Interfaces;
using ECommerce.Application.ExternalServices.Payment.DTOs;

namespace ECommerce.Infrastructure.ExternalServices.Payment;

public class PaymentServiceClient : IPaymentService
{
    private readonly HttpClient _httpClient;

    // Recibe el HttpClient inyectado automáticamente por la Factory
    public PaymentServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaymentResponseDto> ProcessPaymentAsync(PaymentRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            // Realiza el POST serializando automáticamente con System.Text.Json (via JsonContent)
            var response = await _httpClient.PostAsJsonAsync("api/payments/process", request, cancellationToken);

            // Si el código HTTP no es 2xx (ej. un 400 Bad Request por monto negativo)
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new Exception($"El servicio de pagos rechazó la solicitud: {errorContent}");
            }

            // Deserializa la respuesta exitosa
            var paymentResult = await response.Content.ReadFromJsonAsync<PaymentResponseDto>(cancellationToken: cancellationToken);
            
            return paymentResult ?? throw new Exception("No se pudo deserializar la respuesta del servicio de pagos.");
        }
        catch (HttpRequestException ex)
        {
            // REQUISITO PROFESOR: ¿Qué pasa si el servicio está caído?
            // Capturamos el error de red y lanzamos una excepción clara que capturará nuestro GlobalExceptionHandler
            throw new Exception("El servicio de pagos no se encuentra disponible en este momento. Intente más tarde.", ex);
        }
    }
}