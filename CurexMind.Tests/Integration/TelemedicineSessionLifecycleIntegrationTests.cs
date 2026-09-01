using CurexMind.API.Contracts.Telemedicine;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class TelemedicineSessionLifecycleIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public TelemedicineSessionLifecycleIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndPatient_CanExecuteCompleteTelemedicineConsultationLifecycle()
        {
            // Arrange
            var recClient = _factory.CreateReceptionistClient();
            var docClient = _factory.CreateDoctorClient();
            var patClient = _factory.CreatePatientClient(CustomWebApplicationFactory.PatientAPatientId);
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorDoctorId;

            // 1. Schedule Telemedicine Session
            var sessReq = new CreateTelemedicineSessionRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                AppointmentId: null,
                ScheduledStartTime: DateTime.UtcNow.AddMinutes(15),
                Provider: VirtualRoomProvider.InternalWebRtc
            );

            var sessRes = await recClient.PostAsJsonAsync("/api/telemedicine/sessions", sessReq);
            sessRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var session = await sessRes.Content.ReadFromJsonAsync<TelemedicineSessionResponse>();
            session.Should().NotBeNull();
            session!.SessionCode.Should().StartWith("TELE-");
            session.Status.Should().Be(TelemedicineSessionStatus.Scheduled);
            session.RoomUrl.Should().Contain("telehealth.curexmind.org");

            // 2. Patient Checks in with Electronic Informed Consent
            var checkInReq = new PatientCheckInRequest(
                AgreeToInformedConsent: true,
                PatientDeviceNotes: "Camera and Microphone tested successfully on Safari iOS."
            );

            var checkInRes = await patClient.PostAsJsonAsync($"/api/telemedicine/sessions/{session.Id}/check-in", checkInReq);
            checkInRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var checkedInSess = await checkInRes.Content.ReadFromJsonAsync<TelemedicineSessionResponse>();
            checkedInSess.Should().NotBeNull();
            checkedInSess!.Status.Should().Be(TelemedicineSessionStatus.InWaitingRoom);
            checkedInSess.InformedConsentObtained.Should().BeTrue();

            // 3. Doctor starts consultation session
            var startRes = await docClient.PostAsync($"/api/telemedicine/sessions/{session.Id}/start", null);
            startRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var startedSess = await startRes.Content.ReadFromJsonAsync<TelemedicineSessionResponse>();
            startedSess.Should().NotBeNull();
            startedSess!.Status.Should().Be(TelemedicineSessionStatus.InProgress);
            startedSess.ActualStartTime.Should().NotBeNull();

            // 4. Doctor completes consultation with clinical notes and fee billing
            var completeReq = new CompleteConsultationRequest(
                DoctorConsultationNotes: "Follow-up for well-controlled Type 2 Diabetes. Patient reports good adherence to Metformin. Fasting glucose log reviewed. Advised to continue current regimen and follow up in 3 months.",
                PrescriptionId: null,
                ConsultationFeeEGP: 350.0m
            );

            var completeRes = await docClient.PostAsJsonAsync($"/api/telemedicine/sessions/{session.Id}/complete", completeReq);
            completeRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var completedSess = await completeRes.Content.ReadFromJsonAsync<TelemedicineSessionResponse>();
            completedSess.Should().NotBeNull();
            completedSess!.Status.Should().Be(TelemedicineSessionStatus.Completed);
            completedSess.DurationMinutes.Should().BeGreaterThanOrEqualTo(1);
            completedSess.DoctorConsultationNotes.Should().Contain("Type 2 Diabetes");
            completedSess.IsBilled.Should().BeTrue();
        }
    }
}
