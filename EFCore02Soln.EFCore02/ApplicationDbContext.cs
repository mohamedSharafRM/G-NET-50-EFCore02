using EFCore02Soln.EFCore02.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore02Soln.EFCore02;

public class ApplicationDbContext : DbContext
{
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<Registration> Registrations { get; set; }
    public DbSet<Profile> Profiles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost\\MSSQLSERVER01; Database=EFcoreAssignment02; Trusted_Connection=True; TrustServerCertificate=True;");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        modelBuilder.Entity<Registration>(entity =>
        {
            entity
                .HasIndex(r => new { r.AttendeeId, r.EventId })
                .IsUnique()
                .HasDatabaseName("UQ_AttendeeEvents_AttendeeId_EventId");

            entity.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");
            entity.Property<DateTime>("LastUpdatedAt").HasDefaultValueSql("GETDATE()");

            entity.Property(r => r.RegisteredAt)
                .HasDefaultValueSql("GETDATE()");


            entity.Property(r => r.Note)
                .HasMaxLength(100);

        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Sessions)
                .HasForeignKey(e => e.ParentId);

            entity.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");
            entity.Property<DateTime>("LastUpdatedAt").HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.Title)
                .HasMaxLength(100);

            entity.Property(e => e.Description)
                .HasMaxLength(250);

        });

    }
}
