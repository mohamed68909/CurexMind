using CurexMind.API.Contracts.ReceptionistWorkflow;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class QuickWalkInRegistrationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public QuickWalkInRegistrationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanQuickRegisterWalkInPatient_AndGenerateQueueTokenSlip()
        {
            // Arrange
            var receptionistClient = _factory.CreateReceptionistClient();
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;
            var doctorId = CustomWebApplicationFactory.DoctorId;

            var walkInReq = new QuickWalkInPatientRequest(
                FullName: "Walkin Test Patient",
                PhoneNumber: "01099887766",
                Gender: Gender.Male,
                DateOfBirth: new DateTime(1990, 5, 20),
                NationalId: "29005201234567",
                BloodType: BloodType.O_Positive,
                TargetClinicId: clinicId,
                TargetDoctorId: doctorId,
                ReasonForVisit: "Acute headache and high blood pressure"
            );

            // Act
            var res = await receptionistClient.PostAsJsonAsync("/api/receptionist/patients/quick-register", walkInReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var walkInRes = await res.Content.ReadFromJsonAsync<QuickWalkInResponse>();
            walkInRes.Should().NotBeNull();
            walkInRes!.MedicalRecordNumber.Should().StartWith("MRN-");
            walkInRes.QueueToken.Should().NotBeNull();
            walkInRes.QueueToken!.TokenNumber.Should().NotBeNullOrEmpty();
            walkInRes.QueueToken.PrintableSlip.Should().Contain("CUREXMIND MEDICAL CENTER");
            walkInRes.QueueToken.PrintableSlip.Should().Contain("Walkin Test Patient");
            walkInRes.ConsultationInvoiceId.Should().NotBeNull();
        }
    }
}
