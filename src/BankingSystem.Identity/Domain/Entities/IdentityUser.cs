using BankingSystem.Identity.Domain.Common;
using BankingSystem.Identity.Domain.Validators;

namespace BankingSystem.Identity.Domain.Entities;

public class IdentityUser
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string FullName { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid? CurrentSessionId { get; private set; }

    private IdentityUser(Guid id, string email, string passwordHash, string fullName)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        FullName = fullName;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    /** Metodo que permite validar el domnio de IdentityUser y crear una instancia de IdentityUser **/
    public static Result<IdentityUser> Create(string email, string passwordHash, string fullName)
    {
       var validationResult = IdentityUserValidator.Validate(email, passwordHash, fullName);

        if(!validationResult.IsSuccess)
           return Result<IdentityUser>.Failure(validationResult.Error);

        var user = new IdentityUser(Guid.NewGuid(), email, passwordHash, fullName);
        return Result<IdentityUser>.Success(user);
    }

    /** Actualiza el ID de la sesión actual invalidando la anterior **/
    public void UpdateSession(Guid sessionId)
    {
        CurrentSessionId = sessionId;
        UpdatedAt = DateTime.UtcNow;
    }
}