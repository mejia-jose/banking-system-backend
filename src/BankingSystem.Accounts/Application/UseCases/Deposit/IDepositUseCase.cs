using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Application.UseCases.Deposit;

public interface IDepositUseCase
{
    Task<Result<DepositResult>> ExecuteAsync(DepositCommand body, Guid userId, CancellationToken cancellationToken = default);
}
