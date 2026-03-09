using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using BankingSystem.Accounts.Infrastructure.Persistence;

using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Infrastructure.Repositories;
using BankingSystem.Accounts.Application.UseCases.OpenAccount;
using BankingSystem.Accounts.Application.UseCases.Deposit;
using BankingSystem.Accounts.Application.UseCases.Transfer;
using BankingSystem.Accounts.Application.UseCases.GetBalance;
using BankingSystem.Accounts.Application.UseCases.GetHistory;
using BankingSystem.Accounts.Application.UseCases.GetAccountDetails;

namespace BankingSystem.Accounts.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddContextModuleAccounts(this IServiceCollection services, IConfiguration configuration)
    {
        /** Configuración del contexto de Cuentas Bancarias **/
        services.AddDbContext<AccountsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
            .UseSnakeCaseNamingConvention()
        );

        /** Se inyectan los repositorios **/
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();

        /** Se inyectan los casos de uso para los controladores de Accounts **/
        services.AddScoped<IOpenAccountUseCase, OpenAccountUseCase>();
        services.AddScoped<IDepositUseCase, DepositUseCase>();
        services.AddScoped<ITransferUseCase, TransferUseCase>();
        services.AddScoped<IGetBalanceUseCase, GetBalanceUseCase>();
        services.AddScoped<IGetHistoryUseCase, GetHistoryUseCase>();
        services.AddScoped<IGetAccountDetailsUseCase, GetAccountDetailsUseCase>();

        return services;
    }
}
