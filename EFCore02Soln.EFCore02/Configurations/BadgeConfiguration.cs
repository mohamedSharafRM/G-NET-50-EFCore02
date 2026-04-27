using EFCore02Soln.EFCore02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore02Soln.EFCore02.Configurations;

public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
{
    public void Configure(EntityTypeBuilder<Badge> builder)
    {
        builder.HasOne(b => b.Attendee)
            .WithOne(a => a.Badge)
            .HasForeignKey<Badge>(b => b.AttendeeId);

        builder.Property(b => b.Tier)
            .HasConversion<string>()
            .HasMaxLength(25);

        builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");
        builder.Property<DateTime>("LastUpdatedAt").HasDefaultValueSql("GETDATE()");

        builder.Property(b => b.Id)
            .HasDefaultValueSql("NEWSEQUENTIALID()");
    }
}
