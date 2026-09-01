using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Contracts.Patient.Responses;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class PatientMasterIndexTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PatientMasterIndexTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Admin_CanCreatePatient_WithNationalIdAndPmiData_GeneratesMrn()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var email = $"pmi_eg_{Guid.NewGuid():N}@test.curexmind.local";
            var nationalId = $"295{Random.Shared.Next(100000000, 999999999):D9}01"[..14];

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent("Ahmed Mahmoud El-Sayed"), nameof(PatientRequestDto.FullName));
            form.Add(new StringContent(email), nameof(PatientRequestDto.UserName));
            form.Add(new StringContent(email), nameof(PatientRequestDto.Email));
            form.Add(new StringContent($"010{Random.Shared.Next(10000000, 99999999)}"), nameof(PatientRequestDto.PhoneNumber));
            form.Add(new StringContent(nationalId), nameof(PatientRequestDto.NationalId));
            form.Add(new StringContent(((int)Gender.Male).ToString()), nameof(PatientRequestDto.Gender));
            form.Add(new StringContent(((int)BloodType.A_Positive).ToString()), nameof(PatientRequestDto.BloodType));
            form.Add(new StringContent(((int)SocialStatus.Married).ToString()), nameof(PatientRequestDto.SocialStatus));
            form.Add(new StringContent(new DateTime(1995, 6, 15).ToString("O")), nameof(PatientRequestDto.DateOfBirth));
            form.Add(new StringContent("Software Engineer"), nameof(PatientRequestDto.Occupation));
            form.Add(new StringContent("45 Abbas El Akkad St"), nameof(PatientRequestDto.Address));
            form.Add(new StringContent("Nasr City"), nameof(PatientRequestDto.City));
            form.Add(new StringContent("Cairo"), nameof(PatientRequestDto.Governorate));

            // Act: Create Patient
            var response = await adminClient.PostAsync("/api/patients", form);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await response.Content.ReadFromJsonAsync<PatientCreateResponseDto>();
            created.Should().NotBeNull();

            // Fetch details to verify MRN and PMI attributes
            var getRes = await adminClient.GetAsync($"/api/patients/{created!.PatientId}");
            getRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var details = await getRes.Content.ReadFromJsonAsync<PatientResponseDto>();
            details.Should().NotBeNull();
            details!.MedicalRecordNumber.Should().StartWith("MRN-");
            details.NationalId.Should().Be(nationalId);
            details.BloodType.Should().Be(BloodType.A_Positive);
            details.City.Should().Be("Nasr City");
            details.Governorate.Should().Be("Cairo");
        }

        [Fact]
        public async Task Admin_CanCreateForeignPatient_WithPassportNumberOnly()
        {
            // Arrange: Foreign national with Passport, no Egyptian National ID
            var adminClient = _factory.CreateAdminClient();
            var email = $"foreign_{Guid.NewGuid():N}@test.curexmind.local";
            var passportNo = $"PASS-{Guid.NewGuid():N}"[..12];

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent("Jean Pierre Martin"), nameof(PatientRequestDto.FullName));
            form.Add(new StringContent(email), nameof(PatientRequestDto.UserName));
            form.Add(new StringContent(email), nameof(PatientRequestDto.Email));
            form.Add(new StringContent($"012{Random.Shared.Next(10000000, 99999999)}"), nameof(PatientRequestDto.PhoneNumber));
            form.Add(new StringContent(passportNo), nameof(PatientRequestDto.PassportNumber));
            form.Add(new StringContent(((int)Gender.Male).ToString()), nameof(PatientRequestDto.Gender));
            form.Add(new StringContent(((int)BloodType.O_Negative).ToString()), nameof(PatientRequestDto.BloodType));
            form.Add(new StringContent(((int)SocialStatus.Single).ToString()), nameof(PatientRequestDto.SocialStatus));
            form.Add(new StringContent(new DateTime(1988, 3, 22).ToString("O")), nameof(PatientRequestDto.DateOfBirth));
            form.Add(new StringContent("Diplomat"), nameof(PatientRequestDto.Occupation));
            form.Add(new StringContent("Zamalek Embassy Area"), nameof(PatientRequestDto.Address));

            // Act
            var response = await adminClient.PostAsync("/api/patients", form);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await response.Content.ReadFromJsonAsync<PatientCreateResponseDto>();
            created.Should().NotBeNull();

            var getRes = await adminClient.GetAsync($"/api/patients/{created!.PatientId}");
            getRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var details = await getRes.Content.ReadFromJsonAsync<PatientResponseDto>();
            details!.PassportNumber.Should().Be(passportNo);
            details.NationalId.Should().BeNull();
            details.BloodType.Should().Be(BloodType.O_Negative);
        }

        [Fact]
        public async Task Admin_CreatePatient_WithDuplicateNationalId_ReturnsBadRequest()
        {
            // Arrange: Existing patient has NationalId "11111111111111"
            var adminClient = _factory.CreateAdminClient();
            var email = $"dup_nid_{Guid.NewGuid():N}@test.local";

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent("Duplicate National ID User"), nameof(PatientRequestDto.FullName));
            form.Add(new StringContent(email), nameof(PatientRequestDto.UserName));
            form.Add(new StringContent(email), nameof(PatientRequestDto.Email));
            form.Add(new StringContent($"011{Random.Shared.Next(10000000, 99999999)}"), nameof(PatientRequestDto.PhoneNumber));
            form.Add(new StringContent("11111111111111"), nameof(PatientRequestDto.NationalId)); // Duplicate
            form.Add(new StringContent(((int)Gender.Female).ToString()), nameof(PatientRequestDto.Gender));
            form.Add(new StringContent(new DateTime(1992, 1, 1).ToString("O")), nameof(PatientRequestDto.DateOfBirth));

            // Act
            var response = await adminClient.PostAsync("/api/patients", form);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task SearchPatients_ByMrnOrNationalId_ReturnsExpectedRecord()
        {
            // Arrange: Query for seeded Patient A by MRN "MRN-2026-00001"
            var adminClient = _factory.CreateAdminClient();

            // Act
            var response = await adminClient.GetAsync("/api/patients?search=MRN-2026-00001&page=1&pageSize=10");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var paged = await response.Content.ReadFromJsonAsync<PagedPatientResponse>();
            paged.Should().NotBeNull();
            paged!.Data.Should().ContainSingle(p => p.MedicalRecordNumber == "MRN-2026-00001");
        }
    }
}
