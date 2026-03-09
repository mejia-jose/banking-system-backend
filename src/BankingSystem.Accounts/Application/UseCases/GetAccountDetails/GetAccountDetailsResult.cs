using BankingSystem.Accounts.Application.UseCases.GetHistory;

namespace BankingSystem.Accounts.Application.UseCases.GetAccountDetails;

/** DTO que representa los detalles completos de la cuenta para el dashboard **/
public record AccountDetails(
    string AccountNumber,
    decimal Balance,
    string Status,
    IEnumerable<TransactionDto> RecentTransactions
);

public record GetAccountDetailsResult(AccountDetails Details);
