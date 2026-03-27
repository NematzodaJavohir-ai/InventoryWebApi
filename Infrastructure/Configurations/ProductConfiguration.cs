using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
       builder.HasKey(a => a.Id);

       builder.Property(p =>p.Name)
       .IsRequired()
       .HasMaxLength(20);
       builder.Property(p=> p.Price)
       .HasColumnType("decimal(18,2)");
       builder.ToTable(t=> t.HasCheckConstraint("Ck_Products_Price","\"Price\" > 0 "));
      
       builder.HasOne(c => c.Category)
       .WithMany(p=> p.Products)
       .HasForeignKey(c => c.CategoryId)
       .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s=> s.Supplier)
       .WithMany(p=> p.Products)
       .HasForeignKey(s => s.SupplierId)
       .OnDelete(DeleteBehavior.Restrict);


    }
}
