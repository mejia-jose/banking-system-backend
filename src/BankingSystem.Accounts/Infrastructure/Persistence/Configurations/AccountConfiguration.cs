using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using BankingSystem.Accounts.Domain.Entities;

namespace BankingSystem.Accounts.Infrastructure.Persistence.Configurations;

/** Clase que define la estructura de la tabla accounts en la base de datos **/
public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedNever();

        builder.Property(a => a.UserId)
            .IsRequired();
            
        builder.HasIndex(a => a.UserId);

        builder.Property(a => a.AccountNumber)
            .IsRequired()
            .HasMaxLength(20);
        builder.HasIndex(a => a.AccountNumber).IsUnique();

        builder.Property(a => a.Balance)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(a => a.Status).HasConversion<string>();

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .IsRequired(false);

        /** Configuramos explícitamente el xmin de PostgreSQL para Control de Concurrencia Optimista **/
       builder.Property<uint>("xmin").IsRowVersion();
    }
}
