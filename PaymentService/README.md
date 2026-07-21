# PaymentService - Clean Architecture (.NET 8)

Microservicio de pagos del Trabajo Final Integrador de **Backend (Optativa II)**. Recibe una orden desde el e-commerce, evalúa una regla de negocio de pago y registra el resultado de la transacción.

## Tecnologías y herramientas

- **Framework:** .NET 8 / ASP.NET Core Web API
- **Arquitectura:** Clean Architecture
- **Patrón de aplicación:** CQRS con MediatR
- **Persistencia:** Entity Framework Core InMemory
- **Documentación de API:** Swagger

## Estructura del proyecto

El servicio se organiza en cuatro proyectos:

1. **`PaymentService.Domain`:** entidades, value objects, enumeraciones, excepciones y reglas de negocio. No depende de las demás capas.
2. **`PaymentService.Application`:** comandos de MediatR, handlers, DTOs e interfaces de persistencia. Depende de Domain.
3. **`PaymentService.Infrastructure`:** implementación del repositorio y `DbContext` de EF Core. Depende de Application.
4. **`PaymentService.Api`:** controllers HTTP, configuración de dependencias, middleware de excepciones y Swagger.

## Regla de negocio

Al procesar un pago, el servicio valida primero que el monto sea mayor que cero.

- Si `amount < 100000`, el pago queda con estado **`Approved`**.
- Si `amount >= 100000`, el pago queda con estado **`Rejected`**.
- Si `amount <= 0`, la solicitud se rechaza con HTTP `400 Bad Request`.

La regla de aprobación/rechazo está centralizada en la entidad `PaymentRecord`, mediante el método `PaymentRecord.Create`.

## Persistencia

Para simplificar el alcance del microservicio, se utiliza la base de datos en memoria de Entity Framework Core (`UseInMemoryDatabase`).

Esto permite persistir transacciones mientras la aplicación está en ejecución, pero los datos se pierden al reiniciar el servicio. Por esa razón no se generan ni aplican migraciones en este proyecto.

## Requisitos previos

- .NET SDK 8.0 o superior.

## Instalación y ejecución

Desde la carpeta raíz del repositorio:

```bash
dotnet restore PaymentService/PaymentService.sln
dotnet run --project PaymentService/PaymentService.Api
```

El perfil HTTP configurado inicia el servicio en:

```text
http://localhost:5005
```

En ambiente `Development`, Swagger queda disponible en:

```text
http://localhost:5005/swagger
```

## Endpoint de procesamiento

### `POST /api/payments/process`

Recibe el identificador de la orden y el monto total.

Solicitud:

```json
{
  "orderId": "11111111-1111-1111-1111-111111111111",
  "amount": 50000
}
```

Respuesta exitosa:

```json
{
  "transactionId": "22222222-2222-2222-2222-222222222222",
  "status": "Approved",
  "processedAt": "2026-07-21T12:00:00Z"
}
```

Ejemplo de pago rechazado:

```json
{
  "transactionId": "22222222-2222-2222-2222-222222222222",
  "status": "Rejected",
  "processedAt": "2026-07-21T12:00:00Z"
}
```

Si el monto es cero o negativo, la API responde HTTP `400` con un objeto `ProblemDetails` que explica la validación incumplida.

## Integración con ECommerce

El e-commerce consume este servicio mediante un cliente HTTP tipado registrado con `IHttpClientFactory`. La URL se configura en `ECommerce.Api/appsettings.json`:

```json
{
  "PaymentServiceSettings": {
    "BaseUrl": "http://localhost:5005/"
  }
}
```

Flujo completo:

1. Un usuario autenticado crea una orden en el e-commerce.
2. El e-commerce calcula el total y envía `{ orderId, amount }` a `POST /api/payments/process`.
3. PaymentService responde el estado y el identificador de transacción.
4. El e-commerce marca la orden como `Paid` si el estado es `Approved`, o como `PaymentRejected` si es `Rejected`.
5. Si el servicio no está disponible, el e-commerce registra la orden como `PaymentFailed`.

Para probar el flujo completo, iniciar primero `PaymentService` en el puerto `5005` y luego iniciar el proyecto `ECommerce`.
