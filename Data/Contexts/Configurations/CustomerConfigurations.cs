using BankSystemEFC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystemEFC.Data.Contexts.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c => c.ID);

            builder.Property(c => c.ID)
                   .IsRequired()
                    .ValueGeneratedNever()
                   .HasColumnType("bigint");

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(50);



            builder.Property(c => c.Age)
                   .IsRequired();

            builder.Property(c => c.Address)
                   .HasMaxLength(150)
                   .HasDefaultValue("Cairo");
        }
    }
}
