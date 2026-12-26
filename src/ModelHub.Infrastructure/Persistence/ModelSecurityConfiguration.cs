using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModelHub.Domain.Entities;
using ModelHub.Domain.ValueObjects;

namespace ModelHub.Infrastructure.Persistence;

public sealed class ModelSecurityConfiguration
    : IEntityTypeConfiguration<ModelSecurity>
{
    public void Configure(EntityTypeBuilder<ModelSecurity> builder)
    {
        builder.ToTable("ModelSecurities");

        // A security can appear only once per model.
        builder.HasKey(item => new { item.InvestmentModelId, item.SecurityId });

        builder.HasOne<Security>()
            .WithMany()
            .HasForeignKey(item => item.SecurityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(item => item.Allocation)
            .HasColumnName("AllocationPercentage")
            .HasConversion(
                allocation => allocation.Value,
                value => AllocationPercentage.Create(value))
            .IsRequired();
    }
}
