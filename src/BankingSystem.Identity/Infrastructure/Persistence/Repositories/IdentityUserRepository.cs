using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using BankingSystem.Identity.Domain.Common;
using BankingSystem.Identity.Domain.Repositories;
using BankingSystem.Identity.Domain.Entities;

namespace BankingSystem.Identity.Infrastructure.Persistence.Repositories;

/** Clase que implementa el repositorio de IdentityUser **/
public class IdentityUserRepository : IIdentityUserRepository
{
    private readonly IdentityDbContext _context;
    private readonly ILogger<IdentityUserRepository> _logger;

    /** Constructor de la clase IdentityUserRepository **/
    public IdentityUserRepository(IdentityDbContext context, ILogger<IdentityUserRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /** Metodo que permite obtener un usuario por su id **/
    public async Task<Result<IdentityUser>> GetByIdAsync(Guid id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

        return user is null 
            ? Result<IdentityUser>.Failure(IdentityErrors.UserNotFound) 
            : Result<IdentityUser>.Success(user);
    }

    /** Metodo que permite obtener un usuario por su correo electronico **/
    public async Task<Result<IdentityUser>> GetByEmailAsync(string email)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        return user is null 
            ? Result<IdentityUser>.Failure(IdentityErrors.UserNotFound) 
            : Result<IdentityUser>.Success(user);
    }

    /** Metodo que permite agregar un usuario **/
    public async Task<Result> AddAsync(IdentityUser user)
    {
        try
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return Result.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, IdentityErrors.EmailDatabaseError, user.Email);
            return Result.Failure(IdentityErrors.DatabaseError);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, IdentityErrors.CriticalError);
            return Result.Failure(IdentityErrors.DatabaseError);
        }
    }

    /** Método que permite actualizar un usuario **/
    public async Task<Result> UpdateAsync(IdentityUser user)
    {
        try
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return Result.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, IdentityErrors.IdentityRepoUpdateError, user.Email);
            return Result.Failure(IdentityErrors.DatabaseError);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, IdentityErrors.IdentityRepoUpdateCriticalError, user.Email);
            return Result.Failure(IdentityErrors.DatabaseError);
        }
    }
}