using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using BankingSystem.Accounts.Domain.Entities;

namespace BankingSystem.Accounts.Infrastructure.Persistence.Configurations;

/** Clase que define la estructura de la tabla transactions en la base de datos **/
public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedNever();

        builder.Property(t => t.AccountId)
            .IsRequired();

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(t => t.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(t => t.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.PreviousBalance)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.NewBalance)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.Description)
            .IsRequired(false)
            .HasMaxLength(255);

        builder.Property(t => t.Currency)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Property(t => t.IpAddress)
            .IsRequired(false)
            .HasMaxLength(45); // Support IPv6

        builder.Property(t => t.UserAgent)
            .IsRequired(false)
            .HasMaxLength(500);

        builder.Property(t => t.TargetUserId)
            .IsRequired(false);

        builder.Property(t => t.TargetAccountNumber)
            .IsRequired(false)
            .HasMaxLength(20);

        builder.Property(t => t.CreatedAt)
            .IsRequired();
    }
}
