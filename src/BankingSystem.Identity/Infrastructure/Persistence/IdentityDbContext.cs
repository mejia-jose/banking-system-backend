using Microsoft.EntityFrameworkCore;
using EFCore.NamingConventions;

using BankingSystem.Identity.Domain.Entities;

namespace BankingSystem.Identity.Infrastructure.Persistence;

public class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options) { }

   /** Definimos la tabla de usuarios */
    public DbSet<IdentityUser> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        /** Esto le dice a EF que busque las configuraciones de columnas en este proyecto */
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
        
        modelBuilder.HasDefaultSchema("identity");

        base.OnModelCreating(modelBuilder);
    }
}