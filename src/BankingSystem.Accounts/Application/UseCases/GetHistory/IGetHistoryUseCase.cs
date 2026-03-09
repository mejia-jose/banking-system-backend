using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Application.UseCases.GetHistory;

public interface IGetHistoryUseCase
{
    Task<Result<GetHistoryResult>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default);
}
