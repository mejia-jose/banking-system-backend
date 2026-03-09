using Microsoft.Extensions.Logging;

using BankingSystem.Identity.Domain.Common;
using BankingSystem.Identity.Domain.Repositories;
using BankingSystem.Identity.Application.Interfaces;

namespace BankingSystem.Identity.Application.Users.LoginUser;

/** Clase que implementa el caso de uso de login de usuario **/ 
public class LoginUserUseCase
{
    private readonly IIdentityUserRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    private readonly ILogger<LoginUserUseCase> _logger;

    public LoginUserUseCase(
        IIdentityUserRepository repository, 
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider,
        ILogger<LoginUserUseCase> logger)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _logger = logger;
    }

    /** Metodo que ejecuta el caso de uso de login de usuario **/ 
    public async Task<Result<LoginUserResult>> Execute(LoginUserCommand body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(IdentityErrors.LoginStarted, body.Email);

        /** Se busca el usuario por medio del correo electrónico **/ 
        var userResult = await _repository.GetByEmailAsync(body.Email);
        
        if (!userResult.IsSuccess)
        {
            _logger.LogWarning(IdentityErrors.LoginUserNotFound, body.Email);
            return Result<LoginUserResult>.Failure(IdentityErrors.UserNotFound);
        }

        var user = userResult.Value;

        /** Se verifica y se valida si la contraseña coincide **/
        bool isPasswordValid = _passwordHasher.Verify(body.Password, user.PasswordHash);

        if (!isPasswordValid)
        {
            _logger.LogWarning(IdentityErrors.LoginInvalidPassword, body.Email);
            return Result<LoginUserResult>.Failure(IdentityErrors.InvalidCredentials);
        }

        /** Se genera un nuevo SessionId para invalidar sesiones previas **/
        user.UpdateSession(Guid.NewGuid());
        await _repository.UpdateAsync(user);

        /** Se genera el token JWT **/ 
        string token = _jwtProvider.Generate(user);
        _logger.LogInformation(IdentityErrors.LoginSuccess, body.Email);

        var response = new LoginUserResult(token, true, user.Email, user.FullName);
        return Result<LoginUserResult>.Success(response);
    }
}
