using BankingSystem.Accounts.Domain.Enums;
using BankingSystem.Accounts.Domain.Errors;
using BankingSystem.Accounts.Domain.Validators;
using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Domain.Entities;

/** Entidad que refleja el registro histórico y la auditoría de un movimiento en una cuenta **/
public class Transaction
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public decimal PreviousBalance { get; private set; }
    public decimal NewBalance { get; private set; }
    public string Description { get; private set; }
    public Currency Currency { get; private set; }
    
    /** Auditoría **/
    public string IpAddress { get; private set; }
    public string UserAgent { get; private set; }

    /** Información de Transferencia  **/
    public Guid? TargetUserId { get; private set; }
    public string? TargetAccountNumber { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Transaction(
        Guid id, 
        Guid accountId, 
        TransactionType type, 
        decimal amount, 
        decimal previousBalance, 
        decimal newBalance, 
        string description,
        Currency currency,
        string ipAddress, 
        string userAgent, 
        Guid? targetUserId, 
        string? targetAccountNumber, 
        DateTime createdAt)
    {
        Id = id;
        AccountId = accountId;
        Type = type;
        Amount = amount;
        PreviousBalance = previousBalance;
        NewBalance = newBalance;
        Description = description;
        Currency = currency;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        TargetUserId = targetUserId;
        TargetAccountNumber = targetAccountNumber;
        CreatedAt = createdAt;
    }

    /** Permite crear el registro de un nuevo movimiento con toda la trazabilidad **/
    public static Result<Transaction> Create(
        Guid accountId, 
        TransactionType type, 
        decimal amount, 
        decimal previousBalance, 
        decimal newBalance, 
        string ipAddress, 
        string userAgent, 
        string description = "",
        Currency currency = Currency.COP,
        Guid? targetUserId = null, 
        string? targetAccountNumber = null)
    {
        var validationResult = TransactionValidator.ValidateTransactionAmount(amount);
        if (!validationResult.IsSuccess)
        {
            return Result<Transaction>.Failure(validationResult.Error);
        }

        var transaction = new Transaction(
            Guid.NewGuid(),
            accountId,
            type,
            amount,
            previousBalance,
            newBalance,
            description,
            currency,
            ipAddress,
            userAgent,
            targetUserId,
            targetAccountNumber,
            DateTime.UtcNow
        );

        return Result<Transaction>.Success(transaction);
    }
}
