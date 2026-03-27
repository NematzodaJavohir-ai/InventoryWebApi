using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(c => c.Name)
        .IsRequired()
        .HasMaxLength(50);
        builder.HasIndex(x=>x.Name).IsUnique();
        builder.HasMany(p=>p.Products)
        .WithOne(c=>c.Category)
        .HasForeignKey(c=>c.CategoryId)
        .OnDelete(DeleteBehavior.Cascade);
        
    }
}
