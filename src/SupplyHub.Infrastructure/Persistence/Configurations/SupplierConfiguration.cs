using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyHub.Domain.Suppliers;

namespace SupplyHub.Infrastructure.Persistence.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
public void Configure(EntityTypeBuilder<Supplier> b)
    {
        b.ToTable("Suppliers");
        b.HasKey(s => s.Id);

        b.Property(s => s.SupplierCode).HasMaxLength(20).IsRequired();
        b.HasIndex(s => s.SupplierCode).IsUnique();     // routing key: never duplicated

        b.Property(s => s.Name).HasMaxLength(200).IsRequired();
        b.Property(s => s.ContactEmail).HasMaxLength(256).IsRequired();
    }
}
