namespace ECommerce.Infrastructure;

using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ECommerce.Infrastructure.Security;

using ECommerce.Infrastructure.ExternalServices.Payment; 
using Microsoft.Extensions.Http.Resilience;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>(); // El hasher puede ser Singleton porque no guarda estado
        services.AddScoped<IJwtProvider, JwtProvider>();

        var paymentServiceUrl = configuration["PaymentServiceSettings:BaseUrl"] 
            ?? throw new InvalidOperationException("La URL del PaymentService no está configurada.");

        services.AddHttpClient<IPaymentService, PaymentServiceClient>(client =>
        {
            client.BaseAddress = new Uri(paymentServiceUrl);
            client.Timeout = TimeSpan.FromSeconds(5); // Timeout de 5 segundos
        })
        .AddStandardResilienceHandler();

        return services;
    }
}
