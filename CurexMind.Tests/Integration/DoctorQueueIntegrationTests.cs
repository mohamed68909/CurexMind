using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class DoctorQueueIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DoctorQueueIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ReceptionistAndDoctor_CanManagePatientQueueLifecycle()
        {
            // Arrange
            var receptionistClient = _factory.CreateReceptionistClient();
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorId;
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;

            // Act 1: Receptionist checks in patient
            var checkInReq = new CheckInPatientQueueRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                ClinicId: clinicId,
                Notes: "Patient arrived 10 mins early"
            );

            var checkInRes = await receptionistClient.PostAsJsonAsync("/api/doctor-workbench/queue/check-in", checkInReq);
            checkInRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var queueEntry = await checkInRes.Content.ReadFromJsonAsync<PatientQueueResponse>();
            queueEntry.Should().NotBeNull();
            queueEntry!.Status.Should().Be(QueueStatus.Waiting);
            queueEntry.QueueNumber.Should().BeGreaterThan(0);

            // Act 2: Doctor calls the patient
            var callRes = await doctorClient.PostAsync($"/api/doctor-workbench/queue/{queueEntry.Id}/call", null);
            callRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var called = await callRes.Content.ReadFromJsonAsync<PatientQueueResponse>();
            called!.Status.Should().Be(QueueStatus.Called);

            // Act 3: Doctor starts consultation
            var startRes = await doctorClient.PostAsync($"/api/doctor-workbench/queue/{queueEntry.Id}/start", null);
            startRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var started = await startRes.Content.ReadFromJsonAsync<PatientQueueResponse>();
            started!.Status.Should().Be(QueueStatus.InConsultation);

            // Act 4: Doctor views daily workbench summary
            var workbenchRes = await doctorClient.GetAsync($"/api/doctor-workbench/doctors/{doctorId}/daily-queue");
            workbenchRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var summary = await workbenchRes.Content.ReadFromJsonAsync<DoctorQueueSummaryResponse>();
            summary.Should().NotBeNull();
            summary!.TotalInConsultation.Should().Be(1);
            summary.CurrentPatient.Should().NotBeNull();
            summary.CurrentPatient!.PatientId.Should().Be(patientId);

            // Act 5: Doctor completes consultation
            var completeRes = await doctorClient.PostAsync($"/api/doctor-workbench/queue/{queueEntry.Id}/complete", null);
            completeRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var completed = await completeRes.Content.ReadFromJsonAsync<PatientQueueResponse>();
            completed!.Status.Should().Be(QueueStatus.Completed);
        }
    }
}
