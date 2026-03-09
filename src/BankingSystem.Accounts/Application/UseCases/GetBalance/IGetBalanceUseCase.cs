using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Application.UseCases.GetBalance;

public interface IGetBalanceUseCase
{
    Task<Result<GetBalanceResult>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default);
}
