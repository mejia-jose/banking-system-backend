namespace BankingSystem.Accounts.Application.UseCases.OpenAccount;

public record OpenAccountResult(
    Guid AccountId, 
    string AccountNumber, 
    decimal Balance, 
    DateTime CreatedAt
);
