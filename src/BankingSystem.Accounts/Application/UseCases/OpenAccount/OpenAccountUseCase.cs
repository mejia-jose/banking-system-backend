using Microsoft.Extensions.Logging;

using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Entities;
using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Domain.Errors;

namespace BankingSystem.Accounts.Application.UseCases.OpenAccount;

public class OpenAccountUseCase : IOpenAccountUseCase
{
    private readonly IAccountRepository _repository;
    private readonly ILogger<OpenAccountUseCase> _logger;

    /** Se inyectan las dependencias del repositorio y el logger **/
    public OpenAccountUseCase(IAccountRepository repository, ILogger<OpenAccountUseCase> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<OpenAccountResult>> execute(OpenAccountCommand body, CancellationToken cancellationToken = default)
    {
        var generatedAccountNumber = GenerateAccountNumber();

        /** Verificamos si el número de cuenta ya está registrado en el sistema **/
        var existingAccountResult = await _repository.GetByAccountNumberAsync(generatedAccountNumber, cancellationToken);
        if (existingAccountResult.IsSuccess)
        {
            _logger.LogWarning(AccountErrors.OpenAccountAlreadyExists, generatedAccountNumber);
            return Result<OpenAccountResult>.Failure(AccountErrors.AlreadyExists);
        }

        /** Creamos la entidad de cuenta aplicando las reglas de domino de saldo inicial **/
        var accountResult = Account.Create(body.UserId, generatedAccountNumber, body.InitialBalance);
        
        if (!accountResult.IsSuccess)
        {
            _logger.LogWarning(AccountErrors.OpenAccountCreationFailed, accountResult.Error.Code);
            return Result<OpenAccountResult>.Failure(accountResult.Error);
        }

        var account = accountResult.Value;

        /** Guardamos la cuenta en la base de datos a través del puerto (repositorio) **/
        var saveResult = await _repository.CreateAsync(account, cancellationToken);
        if (!saveResult.IsSuccess)
        {
            _logger.LogError(AccountErrors.OpenAccountPersistenceError, account.AccountNumber);
            return Result<OpenAccountResult>.Failure(saveResult.Error);
        }

        _logger.LogInformation(AccountErrors.OpenAccountSuccess, account.Id);

        var response = new OpenAccountResult(account.Id, account.AccountNumber, account.Balance, account.CreatedAt);

        /** Se retorna el resultado mapeado de la creación exitosa **/
        return Result<OpenAccountResult>.Success(response);
    }

    private string GenerateAccountNumber()
    {
        // Random gen para número de cuenta: "100" seguido de 7 dígitos aleatorios (ej: 1007421980)
        var random = new Random();
        return $"100{random.Next(1000000, 9999999)}";
    }
}
