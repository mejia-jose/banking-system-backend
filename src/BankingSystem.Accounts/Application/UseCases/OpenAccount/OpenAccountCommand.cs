namespace BankingSystem.Accounts.Application.UseCases.OpenAccount;

/** Dto para los datos de entrada de crear cuenta **/
public record OpenAccountCommand(
    Guid UserId, 
    decimal InitialBalance
);
