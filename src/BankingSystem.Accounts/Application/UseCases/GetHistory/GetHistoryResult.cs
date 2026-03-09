namespace BankingSystem.Accounts.Application.UseCases.GetHistory;

public record TransactionDto(Guid Id, string Type, decimal Amount, decimal PreviousBalance, decimal NewBalance, string Description, string Currency, DateTime CreatedAt, Guid? TargetUserId = null, string? TargetAccountNumber = null, bool IsCredit = false);

public record GetHistoryResult(IEnumerable<TransactionDto> Transactions);
