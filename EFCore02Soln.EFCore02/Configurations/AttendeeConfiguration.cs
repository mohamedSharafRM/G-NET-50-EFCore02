using EFCore02Soln.EFCore02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection.Emit;

namespace EFCore02Soln.EFCore02.Configurations;

public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
{
    public void Configure(EntityTypeBuilder<Attendee> builder)
    {
        builder.OwnsOne(a => a.Address, ad =>
        {
            ad.Property(p => p.Street)
                .HasMaxLength(100)
                .HasColumnName("Street");

            ad.Property(p => p.City)
                .HasMaxLength(30)
                .HasColumnName("City");

            ad.Property(p => p.Country)
                .HasMaxLength(30)
                .HasColumnName("Country");
            ad.Property(p => p.PostalCode)
                .HasMaxLength(20)
                .HasColumnName("PostalCode");
        });
        builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");
        builder.Property<DateTime>("LastUpdatedAt").HasDefaultValueSql("GETDATE()");

        builder.Property(a => a.Email).HasMaxLength(50);
        builder.Property(a => a.FullName).HasMaxLength(30);
    }
}
