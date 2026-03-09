using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using BankingSystem.Identity.Infrastructure.Security;
using BankingSystem.Identity.Application.Users.RegisterUser;
using BankingSystem.Identity.Application.Users.LoginUser;
using BankingSystem.Identity.Infrastructure.Persistence;
using BankingSystem.Identity.Domain.Repositories;
using BankingSystem.Identity.Infrastructure.Persistence.Repositories;
using BankingSystem.Identity.Application.Interfaces;

public static class DependencyInjection
{
    public static IServiceCollection AddContextModuleIdentity(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .UseSnakeCaseNamingConvention()
        );

        /** Se inyectan el repositorio de usuarios, interfaces de seguridad y el proveedor de JWT **/
        services.AddScoped<IIdentityUserRepository, IdentityUserRepository>();
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<IJwtProvider, JwtProvider>();

        /** Se inyectan los casos de uso para el controlador **/
        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<LoginUserUseCase>();

        return services;
    }
}