using BankingSystem.Accounts.Domain.Errors;
using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Enums;

namespace BankingSystem.Accounts.Domain.Validators;

/** Clase estática responsable de centralizar las validaciones del dominio de cuentas **/
public static class AccountValidator
{
    /** Valida los requisitos para el balance inicial al crear una cuenta **/
    public static Result ValidateInitialBalance(decimal initialBalance)
    {
        if (initialBalance < 0)
        {
            return Result.Failure(AccountErrors.InvalidInitialBalance);
        }
        return Result.Success();
    }

    /** Valida el estado y el monto para poder depositar **/
    public static Result ValidateDeposit(AccountStatus status, decimal amount)
    {
        if (status == AccountStatus.Blocked)
            return Result.Failure(AccountErrors.AccountBlocked);

        if (status == AccountStatus.Inactive)
            return Result.Failure(AccountErrors.AccountInactive);

        if (amount <= 0)
            return Result.Failure(AccountErrors.InvalidDeposit);

        return Result.Success();
    }

}
