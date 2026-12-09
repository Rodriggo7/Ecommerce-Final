namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

using MediatR;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Application.ExternalServices.Payment.DTOs;
using ECommerce.Application.Exceptions;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPaymentService _paymentService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IUserRepository userRepository,
        IPaymentService paymentService,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
        _paymentService = paymentService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (!await _userRepository.ExistsAsync(request.UserId, cancellationToken))
            throw new UserNotFoundException(request.UserId.ToString());

        var order = new Order(request.UserId);

        // 3. Orquestamos ítems (solo mutación en memoria; el commit ocurre al final)
        foreach (var itemDto in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(itemDto.ProductId, cancellationToken);
            if (product is null)
                throw new ProductNotFoundException(itemDto.ProductId);

            order.AddItem(product, itemDto.Quantity);
            await _productRepository.UpdateAsync(product, cancellationToken);
        }

        // ====================================================================
        // 4. INTEGRACIÓN CON EL SERVICIO DE PAGOS
        // ====================================================================
        bool paymentNetworkFailed = false;

        try
        {
            var paymentRequest = new PaymentRequestDto(order.Id, order.Total);

            var paymentResponse = await _paymentService.ProcessPaymentAsync(paymentRequest, cancellationToken);

            // Cambiamos el estado usando los métodos que agregamos a tu entidad Order
            if (paymentResponse.Status == "Approved")
            {
                order.MarkAsPaid();
            }
            else
            {
                order.MarkAsPaymentRejected();
            }
        }
        catch (Exception)
        {
            // Si el servicio está caído o falla la red, marcamos como fallida
            order.MarkAsPaymentFailed();
            paymentNetworkFailed = true;
        }

        await _orderRepository.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 6. Lanzamos el error solo si falló la red, para que GlobalExceptionHandler avise al cliente
        if (paymentNetworkFailed)
        {
            throw new PaymentServiceUnavailableException("La orden fue creada, pero el servicio de pagos no está disponible. Intente pagar más tarde.");
        }

        return order.Id;
    }
}
