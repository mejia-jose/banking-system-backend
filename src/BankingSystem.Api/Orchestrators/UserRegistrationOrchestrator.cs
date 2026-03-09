using System.Transactions;
using BankingSystem.Identity.Application.Users.RegisterUser;
using BankingSystem.Accounts.Application.UseCases.OpenAccount;
using BankingSystem.Accounts.Domain.Common;

using BankingSystem.Identity.Application.Interfaces;

namespace BankingSystem.Api.Orchestrators;

/** 
 * Orquestador diseñado a nivel de API para coordinar casos de uso entre módulos distintos.
 * Garantiza que la creación del Usuario (Identity) y la Cuenta Bancaria (Accounts)
 * se ejecute dentro de una transacción única (ACID).
 **/
public class UserRegistrationOrchestrator : IUserRegistrationOrchestrator
{
    private readonly IRegisterUserUseCase _registerUserUseCase;
    private readonly IOpenAccountUseCase _openAccountUseCase;
    private readonly ILogger<UserRegistrationOrchestrator> _logger;

    public UserRegistrationOrchestrator(
        IRegisterUserUseCase registerUserUseCase,
        IOpenAccountUseCase openAccountUseCase,
        ILogger<UserRegistrationOrchestrator> logger)
    {
        _registerUserUseCase = registerUserUseCase;
        _openAccountUseCase = openAccountUseCase;
        _logger = logger;
    }

    public async Task<BankingSystem.Identity.Domain.Common.Result<RegisterUserResult>> RegisterUserAndOpenAccountAsync(
        RegisterUserCommand registerCommand, 
        CancellationToken cancellationToken = default)
    {
        // Creamos un TransactionScope Asíncrono.
        // Esto envuelve automáticamente cualquier conexión a la BD que se abra dentro usando Entity Framework.
        using var transactionScope = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);

        try
        {
            /** 1. Llamada al Módulo de Identity para Registrar al Usuario **/
            _logger.LogInformation("Iniciando orquestación de registro para {Email}", registerCommand.Email);
            var registerResult = await _registerUserUseCase.execute(registerCommand, cancellationToken);
            
            if (!registerResult.IsSuccess)
            {
                return registerResult; // Si falla la validación del usuario, salimos.
            }

            var user = registerResult.Value;

            var openAccountCommand = new OpenAccountCommand(
                UserId: user.Id, 
                InitialBalance: 0m // Según reglas de negocio, balance inicial puede ser 0
            );

            /** 2. Llamada al Módulo de Cuentas para Crear la Cuenta Bancaria **/
            _logger.LogInformation("Solicitando creación de cuenta bancaria para el usuario {UserId}", user.Id);
            
            // Reutilizamos el Result pattern de Accounts. Es diferente espacio de nombres, pero misma estructura.
            var accountResult = await _openAccountUseCase.execute(openAccountCommand, cancellationToken);

            if (!accountResult.IsSuccess)
            {
                _logger.LogWarning("Fallo al crear la cuenta para {Email}. Se revertirá la creación del usuario.", registerCommand.Email);
                // Si falla, mapeamos el error de Accounts al formato esperado de retorno
                return BankingSystem.Identity.Domain.Common.Result<RegisterUserResult>.Failure(
                    new BankingSystem.Identity.Domain.Common.Error(accountResult.Error.Code, accountResult.Error.Message)
                );
            }

            /** 3. Confirmamos la Transacción Global si ambos Casos de Uso pasaron bien **/
            transactionScope.Complete();
            
            _logger.LogInformation("Orquestación Finalizada: Usuario {UserId} y Cuenta {AccountNumber} insertados existosamente", user.Id, accountResult.Value.AccountNumber);
            
            return registerResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción crítica durante la orquestación de usuario-cuenta.");
            // Si hay excepción, el TransactionScope hará Rollback automático al destruirse.
            return BankingSystem.Identity.Domain.Common.Result<RegisterUserResult>.Failure(
                new BankingSystem.Identity.Domain.Common.Error("Orchestrator.Error", "A critical error occurred while creating user and account.")
            );
        }
    }
}
