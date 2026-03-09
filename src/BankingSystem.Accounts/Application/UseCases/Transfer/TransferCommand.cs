using BankingSystem.Accounts.Domain.Enums;

namespace BankingSystem.Accounts.Application.UseCases.Transfer;

/** Comando inmutable para solicitar una transferencia entre cuentas **/
public record TransferCommand(
    string DestinationAccountNumber, 
    decimal Amount, 
    string IpAddress, 
    string UserAgent,
    string Description = "",
    Currency Currency = Currency.COP
);
