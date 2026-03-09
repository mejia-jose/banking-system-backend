using BankingSystem.Identity.Domain.Common;
using BankingSystem.Identity.Domain.Entities;

namespace BankingSystem.Identity.Domain.Repositories;

/** Interfaz que define el contrato del repositorio de IdentityUser **/
public interface IIdentityUserRepository
{
    Task<Result<IdentityUser>> GetByIdAsync(Guid id);
    Task<Result<IdentityUser>> GetByEmailAsync(string email);
    Task<Result> AddAsync(IdentityUser user);
    Task<Result> UpdateAsync(IdentityUser user);
}