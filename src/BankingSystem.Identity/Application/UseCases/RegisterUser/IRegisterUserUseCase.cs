using BankingSystem.Identity.Domain.Common;

namespace BankingSystem.Identity.Application.Users.RegisterUser;

public interface IRegisterUserUseCase
{
    Task<Result<RegisterUserResult>> execute(RegisterUserCommand body, CancellationToken cancellationToken = default);
}
