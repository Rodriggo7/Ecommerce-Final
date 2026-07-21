namespace ECommerce.Api.Middleware;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;

using ECommerce.Domain.Exceptions;
using ECommerce.Application.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = new ProblemDetails
        {
            Instance = httpContext.Request.Path
        };

        // 1. Manejo de Errores de Validación (FluentValidation) -> 400 Bad Request
        if (exception is ValidationException fluentException)
        {
            problemDetails.Title = "Error de Validación";
            problemDetails.Status = StatusCodes.Status400BadRequest;
            problemDetails.Detail = "Se encontraron uno o más errores de validación en la petición.";
            problemDetails.Extensions["errors"] = fluentException.Errors
                .Select(e => new { e.PropertyName, e.ErrorMessage });
        }
        // 2. Manejo de Recursos No Encontrados (Dominio) -> 404 Not Found
        else if (exception is ProductNotFoundException || exception is UserNotFoundException)
        {
            problemDetails.Title = "Recurso no encontrado";
            problemDetails.Status = StatusCodes.Status404NotFound;
            problemDetails.Detail = exception.Message;
        }
        // 3. Manejo de Reglas de Negocio Violadas (Dominio) -> 422 Unprocessable Entity
        else if (exception is InsufficientStockException)
        {
            problemDetails.Title = "Regla de negocio violada";
            problemDetails.Status = StatusCodes.Status422UnprocessableEntity;
            problemDetails.Detail = exception.Message; // Mostrará tu mensaje de "No hay stock..."
        }
        // 4. Manejo de Caídas de Servicios Externos (Application) -> 503 Service Unavailable
        else if (exception is PaymentServiceUnavailableException)
        {
            problemDetails.Title = "Servicio No Disponible";
            problemDetails.Status = StatusCodes.Status503ServiceUnavailable;
            problemDetails.Detail = exception.Message; // Mostrará el mensaje de que el pago falló
        }
        // 5. Soporte legacy para otras excepciones genéricas (opcional)
        else if (exception is ArgumentException || exception is InvalidOperationException)
        {
            problemDetails.Title = "Operación inválida";
            problemDetails.Status = StatusCodes.Status400BadRequest; 
            problemDetails.Detail = exception.Message;
        }
        // 6. Cualquier otro error no controlado (Bugs reales) -> 500 Internal Server Error
        else
        {
            problemDetails.Title = "Error interno del servidor";
            problemDetails.Status = StatusCodes.Status500InternalServerError;
            problemDetails.Detail = "Ha ocurrido un error inesperado. Por favor, contacte a soporte.";
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;
        httpContext.Response.ContentType = "application/problem+json"; // Estándar RFC 7807

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true; 
    }
}