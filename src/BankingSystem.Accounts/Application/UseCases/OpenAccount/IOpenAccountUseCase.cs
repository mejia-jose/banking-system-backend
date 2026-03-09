using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Application.UseCases.OpenAccount;

public interface IOpenAccountUseCase
{
    Task<Result<OpenAccountResult>> execute(OpenAccountCommand body, CancellationToken cancellationToken = default);
}
