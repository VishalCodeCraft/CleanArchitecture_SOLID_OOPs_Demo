using CleanArchitectureDemo.Domain.Entities;
using CleanArchitectureDemo.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CleanArchitectureDemo.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework Core configuration for Product entity.
/// 
/// SEPARATION OF CONCERNS:
/// - Entity configurations are separate from the entity itself
/// - This keeps the Domain layer clean (no EF Core attributes)
/// - Makes it easier to change database providers
/// 
/// This configuration handles:
/// - Table name and schema
/// - Column mappings
/// - Value object persistence (Price)
/// - Constraints and indexes
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Product> builder)
    {
        // Table name
        builder.ToTable("Products");

        // Primary key
        builder.HasKey(p => p.Id);

        // Column configurations
        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd()
            .HasColumnName("Id");

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnName("Name");

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(1000)
            .HasColumnName("Description");

        builder.Property(p => p.StockQuantity)
            .IsRequired()
            .HasColumnName("StockQuantity");

        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasColumnName("CreatedAt");

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("UpdatedAt");

        // Value Object mapping: Price
        // Value objects are stored as owned entities in EF Core
        // This allows us to persist complex types while keeping them as value objects in the domain
        builder.OwnsOne(p => p.Price, priceBuilder =>
        {
            priceBuilder.Property(pr => pr.Amount)
                .IsRequired()
                .HasColumnName("PriceAmount")
                .HasPrecision(18, 2); // Decimal precision for money

            priceBuilder.Property(pr => pr.Currency)
                .IsRequired()
                .HasMaxLength(3)
                .HasColumnName("Currency")
                .HasDefaultValue("USD");
        });

        // Indexes for better query performance
        builder.HasIndex(p => p.Name)
            .HasDatabaseName("IX_Products_Name");
    }
}
