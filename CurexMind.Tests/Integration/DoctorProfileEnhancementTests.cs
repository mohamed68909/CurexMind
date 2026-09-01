using CurexMind.API.Contracts.Doctors.Requests;
using CurexMind.API.Contracts.Doctors.Respones;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class DoctorProfileEnhancementTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DoctorProfileEnhancementTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Admin_CreateDoctor_WithFullProfileEnhancements_Succeeds()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var email = $"profiledoc_{Guid.NewGuid():N}@test.curexmind.local";
            var licenseNo = $"LIC-{Guid.NewGuid():N}";

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent("Dr. Advanced Surgeon"), nameof(CreateDoctorRequest.FullName));
            form.Add(new StringContent(email), nameof(CreateDoctorRequest.Email));
            form.Add(new StringContent(email), nameof(CreateDoctorRequest.UserName));
            form.Add(new StringContent("01511223344"), nameof(CreateDoctorRequest.PhoneNumber));
            form.Add(new StringContent("DoctorSecretPass@123!"), nameof(CreateDoctorRequest.Password));
            form.Add(new StringContent("Orthopedic Surgery"), nameof(CreateDoctorRequest.Specialization));
            form.Add(new StringContent("Joint Replacement"), nameof(CreateDoctorRequest.SubSpecialty));
            form.Add(new StringContent(licenseNo), nameof(CreateDoctorRequest.LicenseNumber));
            form.Add(new StringContent("MD, FRCS Glasgow"), nameof(CreateDoctorRequest.Qualifications));
            form.Add(new StringContent("Fellowship in Adult Reconstruction"), nameof(CreateDoctorRequest.Certifications));
            form.Add(new StringContent(((int)Gender.Male).ToString()), nameof(CreateDoctorRequest.Gender));
            form.Add(new StringContent("15"), nameof(CreateDoctorRequest.YearsOfExperience));
            form.Add(new StringContent("45"), nameof(CreateDoctorRequest.ConsultationDurationMinutes));
            form.Add(new StringContent("English, Arabic, French"), nameof(CreateDoctorRequest.Languages));
            form.Add(new StringContent("Experienced orthopedic surgeon"), nameof(CreateDoctorRequest.Bio));
            form.Add(new StringContent("1200"), nameof(CreateDoctorRequest.Price));
            form.Add(new StringContent(CustomWebApplicationFactory.TestClinicId.ToString()), nameof(CreateDoctorRequest.ClinicId));

            // Act
            var response = await adminClient.PostAsync("/api/doctors", form);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var doctor = await response.Content.ReadFromJsonAsync<DoctorDetailsResponse>();
            doctor.Should().NotBeNull();
            doctor!.LicenseNumber.Should().Be(licenseNo);
            doctor.Qualifications.Should().Be("MD, FRCS Glasgow");
            doctor.Certifications.Should().Be("Fellowship in Adult Reconstruction");
            doctor.SubSpecialty.Should().Be("Joint Replacement");
            doctor.ConsultationDurationMinutes.Should().Be(45);
        }

        [Fact]
        public async Task Admin_CreateDoctor_WithDuplicateLicenseNumber_ReturnsBadRequest()
        {
            // Arrange: First doctor with specific license
            var adminClient = _factory.CreateAdminClient();
            var sharedLicense = $"SHARED-LIC-{Guid.NewGuid():N}";

            using var form1 = new MultipartFormDataContent();
            form1.Add(new StringContent("Dr. First Doctor"), nameof(CreateDoctorRequest.FullName));
            form1.Add(new StringContent($"doc1_{Guid.NewGuid():N}@test.local"), nameof(CreateDoctorRequest.Email));
            form1.Add(new StringContent($"doc1_{Guid.NewGuid():N}"), nameof(CreateDoctorRequest.UserName));
            form1.Add(new StringContent("01588881111"), nameof(CreateDoctorRequest.PhoneNumber));
            form1.Add(new StringContent("DoctorPass@123!"), nameof(CreateDoctorRequest.Password));
            form1.Add(new StringContent("Cardiology"), nameof(CreateDoctorRequest.Specialization));
            form1.Add(new StringContent(sharedLicense), nameof(CreateDoctorRequest.LicenseNumber));
            form1.Add(new StringContent("MD"), nameof(CreateDoctorRequest.Qualifications));
            form1.Add(new StringContent("Board"), nameof(CreateDoctorRequest.Certifications));
            form1.Add(new StringContent("500"), nameof(CreateDoctorRequest.Price));
            form1.Add(new StringContent("10"), nameof(CreateDoctorRequest.YearsOfExperience));
            form1.Add(new StringContent(CustomWebApplicationFactory.TestClinicId.ToString()), nameof(CreateDoctorRequest.ClinicId));

            var res1 = await adminClient.PostAsync("/api/doctors", form1);
            res1.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act: Attempt to create second doctor with the exact SAME license number
            using var form2 = new MultipartFormDataContent();
            form2.Add(new StringContent("Dr. Duplicate License"), nameof(CreateDoctorRequest.FullName));
            form2.Add(new StringContent($"doc2_{Guid.NewGuid():N}@test.local"), nameof(CreateDoctorRequest.Email));
            form2.Add(new StringContent($"doc2_{Guid.NewGuid():N}"), nameof(CreateDoctorRequest.UserName));
            form2.Add(new StringContent("01588882222"), nameof(CreateDoctorRequest.PhoneNumber));
            form2.Add(new StringContent("DoctorPass@123!"), nameof(CreateDoctorRequest.Password));
            form2.Add(new StringContent("Neurology"), nameof(CreateDoctorRequest.Specialization));
            form2.Add(new StringContent(sharedLicense), nameof(CreateDoctorRequest.LicenseNumber)); // Duplicate!
            form2.Add(new StringContent("MD"), nameof(CreateDoctorRequest.Qualifications));
            form2.Add(new StringContent("Board"), nameof(CreateDoctorRequest.Certifications));
            form2.Add(new StringContent("600"), nameof(CreateDoctorRequest.Price));
            form2.Add(new StringContent("12"), nameof(CreateDoctorRequest.YearsOfExperience));
            form2.Add(new StringContent(CustomWebApplicationFactory.TestClinicId.ToString()), nameof(CreateDoctorRequest.ClinicId));

            var res2 = await adminClient.PostAsync("/api/doctors", form2);

            // Assert: Duplicate license rejected
            res2.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
