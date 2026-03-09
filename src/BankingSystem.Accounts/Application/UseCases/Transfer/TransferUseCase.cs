using Microsoft.Extensions.Logging;
using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Entities;
using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Domain.Enums;
using BankingSystem.Accounts.Domain.Errors;

namespace BankingSystem.Accounts.Application.UseCases.Transfer;

public class TransferUseCase : ITransferUseCase
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ILogger<TransferUseCase> _logger;

    public TransferUseCase(IAccountRepository accountRepository, ITransactionRepository transactionRepository, ILogger<TransferUseCase> logger)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _logger = logger;
    }

    public async Task<Result<TransferResult>> ExecuteAsync(TransferCommand body, Guid userId, CancellationToken cancellationToken = default)
    {
        /** Se consulta y se obtiene la cuenta de origen del usuario autenticado **/ 
        var sourceAccountResult = await _accountRepository.GetByUserIdAsync(userId, cancellationToken);
        if (!sourceAccountResult.IsSuccess)
        {
            _logger.LogWarning(TransactionErrors.TransferSourceNotFound, userId);
            return Result<TransferResult>.Failure(AccountErrors.AccountByUserIdNotFound(userId));
        }

        var sourceAccount = sourceAccountResult.Value;
        /** Se valida que la cuenta de origen no sea la misma que la de destino **/ 
        if (sourceAccount.AccountNumber == body.DestinationAccountNumber)
        {
            _logger.LogWarning(TransactionErrors.LogTransferSameAccount, sourceAccount.AccountNumber);
            return Result<TransferResult>.Failure(TransactionErrors.TransferSameAccount);
        }

        /** Se consulta y se obtiene la cuenta de destino **/ 
        var destAccountResult = await _accountRepository.GetByAccountNumberAsync(body.DestinationAccountNumber, cancellationToken);

        if (!destAccountResult.IsSuccess)
        {
            _logger.LogWarning(TransactionErrors.TransferDestNotFound, body.DestinationAccountNumber);
            return Result<TransferResult>.Failure(TransactionErrors.TransferNotFound);
        }

        var destAccount = destAccountResult.Value;
        
        decimal sourceOldBalance = sourceAccount.Balance;
        decimal destOldBalance = destAccount.Balance;

        /** Se valida que las cuentas se encuentren activas **/ 
        if (sourceAccount.Status != AccountStatus.Active || destAccount.Status != AccountStatus.Active)
        {
             return Result<TransferResult>.Failure(AccountErrors.AccountInactive);
        }
        
        /** Se valida que la cuenta de origen tenga fondos suficientes para la transferencia **/ 
        if (sourceAccount.Balance < body.Amount)
        {
            return Result<TransferResult>.Failure(AccountErrors.InsufficientFunds);
        }
        
        /** Operamos en memoria (Lógica de Dominio) **/ 
        var debitResult = sourceAccount.Debit(body.Amount);
        var depositResult = destAccount.Deposit(body.Amount);

        if (!debitResult.IsSuccess) return Result<TransferResult>.Failure(debitResult.Error);
        if (!depositResult.IsSuccess) return Result<TransferResult>.Failure(depositResult.Error);

        /** Generamos el registro inmutable de la transacción Saliente **/
        var txOutResult = Transaction.Create(
            sourceAccount.Id,
            TransactionType.Transfer,
            body.Amount,
            sourceOldBalance,
            sourceAccount.Balance,
            body.IpAddress,
            body.UserAgent,
            body.Description,
            body.Currency,
            destAccount.UserId,
            destAccount.AccountNumber
        );

        /** Generamos el registro inmutable de la transacción Entrante **/
        var txInResult = Transaction.Create(
            destAccount.Id,
            TransactionType.Transfer,
            body.Amount,
            destOldBalance,
            destAccount.Balance,
            body.IpAddress,
            body.UserAgent,
            $"Recibido de: {sourceAccount.AccountNumber}. {body.Description}",
            body.Currency,
            sourceAccount.UserId,
            sourceAccount.AccountNumber
        );

        if (!txOutResult.IsSuccess || !txInResult.IsSuccess)
        {
             _logger.LogError(TransactionErrors.TransferEntityError, sourceAccount.AccountNumber, body.DestinationAccountNumber);
             return Result<TransferResult>.Failure(TransactionErrors.DatabaseError); 
        }

        var txOut = txOutResult.Value;
        var txIn = txInResult.Value;

        /** Agregamos todo al rastreador de cambios **/   
        await _transactionRepository.AddAsync(txOut, cancellationToken);
        await _transactionRepository.AddAsync(txIn, cancellationToken);
        
        /** Notificamos explícitamente los cambios de las cuentas para asegurar el Tracking **/ 
        await _accountRepository.UpdateAsync(sourceAccount, cancellationToken);
        await _accountRepository.UpdateAsync(destAccount, cancellationToken);

        /** Guardamos todo en una sola operación atómica **/ 
        var saveResult = await _accountRepository.SaveChangesAsync(cancellationToken);
        
        if (!saveResult.IsSuccess)
        {
            return Result<TransferResult>.Failure(saveResult.Error);
        }

        _logger.LogInformation(TransactionErrors.TransferSuccess, body.Amount, sourceAccount.AccountNumber, body.DestinationAccountNumber);

        var response = new TransferResult(txOut.Id, txIn.Id, sourceAccount.Balance);
        return Result<TransferResult>.Success(response);
    }
}
