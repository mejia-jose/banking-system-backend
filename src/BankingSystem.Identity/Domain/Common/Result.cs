using BankingSystem.Shared.Domain;

namespace BankingSystem.Identity.Domain.Common;

public class Result : BankingSystem.Shared.Domain.Result
{
    protected Result(bool isSuccess, BankingSystem.Shared.Domain.Error error) 
        : base(isSuccess, error) { }

    public static new Result Success() => new Result(true, BankingSystem.Shared.Domain.Error.None);
    public static new Result Failure(BankingSystem.Shared.Domain.Error error) => new Result(false, error);
}

public class Result<TValue> : BankingSystem.Shared.Domain.Result<TValue>
{
    protected Result(bool isSuccess, TValue? value, BankingSystem.Shared.Domain.Error error) 
        : base(isSuccess, value, error) { }

    public static new Result<TValue> Success(TValue value) => new Result<TValue>(true, value, BankingSystem.Shared.Domain.Error.None);
    public static new Result<TValue> Failure(BankingSystem.Shared.Domain.Error error) => new Result<TValue>(false, default!, error);

}