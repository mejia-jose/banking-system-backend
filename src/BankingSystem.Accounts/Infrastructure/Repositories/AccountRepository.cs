using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Entities;
using BankingSystem.Accounts.Domain.Errors;
using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Infrastructure.Persistence;

namespace BankingSystem.Accounts.Infrastructure.Repositories;

/** Implementación del repositorio de cuentas utilizando Entity Framework Core **/
public class AccountRepository : IAccountRepository
{
    private readonly AccountsDbContext _dbContext;
    private readonly ILogger<AccountRepository> _logger;

    public AccountRepository(AccountsDbContext dbContext, ILogger<AccountRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /** Crea una nueva cuenta en la base de datos **/
    public async Task<Result> CreateAsync(Account account, CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.Accounts.AddAsync(account, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.AccountRepoCreateError);
            return Result.Failure(AccountErrors.DatabaseError);
        }
    }

    /** Busca una cuenta por medio del número de cuenta **/
    public async Task<Result<Account>> GetByAccountNumberAsync(string accountNumber, CancellationToken cancellationToken = default)
    {
        try
        {
            var account = await _dbContext.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber, cancellationToken);

            if (account is null)
            {
                return Result<Account>.Failure(AccountErrors.AccountByNumberNotFound(accountNumber));
            }

            return Result<Account>.Success(account);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.AccountRepoGetByNumberError, accountNumber);
            return Result<Account>.Failure(AccountErrors.DatabaseError);
        }
    }

    /** Busca una cuenta por el medio del ID del usuario **/
    public async Task<Result<Account>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var account = await _dbContext.Accounts
                .FirstOrDefaultAsync(a => a.UserId == userId, cancellationToken);

            if (account is null)
            {
                return Result<Account>.Failure(AccountErrors.AccountByUserIdNotFound(userId));
            }

            return Result<Account>.Success(account);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.AccountRepoGetByUserIdError, userId);
            return Result<Account>.Failure(AccountErrors.DatabaseError);
        }
    }

    /** Devuelve el saldo actual buscando la cuenta por medio del ID de usuario **/
    public async Task<Result<decimal>> GetBalanceByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var account = await _dbContext.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.UserId == userId, cancellationToken);

            if (account is null)
            {
                return Result<decimal>.Failure(AccountErrors.AccountByUserIdNotFound(userId));
            }

            return Result<decimal>.Success(account.Balance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.AccountRepoGetBalanceError, userId);
            return Result<decimal>.Failure(AccountErrors.DatabaseError);
        }
    }

    /** Actualiza la información de una cuenta existente **/
    public async Task<Result> UpdateAsync(Account account, CancellationToken cancellationToken = default)
    {
        try
        {
            _dbContext.Accounts.Update(account);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, AccountErrors.AccountRepoUpdateConcurrencyWarning, account.Id);
            return Result.Failure(AccountErrors.ConcurrencyError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.AccountRepoUpdateError);
            return Result.Failure(AccountErrors.DatabaseError);
        }
    }

    /** Realiza un depósito sumando al saldo de una cuenta **/
    public async Task<Result> DepositAsync(string accountNumber, decimal amount, CancellationToken cancellationToken = default)
    {
        try
        {
            /** Usamos ExecuteUpdateAsync para operaciones de base de datos masivas o directas por rendimiento (EF Core 7+)**/
            int affectedRows = await _dbContext.Accounts
                .Where(a => a.AccountNumber == accountNumber)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.Balance, a => a.Balance + amount), cancellationToken);

            if (affectedRows == 0)
            {
                return Result.Failure(AccountErrors.AccountForDepositNotFound(accountNumber));
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.AccountRepoDepositError, amount, accountNumber);
            return Result.Failure(AccountErrors.DatabaseError);
        }
    }

    /** Realiza la transferencia restando el valor a cuenta de origen y sumando el valor a cuenta destino **/
    public async Task<Result> TransferAsync(string sourceAccountNumber, string destinationAccountNumber, decimal amount, CancellationToken cancellationToken = default)
    {
       
        try
        {
            /** Consulta de las cuentas de detino y origen **/
            var sourceAccount = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == sourceAccountNumber, cancellationToken);
            var destAccount = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == destinationAccountNumber, cancellationToken);

            /** Validación de reglas de negocio en el Dominio **/
            if (sourceAccount is null || destAccount is null)
                return Result.Failure(AccountErrors.TransferAccountsNotFound);

            var debitResult = sourceAccount.Debit(amount);
            if (!debitResult.IsSuccess) return debitResult;

            var depositResult = destAccount.Deposit(amount);
            if (!depositResult.IsSuccess) return depositResult;

            _dbContext.Accounts.Update(sourceAccount);
            _dbContext.Accounts.Update(destAccount);
            
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, AccountErrors.AccountRepoTransferConcurrencyWarning, sourceAccountNumber, destinationAccountNumber);
            return Result.Failure(AccountErrors.ConcurrencyError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.AccountRepoTransferError, amount, sourceAccountNumber, destinationAccountNumber);
            return Result.Failure(AccountErrors.DatabaseError);
        }

    }

    /** Guarda todos los cambios pendientes en el contexto **/
    public async Task<Result> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, AccountErrors.AccountRepoSaveConcurrencyWarning);
            return Result.Failure(AccountErrors.ConcurrencyError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.AccountRepoSaveError);
            return Result.Failure(AccountErrors.DatabaseError);
        }
    }
}
