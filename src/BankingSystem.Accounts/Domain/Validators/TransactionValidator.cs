using BankingSystem.Accounts.Domain.Errors;
using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Domain.Validators;

/** Clase estática responsable de centralizar las validaciones de transacciones **/
public static class TransactionValidator
{
    /** Valida montos para transacciones genéricas **/
    public static Result ValidateTransactionAmount(decimal amount)
    {
        if (amount <= 0)
        {
            return Result.Failure(TransactionErrors.InvalidAmount);
        }
        return Result.Success();
    }
}
