using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Application.UseCases.Transfer;

public interface ITransferUseCase
{
    Task<Result<TransferResult>> ExecuteAsync(TransferCommand body, Guid userId, CancellationToken cancellationToken = default);
}
