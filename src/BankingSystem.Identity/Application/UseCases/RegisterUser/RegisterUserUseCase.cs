using Microsoft.Extensions.Logging;

using BankingSystem.Identity.Domain.Common;
using BankingSystem.Identity.Domain.Entities;
using BankingSystem.Identity.Domain.Repositories;

using BankingSystem.Identity.Application.Interfaces;

namespace BankingSystem.Identity.Application.Users.RegisterUser;

public class RegisterUserUseCase : IRegisterUserUseCase
{
    private readonly IIdentityUserRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<RegisterUserUseCase> _logger;

    /** Se inyectan las dependencias el repositorio, el hasher y el logger **/
    public RegisterUserUseCase(IIdentityUserRepository repository, IPasswordHasher passwordHasher,ILogger<RegisterUserUseCase> logger)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Result<RegisterUserResult>> execute(RegisterUserCommand body,CancellationToken cancellationToken = default)
    {
        /** Se verifica si el correo electrónico ya está registrado **/ 
        var existingUserResult = await _repository.GetByEmailAsync( body.Email);

        if (existingUserResult.IsSuccess)
        {
            _logger.LogWarning(IdentityErrors.RegisterUserAlreadyExists, body.Email);
            return Result<RegisterUserResult>.Failure(IdentityErrors.UserAlreadyExists);
        }

        /** Se valida la seguridad de la contraseña en texto plano **/
        var passwordValidationResult = BankingSystem.Identity.Domain.Validators.IdentityUserValidator.ValidateRawPassword(body.Password);
        if (!passwordValidationResult.IsSuccess)
        {
            _logger.LogWarning(IdentityErrors.RegisterUserInvalidPassword);
            return Result<RegisterUserResult>.Failure(passwordValidationResult.Error);
        }

        /** Se hashea la contraseña proporcionada por el usuario **/
        string hashedPassword = _passwordHasher.Hash(body.Password);

        /** Se crea la entidad del nuevo usuario con la contraseña segura **/
        var userResult = IdentityUser.Create(body.Email, hashedPassword,body.FullName); 

        /** Se verifica si la creación del usuario fue exitosa **/ 
        if (!userResult.IsSuccess)
        {
            _logger.LogWarning(IdentityErrors.RegisterUserCreationFailed, userResult.Error.Code);
            return Result<RegisterUserResult>.Failure(userResult.Error);
        }

        var user = userResult.Value;

        /** Se envia el nuevo usuario a la base de datos **/
        var saveResult = await _repository.AddAsync(user);
        _logger.LogInformation(IdentityErrors.RegisterUserSuccess, user.Id);

        var response = new RegisterUserResult(user.Id, user.FullName, user.Email, user.CreatedAt);

        /** Se retorna el resultado de la creacion **/
        return Result<RegisterUserResult>.Success(response);
    }
}