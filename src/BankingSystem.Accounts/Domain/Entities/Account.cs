using BankingSystem.Accounts.Domain.Enums;
using BankingSystem.Accounts.Domain.Errors;
using BankingSystem.Accounts.Domain.Validators;
using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Domain.Entities;

/** Entidad de dominio que representa una cuenta bancaria **/
public class Account
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string AccountNumber { get; private set; }
    public decimal Balance { get; private set; }
    public AccountStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    /** Constructor privado para evitar instanciación directa sin validaciones **/
    private Account(Guid id, Guid userId, string accountNumber, decimal balance, AccountStatus status, DateTime createdAt)
    {
        Id = id;
        UserId = userId;
        AccountNumber = accountNumber;
        Balance = balance;
        Status = status;
        CreatedAt = createdAt;
    }

    public static Result<Account> Create(Guid userId, string accountNumber, decimal initialBalance = 0)
    {
        var validationResult = AccountValidator.ValidateInitialBalance(initialBalance);
        if (!validationResult.IsSuccess)
        {
            return Result<Account>.Failure(validationResult.Error);
        }

        var account = new Account(
            Guid.NewGuid(),
            userId,
            accountNumber,
            initialBalance,
            AccountStatus.Active,
            DateTime.UtcNow
        );

        return Result<Account>.Success(account);
    }

    /** Permite realizar un depósito en la cuenta **/
    public Result Deposit(decimal amount)
    {
        var validationResult = AccountValidator.ValidateDeposit(Status, amount);
        if (!validationResult.IsSuccess)
        {
            return Result.Failure(validationResult.Error);
        }

        Balance += amount;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }

    /** Permite debitar fondos de la cuenta **/
    public Result Debit(decimal amount)
    {
        if (Status != AccountStatus.Active)
            return Result.Failure(AccountErrors.AccountBlocked);

        if (Balance < amount)
            return Result.Failure(AccountErrors.InsufficientFunds);

        Balance -= amount;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }

    /** Permite cambiar el estado de la cuenta (Ej: bloquearla por fraude) **/
    public void ChangeStatus(AccountStatus newStatus)
    {
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
}
