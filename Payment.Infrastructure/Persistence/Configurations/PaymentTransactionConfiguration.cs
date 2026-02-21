using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.ToTable("PaymentTransactions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.ReferenceId).IsRequired().HasMaxLength(100);

        // Unique constraint on ReferenceId — enforces idempotency at DB level
        builder.HasIndex(x => x.ReferenceId).IsUnique()
            .HasDatabaseName("IX_PaymentTransactions_ReferenceId");

        builder.Property(x => x.Amount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.Currency).IsRequired().HasConversion<string>().HasMaxLength(10);
        builder.Property(x => x.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.FailureReason).HasMaxLength(500);
        builder.Property(x => x.CreatedBy).IsRequired().HasMaxLength(200);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasIndex(x => x.Status).HasDatabaseName("IX_PaymentTransactions_Status");
        builder.HasIndex(x => x.CreatedBy).HasDatabaseName("IX_PaymentTransactions_CreatedBy");
    }
}
