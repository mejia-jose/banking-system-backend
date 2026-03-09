using BCrypt.Net;

using BankingSystem.Identity.Application.Interfaces;

namespace BankingSystem.Identity.Infrastructure.Security;

/** Implementación de la interfaz IPasswordHasher para hashear y verificar contraseñas **/ 
public class BCryptPasswordHasher : IPasswordHasher
{
    /** Permite aplicar un hash a la contraseña proporcionada por el usuario **/
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.EnhancedHashPassword(password);
    }

    /** Permite verificar si la contraseña proporcionada coincide con el hash almacenado **/
    public bool Verify(string password, string passwordHash)
    {
        return BCrypt.Net.BCrypt.EnhancedVerify(password, passwordHash);
    }
}
