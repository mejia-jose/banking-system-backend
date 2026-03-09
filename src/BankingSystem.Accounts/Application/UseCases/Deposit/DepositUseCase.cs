using Microsoft.Extensions.Logging;
using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Entities;
using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Domain.Enums;
using BankingSystem.Accounts.Domain.Errors;

namespace BankingSystem.Accounts.Application.UseCases.Deposit;

public class DepositUseCase : IDepositUseCase
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ILogger<DepositUseCase> _logger;

    public DepositUseCase(IAccountRepository accountRepository, ITransactionRepository transactionRepository, ILogger<DepositUseCase> logger)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _logger = logger;
    }

    public async Task<Result<DepositResult>> ExecuteAsync(DepositCommand body, Guid userId, CancellationToken cancellationToken = default)
    {
        /** Se consulta la cuenta en base de datos **/
        var getAccountResult = await _accountRepository.GetByAccountNumberAsync(body.AccountNumber, cancellationToken);
        if (!getAccountResult.IsSuccess)
        {
            _logger.LogWarning(AccountErrors.DepositAccountNotFound, body.AccountNumber);
            return Result<DepositResult>.Failure(getAccountResult.Error);
        }

        var account = getAccountResult.Value;
        /** Se valida que el usuario sea quien dice ser **/
        if (account.UserId != userId)
        {
            _logger.LogWarning(AccountErrors.DepositSecurityWarning, userId, account.UserId);
            return Result<DepositResult>.Failure(AccountErrors.UnauthorizedAccess);
        }

        decimal previousBalance = account.Balance;

        /** Ejecutamos las reglas del dominio **/
        var domainResult = account.Deposit(body.Amount);
        if (!domainResult.IsSuccess)
        {
            _logger.LogWarning(AccountErrors.DepositInvalidAttempt, body.AccountNumber, domainResult.Error.Code);
            return Result<DepositResult>.Failure(domainResult.Error);
        }

        /**  Generamos el registro inmutable de la entidad transacción de auditoria **/
        var transactionResult = Transaction.Create(
            account.Id,
            TransactionType.Deposit,
            body.Amount,
            previousBalance,
            account.Balance,
            body.IpAddress,
            body.UserAgent,
            body.Description,
            body.Currency,
            targetUserId: null,
            targetAccountNumber: null
        );

        if (!transactionResult.IsSuccess)
        {
            _logger.LogError(AccountErrors.DepositTransactionEntityError, body.AccountNumber);
            return Result<DepositResult>.Failure(transactionResult.Error);
        }

        var transaction = transactionResult.Value;

        /** Se guarda el registro de la transacción en la base de datos **/
        var transactionSaveResult = await _transactionRepository.CreateAsync(transaction, cancellationToken);
        if (!transactionSaveResult.IsSuccess)
        {
            _logger.LogError(AccountErrors.DepositTransactionSaveError, body.AccountNumber);
            return Result<DepositResult>.Failure(transactionSaveResult.Error);
        }

        var accountUpdateResult = await _accountRepository.UpdateAsync(account, cancellationToken);
        if (!accountUpdateResult.IsSuccess)
        {
            _logger.LogError(AccountErrors.DepositCriticalUpdateError, body.AccountNumber);
            return Result<DepositResult>.Failure(accountUpdateResult.Error);
        }

        _logger.LogInformation(AccountErrors.DepositSuccessInfo, body.Amount, body.AccountNumber, transaction.Id);
        
        /** Se retorne el resultado **/
        var response = new DepositResult(transaction.Id, account.Balance);
        return Result<DepositResult>.Success(response);
    }
}
