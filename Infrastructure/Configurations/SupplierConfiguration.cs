using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(p => p.Name)
        .IsRequired()
        .HasMaxLength(20);

        builder.Property(p => p.Phone)
        .IsRequired()
        .HasMaxLength(30);

        builder.HasIndex(x=>x.Phone).IsUnique();

        builder.HasMany(p => p.Products)
        .WithOne(s => s.Supplier)
        .HasForeignKey(p => p.SupplierId)
        .OnDelete(DeleteBehavior.Restrict);
        
    }
}
