using BankingSystem.Accounts.Domain.Enums;

namespace BankingSystem.Accounts.Application.UseCases.Deposit;

/** Dto para los datos de entrada para un depósito en una cuenta **/
public record DepositCommand(
    string AccountNumber, 
    decimal Amount, 
    string IpAddress, 
    string UserAgent,
    string Description = "",
    Currency Currency = Currency.COP
);
