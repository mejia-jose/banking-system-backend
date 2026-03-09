using BankingSystem.Shared.Domain;

namespace BankingSystem.Accounts.Domain.Common;

/** Permite encapsular el resultado de una acción para evitar el uso de excepciones en un flujo normal. **/
public class Result : BankingSystem.Shared.Domain.Result
{
    /** Construtor que permite crear un resultado exitoso o fallido para asegurar que solo se pueda crear a través de los métodos estáticos. **/
    protected Result(bool isSuccess, BankingSystem.Shared.Domain.Error error) 
        : base(isSuccess, error) { }

    /** Permite crear un estado de exito. **/
    public static new Result Success() => new Result(true, BankingSystem.Shared.Domain.Error.None);

    /** Permite crear un estado de falla. **/
    public static new Result Failure(BankingSystem.Shared.Domain.Error error) => new Result(false, error);
}

public class Result<TValue> : BankingSystem.Shared.Domain.Result<TValue>
{
    protected Result(bool isSuccess, TValue? value, BankingSystem.Shared.Domain.Error error) 
        : base(isSuccess, value, error) { }

    public static new Result<TValue> Success(TValue value) => new Result<TValue>(true, value, BankingSystem.Shared.Domain.Error.None);
    public static new Result<TValue> Failure(BankingSystem.Shared.Domain.Error error) => new Result<TValue>(false, default!, error);

}