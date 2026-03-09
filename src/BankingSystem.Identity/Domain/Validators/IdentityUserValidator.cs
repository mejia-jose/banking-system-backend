using System.Text.RegularExpressions;

using BankingSystem.Identity.Domain.Common;

namespace BankingSystem.Identity.Domain.Validators;

/** Clase que contiene los validadores de IdentityUser **/
public static class IdentityUserValidator
{
    /** Método para validar la contraseña cruda antes de ser hasheada **/
    public static Result ValidateRawPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return Result.Failure(IdentityErrors.PasswordRequired);

        // Al menos 8 caracteres, una mayúscula, una minúscula y un número
        if (password.Length < 8 || 
            !Regex.IsMatch(password, @"[A-Z]") || 
            !Regex.IsMatch(password, @"[a-z]") || 
            !Regex.IsMatch(password, @"[0-9]"))
        {
            return Result.Failure(IdentityErrors.PasswordInvalid);
        }

        return Result.Success();
    }
    /** Metodo que permite validar cada uno los atributos de IdentityUser **/
    public static Result Validate(string email, string passwordHash, string fullName)
    {
        var EmailResult = ValidateEmail(email);
        var PasswordResult = ValidatePasswordHash(passwordHash);
        var FullNameResult = ValidateFullName(fullName);

        if(!EmailResult.IsSuccess)
            return EmailResult;

        if(!PasswordResult.IsSuccess)
            return PasswordResult;

        if(!FullNameResult.IsSuccess)
            return FullNameResult;

        return Result.Success();
    }

    private static Result ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
           return Result.Failure(IdentityErrors.EmailRequired);

        if(!email.Contains("@"))
            return Result.Failure(IdentityErrors.EmailInvalid);
        
        return Result.Success();
    }

    private static Result ValidatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            return Result.Failure(IdentityErrors.PasswordRequired);
        
        return Result.Success();
    }

    private static Result ValidateFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length < 3)
            return Result.Failure(IdentityErrors.FullNameRequired);
        
        return Result.Success();
    }
}