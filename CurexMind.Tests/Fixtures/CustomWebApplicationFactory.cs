using CurexMind.API;
using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Settings;
using CurexMind.Tests.Helpers;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace CurexMind.Tests.Fixtures
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbName = "CurexMindTestDb_" + Guid.NewGuid();

        // Controlled test entity IDs
        public static readonly string AdminUserId = Guid.NewGuid().ToString();
        public static readonly string PatientAUserId = Guid.NewGuid().ToString();
        public static readonly Guid PatientAPatientId = Guid.NewGuid();

        public static readonly string PatientBUserId = Guid.NewGuid().ToString();
        public static readonly Guid PatientBPatientId = Guid.NewGuid();

        public static readonly string DoctorUserId = Guid.NewGuid().ToString();
        public static readonly Guid DoctorDoctorId = Guid.NewGuid();
        public static readonly Guid DoctorId = DoctorDoctorId;
        public static readonly Guid TestClinicId = Guid.NewGuid();
        public static readonly Guid CardiologyClinicId = TestClinicId;
        public static readonly string ReceptionistUserId = Guid.NewGuid().ToString();
        public static readonly string PharmacistUserId = Guid.NewGuid().ToString();

        public static readonly Guid InpatientRoomId = Guid.NewGuid();
        public static readonly Guid InpatientBed1Id = Guid.NewGuid();
        public static readonly Guid InpatientBed2Id = Guid.NewGuid();
        public static readonly Guid OrTheaterRoomId = Guid.NewGuid();
        public static readonly Guid ImagingRoomId = Guid.NewGuid();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=localhost;Database=TestDb;User Id=sa;Password=TestPassword123!;");
            builder.UseSetting("Jwt:Key", TestJwtTokenFactory.TestJwtKey);
            builder.UseSetting("Jwt:Issuer", TestJwtTokenFactory.TestIssuer);
            builder.UseSetting("Jwt:Audience", TestJwtTokenFactory.TestAudience);
            builder.UseSetting("Jwt:ExpirationPerMinutes", "60");

            builder.ConfigureServices(services =>
            {
                var efDescriptors = services.Where(d =>
                    d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions) ||
                    d.ServiceType == typeof(ApplicationDbContext) ||
                    d.ServiceType.FullName?.StartsWith("Microsoft.EntityFrameworkCore") == true
                ).ToList();

                foreach (var descriptor in efDescriptors)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase(_dbName);
                });

                services.AddDataProtection()
                    .UseEphemeralDataProtectionProvider();
                // Build service provider to initialize schema and seed controlled test data
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                db.Database.EnsureCreated();

                SeedDefaultTestData(db, roleManager, userManager).GetAwaiter().GetResult();
            });
        }

        private static async Task SeedDefaultTestData(
            ApplicationDbContext db,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            // Seed Roles
            if (!await roleManager.RoleExistsAsync(DefaultRoles.Admin.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Admin.Name });
            }
            if (!await roleManager.RoleExistsAsync(DefaultRoles.Patient.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Patient.Name });
            }
            if (!await roleManager.RoleExistsAsync(DefaultRoles.Doctor.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Doctor.Name });
            }
            if (!await roleManager.RoleExistsAsync(DefaultRoles.Receptionist.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Receptionist.Name });
            }
            if (!await roleManager.RoleExistsAsync(DefaultRoles.Nurse.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Nurse.Name });
            }
            if (!await roleManager.RoleExistsAsync(DefaultRoles.LabTechnician.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.LabTechnician.Name });
            }
            if (!await roleManager.RoleExistsAsync(DefaultRoles.Pharmacist.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Pharmacist.Name });
            }
            if (!await roleManager.RoleExistsAsync(DefaultRoles.Accountant.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Accountant.Name });
            }
            if (!await roleManager.RoleExistsAsync(DefaultRoles.Manager.Name))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Manager.Name });
            }

            // Seed Clinic
            var clinic = new Clinic
            {
                Id = TestClinicId,
                Name = "Test Main Clinic",
                Description = "Main test medical clinic",
                Location = "100 Hospital Way",
                PhoneNumber = "01000000000",
                Email = "main@testclinic.com",
                IsActive = true
            };
            if (await db.Clinics.FindAsync(TestClinicId) == null)
            {
                db.Clinics.Add(clinic);
            }

            // Seed Admin User
            var adminUser = new ApplicationUser
            {
                Id = AdminUserId,
                UserName = "admin@test.curexmind.local",
                Email = "admin@test.curexmind.local",
                FullName = "Test Admin User",
                EmailConfirmed = true
            };
            if (await userManager.FindByIdAsync(AdminUserId) == null)
            {
                await userManager.CreateAsync(adminUser, "AdminPassword@123!");
                await userManager.AddToRoleAsync(adminUser, DefaultRoles.Admin.Name);
            }

            // Seed Doctor User
            var doctorUser = new ApplicationUser
            {
                Id = DoctorUserId,
                UserName = "doctor@test.curexmind.local",
                Email = "doctor@test.curexmind.local",
                FullName = "Dr. Test Doctor",
                PhoneNumber = "01111111111",
                ClinicId = TestClinicId,
                EmailConfirmed = true
            };
            if (await userManager.FindByIdAsync(DoctorUserId) == null)
            {
                await userManager.CreateAsync(doctorUser, "DoctorPassword@123!");
                await userManager.AddToRoleAsync(doctorUser, DefaultRoles.Doctor.Name);

                var doctor = new Doctor
                {
                    Id = DoctorDoctorId,
                    UserId = DoctorUserId,
                    ClinicId = TestClinicId,
                    FullName = "Dr. Test Doctor",
                    Specialization = "Cardiology",
                    LicenseNumber = "DOC-TEST-001",
                    Qualifications = "MD Cardiology",
                    Certifications = "Board Certified",
                    Gender = Gender.Male,
                    YearsOfExperience = 10,
                    ConsultationDurationMinutes = 30,
                    Languages = "English, Arabic",
                    Bio = "Expert cardiologist",
                    Price = 500,
                    IsDeleted = false
                };
                db.Doctors.Add(doctor);
            }

            // Seed Receptionist User
            var receptionistUser = new ApplicationUser
            {
                Id = ReceptionistUserId,
                UserName = "receptionist@test.curexmind.local",
                Email = "receptionist@test.curexmind.local",
                FullName = "Test Receptionist",
                PhoneNumber = "01222222222",
                EmailConfirmed = true
            };
            if (await userManager.FindByIdAsync(ReceptionistUserId) == null)
            {
                await userManager.CreateAsync(receptionistUser, "ReceptionistPassword@123!");
                await userManager.AddToRoleAsync(receptionistUser, DefaultRoles.Receptionist.Name);
            }

            // Seed Pharmacist User
            var pharmacistUser = new ApplicationUser
            {
                Id = PharmacistUserId,
                UserName = "pharmacist@test.curexmind.local",
                Email = "pharmacist@test.curexmind.local",
                FullName = "Test Pharmacist",
                PhoneNumber = "01233333333",
                EmailConfirmed = true
            };
            if (await userManager.FindByIdAsync(PharmacistUserId) == null)
            {
                await userManager.CreateAsync(pharmacistUser, "PharmacistPassword@123!");
                await userManager.AddToRoleAsync(pharmacistUser, DefaultRoles.Pharmacist.Name);
            }

            // Seed Patient A
            var patientAUser = new ApplicationUser
            {
                Id = PatientAUserId,
                UserName = "patienta@test.curexmind.local",
                Email = "patienta@test.curexmind.local",
                FullName = "Test Patient A",
                EmailConfirmed = true
            };
            if (await userManager.FindByIdAsync(PatientAUserId) == null)
            {
                await userManager.CreateAsync(patientAUser, "PatientPassword@123!");
                await userManager.AddToRoleAsync(patientAUser, DefaultRoles.Patient.Name);

                var patientA = new Patient
                {
                    PatientId = PatientAPatientId,
                    UserId = PatientAUserId,
                    MedicalRecordNumber = "MRN-2026-00001",
                    Gender = Gender.Male,
                    BloodType = BloodType.A_Positive,
                    DateOfBirth = DateTime.UtcNow.AddYears(-30),
                    NationalId = "11111111111111",
                    Address = "123 Test Street, Test City",
                    IsDeleted = false
                };
                db.Patients.Add(patientA);
            }

            // Seed Patient B
            var patientBUser = new ApplicationUser
            {
                Id = PatientBUserId,
                UserName = "patientb@test.curexmind.local",
                Email = "patientb@test.curexmind.local",
                FullName = "Test Patient B",
                EmailConfirmed = true
            };
            if (await userManager.FindByIdAsync(PatientBUserId) == null)
            {
                await userManager.CreateAsync(patientBUser, "PatientPassword@123!");
                await userManager.AddToRoleAsync(patientBUser, DefaultRoles.Patient.Name);

                var patientB = new Patient
                {
                    PatientId = PatientBPatientId,
                    UserId = PatientBUserId,
                    MedicalRecordNumber = "MRN-2026-00002",
                    Gender = Gender.Female,
                    BloodType = BloodType.O_Positive,
                    DateOfBirth = DateTime.UtcNow.AddYears(-25),
                    NationalId = "22222222222222",
                    Address = "456 Sample Avenue, Sample Town",
                    IsDeleted = false
                };
                db.Patients.Add(patientB);
            }

            var initialAppointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = PatientAPatientId,
                DoctorId = DoctorDoctorId,
                ClinicId = TestClinicId,
                AppointmentDate = DateTime.UtcNow.AddDays(7).Date,
                AppointmentTime = new TimeSpan(10, 0, 0),
                Duration = 30,
                Type = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting,
                IsDeleted = false
            };
            db.Appointments.Add(initialAppointment);

            // Seed Inpatient Room and Beds
            var room = new Room
            {
                Id = InpatientRoomId,
                ClinicId = TestClinicId,
                RoomNumber = "301",
                Name = "Inpatient Ward 301",
                Type = RoomType.Treatment,
                IsActive = true
            };
            if (await db.Rooms.FindAsync(InpatientRoomId) == null)
            {
                db.Rooms.Add(room);
            }

            var bed1 = new Bed
            {
                Id = InpatientBed1Id,
                RoomId = InpatientRoomId,
                BedNumber = "Bed-A",
                Status = BedStatus.Available,
                DailyRateEGP = 500
            };
            if (await db.Beds.FindAsync(InpatientBed1Id) == null)
            {
                db.Beds.Add(bed1);
            }

            var bed2 = new Bed
            {
                Id = InpatientBed2Id,
                RoomId = InpatientRoomId,
                BedNumber = "Bed-B",
                Status = BedStatus.Available,
                DailyRateEGP = 500
            };
            if (await db.Beds.FindAsync(InpatientBed2Id) == null)
            {
                db.Beds.Add(bed2);
            }

            // Seed Operating Room (OR Theater)
            var orRoom = new Room
            {
                Id = OrTheaterRoomId,
                ClinicId = TestClinicId,
                RoomNumber = "OR-1",
                Name = "Main Surgical Theater 1",
                Type = RoomType.Operation,
                IsActive = true
            };
            if (await db.Rooms.FindAsync(OrTheaterRoomId) == null)
            {
                db.Rooms.Add(orRoom);
            }

            // Seed Imaging Suite (MRI / CT)
            var imgRoom = new Room
            {
                Id = ImagingRoomId,
                ClinicId = TestClinicId,
                RoomNumber = "RAD-1",
                Name = "MRI & CT Diagnostic Imaging Suite",
                Type = RoomType.Consultation,
                IsActive = true
            };
            if (await db.Rooms.FindAsync(ImagingRoomId) == null)
            {
                db.Rooms.Add(imgRoom);
            }

            await db.SaveChangesAsync();
        }

        public HttpClient CreateAdminClient()
        {
            var client = CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                AdminUserId,
                "admin@test.curexmind.local",
                new[] { DefaultRoles.Admin.Name });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public HttpClient CreateDoctorClient(Guid? doctorId = null, string? userId = null, string? email = null)
        {
            var client = CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                userId ?? DoctorUserId,
                email ?? "doctor@test.curexmind.local",
                new[] { DefaultRoles.Doctor.Name },
                doctorId: (doctorId ?? DoctorDoctorId).ToString());

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public HttpClient CreateReceptionistClient(string? userId = null, string? email = null)
        {
            var client = CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                userId ?? ReceptionistUserId,
                email ?? "receptionist@test.curexmind.local",
                new[] { DefaultRoles.Receptionist.Name });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public HttpClient CreateManagerClient(string? userId = null, string? email = null)
        {
            var client = CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                userId ?? Guid.NewGuid().ToString(),
                email ?? "manager@test.curexmind.local",
                new[] { DefaultRoles.Manager.Name });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public HttpClient CreateNurseClient(string? userId = null, string? email = null)
        {
            var client = CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                userId ?? Guid.NewGuid().ToString(),
                email ?? "nurse@test.curexmind.local",
                new[] { DefaultRoles.Nurse.Name });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public HttpClient CreateLabTechnicianClient(string? userId = null, string? email = null)
        {
            return CreateStaffClient(DefaultRoles.LabTechnician.Name, userId, email ?? "labtech@test.curexmind.local");
        }

        public HttpClient CreatePharmacistClient(string? userId = null, string? email = null)
        {
            return CreateStaffClient(DefaultRoles.Pharmacist.Name, userId ?? PharmacistUserId, email ?? "pharmacist@test.curexmind.local");
        }

        public HttpClient CreateAccountantClient(string? userId = null, string? email = null)
        {
            return CreateStaffClient(DefaultRoles.Accountant.Name, userId, email ?? "accountant@test.curexmind.local");
        }

        public HttpClient CreateStaffClient(string role, string? userId = null, string? email = null)
        {
            var client = CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                userId ?? Guid.NewGuid().ToString(),
                email ?? $"{role.ToLower()}@test.curexmind.local",
                new[] { role });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public HttpClient CreateClientWithPermissions(string userId, string email, IEnumerable<string> permissions)
        {
            var client = CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                userId,
                email,
                Array.Empty<string>(),
                permissions: permissions);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public HttpClient CreatePatientClient(Guid patientId, string userId = "patient-user-id", string email = "patient@test.curexmind.local")
        {
            var client = CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                userId,
                email,
                new[] { DefaultRoles.Patient.Name },
                patientId: patientId.ToString());

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public HttpClient CreateUnauthenticatedClient()
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Add("X-Forwarded-For", $"10.0.{Random.Shared.Next(1, 254)}.{Random.Shared.Next(1, 254)}");
            return client;
        }

        public HttpClient CreateAnonymousClient()
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Add("X-Forwarded-For", $"10.0.{Random.Shared.Next(1, 254)}.{Random.Shared.Next(1, 254)}");
            return client;
        }
    }
}
