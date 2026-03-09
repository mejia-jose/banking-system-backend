using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Entities;
using BankingSystem.Accounts.Domain.Errors;
using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Infrastructure.Persistence;

namespace BankingSystem.Accounts.Infrastructure.Repositories;

/** Implementación del repositorio de transacciones utilizando Entity Framework Core **/
public class TransactionRepository : ITransactionRepository
{
    private readonly AccountsDbContext _dbContext;
    private readonly ILogger<TransactionRepository> _logger;

    public TransactionRepository(AccountsDbContext dbContext, ILogger<TransactionRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /** Almacena un registro histórico de transacción **/
    public async Task<Result> CreateAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.Transactions.AddAsync(transaction, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.TransactionRepoCreateError);
            return Result.Failure(TransactionErrors.DatabaseError);
        }
    }

    /** Consulta el historial de transacciones ordenado descendente por fecha **/
    public async Task<Result<IEnumerable<Transaction>>> GetHistoryByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var transactions = await _dbContext.Transactions
                .Where(t => _dbContext.Accounts.Any(a => a.Id == t.AccountId && a.UserId == userId))
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<Transaction>>.Success(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, AccountErrors.TransactionRepoGetHistoryError, userId);
            return Result<IEnumerable<Transaction>>.Failure(TransactionErrors.DatabaseError);
        }
    }

    /** Prepara una transacción para ser guardada (sin persistir aún) **/
    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        await _dbContext.Transactions.AddAsync(transaction, cancellationToken);
    }
}