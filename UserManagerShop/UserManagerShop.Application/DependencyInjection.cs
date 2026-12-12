using Microsoft.Extensions.DependencyInjection;
using UserManagerShop.Application.Interfaces;
using UserManagerShop.Application.Services;

namespace UserManagerShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
