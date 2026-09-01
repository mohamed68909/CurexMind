using CurexMind.API.Abstractions.Consts;

namespace CurexMind.API.EntitiesConfigurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.HasData(
                new ApplicationRole
                {
                    Id = DefaultRoles.Admin.Id,
                    Name = DefaultRoles.Admin.Name,
                    NormalizedName = DefaultRoles.Admin.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.Admin.ConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.Patient.Id,
                    Name = DefaultRoles.Patient.Name,
                    NormalizedName = DefaultRoles.Patient.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.Patient.ConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.Doctor.Id,
                    Name = DefaultRoles.Doctor.Name,
                    NormalizedName = DefaultRoles.Doctor.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.Doctor.ConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.Receptionist.Id,
                    Name = DefaultRoles.Receptionist.Name,
                    NormalizedName = DefaultRoles.Receptionist.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.Receptionist.ConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.Nurse.Id,
                    Name = DefaultRoles.Nurse.Name,
                    NormalizedName = DefaultRoles.Nurse.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.Nurse.ConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.LabTechnician.Id,
                    Name = DefaultRoles.LabTechnician.Name,
                    NormalizedName = DefaultRoles.LabTechnician.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.LabTechnician.ConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.Pharmacist.Id,
                    Name = DefaultRoles.Pharmacist.Name,
                    NormalizedName = DefaultRoles.Pharmacist.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.Pharmacist.ConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.Accountant.Id,
                    Name = DefaultRoles.Accountant.Name,
                    NormalizedName = DefaultRoles.Accountant.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.Accountant.ConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.Manager.Id,
                    Name = DefaultRoles.Manager.Name,
                    NormalizedName = DefaultRoles.Manager.Name.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.Manager.ConcurrencyStamp
                }
            );
        }
    }
}
