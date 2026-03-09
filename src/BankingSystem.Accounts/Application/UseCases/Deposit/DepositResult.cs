namespace BankingSystem.Accounts.Application.UseCases.Deposit;

/** Dto para entregar los datos de salida cuando se hace un deposito **/
public record DepositResult(
    Guid TransactionId, 
    decimal NewBalance
);
