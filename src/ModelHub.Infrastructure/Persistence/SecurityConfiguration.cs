using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModelHub.Domain.Entities;

namespace ModelHub.Infrastructure.Persistence;

public sealed class SecurityConfiguration : IEntityTypeConfiguration<Security>
{
    public void Configure(EntityTypeBuilder<Security> builder)
    {
        builder.ToTable("Securities");

        builder.HasKey(security => security.Id);

        builder.Property(security => security.Identifier)
            .HasMaxLength(50)
            .UseCollation("NOCASE")
            .IsRequired();

        builder.HasIndex(security => security.Identifier)
            .IsUnique();

        builder.Property(security => security.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(security => security.IsActive)
            .IsRequired();
    }
}
