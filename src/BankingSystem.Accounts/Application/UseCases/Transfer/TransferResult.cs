namespace BankingSystem.Accounts.Application.UseCases.Transfer;

/** Resultado inmutable tras una transferencia exitosa **/
public record TransferResult(
    Guid OutboundTransactionId, 
    Guid InboundTransactionId,
    decimal NewSourceBalance
);
