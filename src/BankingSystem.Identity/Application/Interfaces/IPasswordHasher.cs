namespace BankingSystem.Identity.Application.Interfaces;

/** Interfaz para hashear y verificar contraseñas **/ 
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
