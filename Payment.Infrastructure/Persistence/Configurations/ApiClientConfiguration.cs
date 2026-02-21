using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class ApiClientConfiguration : IEntityTypeConfiguration<ApiClient>
{
    public void Configure(EntityTypeBuilder<ApiClient> builder)
    {
        builder.ToTable("ApiClients");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ClientId).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.ClientId).IsUnique().HasDatabaseName("IX_ApiClients_ClientId");
        builder.Property(x => x.ClientSecretHash).IsRequired().HasMaxLength(500);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
    }
}
