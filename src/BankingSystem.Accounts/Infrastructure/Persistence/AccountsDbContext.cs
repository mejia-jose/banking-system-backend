using Microsoft.EntityFrameworkCore;
using BankingSystem.Accounts.Domain.Entities;

namespace BankingSystem.Accounts.Infrastructure.Persistence;

public class AccountsDbContext : DbContext
{
    public AccountsDbContext(DbContextOptions<AccountsDbContext> options) : base(options) { }

   /** Definimos la tabla de cuentas */
    public DbSet<Account> Accounts { get; set; }

   /** Definimos la tabla de transacciones */
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        /** Esto le dice a EF que busque las configuraciones de columnas en este proyecto */
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountsDbContext).Assembly);
        
        modelBuilder.HasDefaultSchema("accounts");

        base.OnModelCreating(modelBuilder);
    }
}
