using BankingSystem.Identity.Application.Users.RegisterUser;
using BankingSystem.Identity.Domain.Common;

namespace BankingSystem.Identity.Application.Interfaces;

public interface IUserRegistrationOrchestrator
{
    Task<Result<RegisterUserResult>> RegisterUserAndOpenAccountAsync(
        RegisterUserCommand registerCommand, 
        CancellationToken cancellationToken = default);
}
