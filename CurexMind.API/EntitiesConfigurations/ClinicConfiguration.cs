namespace CurexMind.API.EntitiesConfigurations
{
    public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Location)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(c => c.Description)
                   .HasMaxLength(500);

            builder.Property(c => c.PhoneNumber)
                   .HasMaxLength(50);

            builder.Property(c => c.Email)
                   .HasMaxLength(150);

            builder.Property(c => c.WorkingDays)
                   .HasMaxLength(200);

            builder.Property(c => c.CreatedDate)
                   .IsRequired();

            builder.Property(c => c.IsActive)
                   .IsRequired();

            builder.HasMany(c => c.Appointments)
                   .WithOne(a => a.Clinic)
                   .HasForeignKey(a => a.ClinicId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(c => c.Reviews)
                   .WithOne(r => r.Clinic)
                   .HasForeignKey(r => r.ClinicId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(c => c.Rooms)
                   .WithOne(r => r.Clinic)
                   .HasForeignKey(r => r.ClinicId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.StaffMembers)
                   .WithOne(u => u.Clinic)
                   .HasForeignKey(u => u.ClinicId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(c => c.Name)
                   .IsUnique()
                   .HasDatabaseName("IX_ClinicName");

            builder.HasIndex(c => c.IsActive)
                   .HasDatabaseName("IX_ClinicIsActive");

            builder.HasData(
                new Clinic
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Main Clinic",
                    Description = "This is the main clinic located in the city center.",
                    Location = "123 Main St, Cityville",
                    PhoneNumber = "01011112222",
                    Email = "main@curexmind.com",
                    OpeningTime = new TimeSpan(8, 0, 0),
                    ClosingTime = new TimeSpan(22, 0, 0),
                    WorkingDays = "Saturday,Sunday,Monday,Tuesday,Wednesday,Thursday",
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    CreatedById = "system"
                },
                new Clinic
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333002"),
                    Name = "Downtown Clinic",
                    Description = "Downtown branch providing general medicine and pediatrics.",
                    Location = "456 Downtown Ave, Cityville",
                    PhoneNumber = "01022223333",
                    Email = "downtown@curexmind.com",
                    OpeningTime = new TimeSpan(9, 0, 0),
                    ClosingTime = new TimeSpan(21, 0, 0),
                    WorkingDays = "Saturday,Sunday,Monday,Tuesday,Wednesday,Thursday",
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    CreatedById = "system"
                },
                new Clinic
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333003"),
                    Name = "Uptown Clinic",
                    Description = "Uptown clinic specializing in cardiology and neurology.",
                    Location = "789 Uptown Rd, Cityville",
                    PhoneNumber = "01033334444",
                    Email = "uptown@curexmind.com",
                    OpeningTime = new TimeSpan(9, 0, 0),
                    ClosingTime = new TimeSpan(21, 0, 0),
                    WorkingDays = "Saturday,Sunday,Monday,Tuesday,Wednesday,Thursday",
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    CreatedById = "system"
                }
            );
        }
    }
}
