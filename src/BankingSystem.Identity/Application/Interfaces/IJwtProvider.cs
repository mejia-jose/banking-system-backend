using BankingSystem.Identity.Domain.Entities;

namespace BankingSystem.Identity.Application.Interfaces;

/** Interfaz para la generación de tokens JWT **/
public interface IJwtProvider
{
    string Generate(IdentityUser user);
}
