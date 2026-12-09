namespace ECommerce.Application.Features.Users.Commands.RegisterUser;

using MediatR;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Application.DTOs;

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            throw new InvalidOperationException("Ya existe un usuario con este correo electrónico.");

        // 2. Encriptar la contraseña delegando a la infraestructura
        var hashedPassword = _passwordHasher.Hash(request.Password);

        var user = new User(request.Email, request.Name, hashedPassword);

        // Si el email es el maestro, lo ascendemos a Admin automáticamente
        if (request.Email.ToLower() == "admin@ecommerce.com")
        {
            user.AssignRole("Admin");
        }

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role
        };
    }
}
