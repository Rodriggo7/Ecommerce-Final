namespace ECommerce.Application.Features.Products.Commands.CreateProduct;

using MediatR;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, CreateProductResponse>
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    // Inyectamos la INTERFAZ, nunca la implementación de EF Core
    public CreateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(
            request.Name,
            request.Description,
            request.Price,
            request.Stock,
            request.CategoryId);

        // 2. Persistir a través del contrato
        await _repository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 3. Retornar el DTO/Record, NUNCA la entidad de dominio
        return new CreateProductResponse(product.Id, product.Name, product.Price);
    }
}
