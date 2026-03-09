using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Application.UseCases.GetAccountDetails;

/** Interfaz para el caso de uso de obtención de detalles de la cuenta **/
public interface IGetAccountDetailsUseCase
{
    Task<Result<GetAccountDetailsResult>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default);
}
