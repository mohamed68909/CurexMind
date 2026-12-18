using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Services;
using CurexMind.API.Services.Interface;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class LiveQueueHubTests
    {
        private class TestQueueNotificationService : IQueueNotificationService
        {
            public PatientCalledBroadcastDto? LastPatientCalled { get; private set; }
            public List<QueueStateChangedBroadcastDto> StateChanges { get; } = new();

            public Task NotifyPatientCalledAsync(PatientCalledBroadcastDto payload, CancellationToken cancellationToken = default)
            {
                LastPatientCalled = payload;
                return Task.CompletedTask;
            }

            public Task NotifyQueueStateChangedAsync(QueueStateChangedBroadcastDto payload, CancellationToken cancellationToken = default)
            {
                StateChanges.Add(payload);
                return Task.CompletedTask;
            }

            public Task NotifyDoctorQueueUpdatedAsync(Guid doctorId, DoctorQueueSummaryResponse summary, CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task CallPatientAsync_PublishesPatientCalledBroadcastWithAudioChime()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), MedicalRecordNumber = "MRN-Q-01" };
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "أحمد إبراهيم" };
            patient.User = user;

            var doctorUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "د. مجدي يعقوب" };
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "عيادة القلب 1", Location = "104" };
            var doctor = new Doctor { Id = Guid.NewGuid(), FullName = "د. مجدي يعقوب", ClinicId = clinic.Id, Clinic = clinic, User = doctorUser };

            var queueEntry = new PatientQueueEntry
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ClinicId = clinic.Id,
                QueueNumber = 12,
                Status = QueueStatus.Waiting,
                QueueDate = DateTime.UtcNow.Date,
                CheckInTime = DateTime.UtcNow
            };

            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            db.Clinics.Add(clinic);
            db.PatientQueueEntries.Add(queueEntry);
            await db.SaveChangesAsync();

            var fakeNotifier = new TestQueueNotificationService();
            var service = new PatientQueueService(db, fakeNotifier, NullLogger<PatientQueueService>.Instance);

            // Act
            var result = await service.CallPatientAsync(queueEntry.Id, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Status.Should().Be(QueueStatus.Called);

            fakeNotifier.LastPatientCalled.Should().NotBeNull();
            fakeNotifier.LastPatientCalled!.QueueNumber.Should().Be(12);
            fakeNotifier.LastPatientCalled.DoctorName.Should().Be("د. مجدي يعقوب");
            fakeNotifier.LastPatientCalled.ClinicName.Should().Be("عيادة القلب 1");
            fakeNotifier.LastPatientCalled.RoomNumber.Should().Be("104");
            fakeNotifier.LastPatientCalled.ChimeAudioAlert.Should().Be("ding-dong-call");
        }

        [Fact]
        public async Task QueueTransitions_PublishStateChangedBroadcasts()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), MedicalRecordNumber = "MRN-Q-02" };
            var patientUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Patient Two" };
            patient.User = patientUser;

            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "ENT Clinic", Location = "202" };
            var doctorUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Adams" };
            var doctor = new Doctor { Id = Guid.NewGuid(), FullName = "Dr. Adams", ClinicId = clinic.Id, Clinic = clinic, User = doctorUser };

            var queueEntry = new PatientQueueEntry
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ClinicId = clinic.Id,
                QueueNumber = 5,
                Status = QueueStatus.Waiting,
                QueueDate = DateTime.UtcNow.Date,
                CheckInTime = DateTime.UtcNow
            };

            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            db.Clinics.Add(clinic);
            db.PatientQueueEntries.Add(queueEntry);
            await db.SaveChangesAsync();

            var fakeNotifier = new TestQueueNotificationService();
            var service = new PatientQueueService(db, fakeNotifier, NullLogger<PatientQueueService>.Instance);

            // Act - Start Consultation
            var startRes = await service.StartConsultationAsync(queueEntry.Id, CancellationToken.None);
            startRes.IsSuccess.Should().BeTrue();

            // Act - Complete Consultation
            var completeRes = await service.CompleteConsultationAsync(queueEntry.Id, CancellationToken.None);
            completeRes.IsSuccess.Should().BeTrue();

            // Assert
            fakeNotifier.StateChanges.Should().HaveCount(2);
            fakeNotifier.StateChanges[0].EventType.Should().Be("ConsultationStarted");
            fakeNotifier.StateChanges[1].EventType.Should().Be("ConsultationCompleted");
        }
    }
}
