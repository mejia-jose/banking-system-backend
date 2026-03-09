using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Entities;

namespace BankingSystem.Accounts.Domain.Ports;

/** Interfaz que define las operaciones para persistir y consultar el historial de transacciones **/
public interface ITransactionRepository
{
    /** Guarda un nuevo registro histórico de transacción en la base de datos **/
    Task<Result> CreateAsync(Transaction transaction, CancellationToken cancellationToken = default);

    /** Prepara una transacción para ser guardada (sin persistir aún) **/
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);

    /** Obtiene el historial completo de transacciones asociadas a un usuario **/
    Task<Result<IEnumerable<Transaction>>> GetHistoryByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
