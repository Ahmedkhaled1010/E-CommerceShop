using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Models;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);

            // Configure the value object conversion for CustomerId 
            // This allows EF Core to store the underlying value of the CustomerId
            // in the database while still allowing you to work with the CustomerId value object in your domain model.
            builder.Property(c => c.Id)
                .HasConversion(
                customerId => customerId.Value,
                dbId => CustomerId.Of(dbId)
                );
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Email)
                .HasMaxLength(255);

            builder.HasIndex(c => c.Email)
                .IsUnique();

        }
    }
}
