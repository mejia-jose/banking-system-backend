using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Entities;

namespace BankingSystem.Accounts.Domain.Ports;

/** Interfaz que define las operaciones para gestionar las cuentas bancarias en la base de datos **/
public interface IAccountRepository
{
    /** Crea una nueva cuenta en el sistema de almacenamiento **/
    Task<Result> CreateAsync(Account account, CancellationToken cancellationToken = default);

    /** Busca una cuenta específica usando su número de cuenta único **/
    Task<Result<Account>> GetByAccountNumberAsync(string accountNumber, CancellationToken cancellationToken = default);

    /** Busca una cuenta asociada a un usuario específico **/
    Task<Result<Account>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /** Obtiene el saldo actual de una cuenta basándose en el ID del usuario **/
    Task<Result<decimal>> GetBalanceByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /** Actualiza el estado o saldo de una cuenta existente **/
    Task<Result> UpdateAsync(Account account, CancellationToken cancellationToken = default);

    /** Realiza un depósito en una cuenta específica **/
    Task<Result> DepositAsync(string accountNumber, decimal amount, CancellationToken cancellationToken = default);

    /** Transfiere un monto de una cuenta origen a una cuenta destino **/
    Task<Result> TransferAsync(string sourceAccountNumber, string destinationAccountNumber, decimal amount, CancellationToken cancellationToken = default);

    /** Guarda todos los cambios pendientes en el contexto (Unit of Work) **/
    Task<Result> SaveChangesAsync(CancellationToken cancellationToken = default);
}
