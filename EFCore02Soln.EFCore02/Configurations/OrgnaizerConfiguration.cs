using EFCore02Soln.EFCore02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore02Soln.EFCore02.Configurations;

public class OrganizerConfiguration : IEntityTypeConfiguration<Organizer>
{
    public void Configure(EntityTypeBuilder<Organizer> builder)
    {

        builder.Property(o => o.Name)
            .HasMaxLength(50);
        builder.Property(o => o.CompanyName)
            .HasMaxLength(50);

        builder.Property<DateTime>("CreatedAt")
            .HasDefaultValueSql("GETDATE()");

        builder.Property<DateTime>("LastUpdatedAt")
            .HasDefaultValueSql("GETDATE()");
    }
}
