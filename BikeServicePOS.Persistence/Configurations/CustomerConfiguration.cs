using BikeServicePOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeServicePOS.Persistence.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(customer => customer.Id);

            builder.Property(customer => customer.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(customer => customer.Email)
                .HasMaxLength(200);

            builder.Property(customer => customer.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(customer => customer.Address)
                .HasMaxLength(250);

            builder.HasIndex(customer => customer.Email);
            builder.HasIndex(customer => customer.PhoneNumber);

            builder.HasQueryFilter(customer => !customer.IsDeleted);
        }
    }
}
