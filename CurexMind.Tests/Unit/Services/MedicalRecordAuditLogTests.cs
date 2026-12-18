using CurexMind.API.Entities;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class MedicalRecordAuditLogTests
    {
        [Fact]
        public async Task MedicalRecordAuditLog_CanBeSavedAndQueried()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient
            {
                PatientId = Guid.NewGuid(),
                MedicalRecordNumber = "MRN-AUDIT-001"
            };
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var auditLog = new MedicalRecordAuditLog
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                AccessedByUserId = "Doctor_User_123",
                Action = "ViewedUnifiedEHR",
                ResourceName = "UnifiedEHR",
                CorrelationId = "req-corr-999",
                AccessReason = "Routine clinical consult"
            };

            // Act
            db.MedicalRecordAuditLogs.Add(auditLog);
            await db.SaveChangesAsync();

            var retrieved = await db.MedicalRecordAuditLogs.FirstOrDefaultAsync(a => a.Id == auditLog.Id);

            // Assert
            retrieved.Should().NotBeNull();
            retrieved!.CorrelationId.Should().Be("req-corr-999");
            retrieved.Action.Should().Be("ViewedUnifiedEHR");
            retrieved.ResourceName.Should().Be("UnifiedEHR");
        }

        [Fact]
        public async Task MedicalRecordAuditLog_WhenModified_ThrowsInvalidOperationException()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient
            {
                PatientId = Guid.NewGuid(),
                MedicalRecordNumber = "MRN-AUDIT-002"
            };
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var auditLog = new MedicalRecordAuditLog
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                AccessedByUserId = "Doctor_User_456",
                Action = "ViewedEHR",
                CorrelationId = "req-corr-111"
            };
            db.MedicalRecordAuditLogs.Add(auditLog);
            await db.SaveChangesAsync();

            // Act: Attempt to modify the immutable audit record
            auditLog.Action = "TamperedAction";
            db.MedicalRecordAuditLogs.Update(auditLog);

            Func<Task> act = async () => await db.SaveChangesAsync();

            // Assert: Must throw HIPAA violation exception
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*HIPAA Audit Trail Violation*");
        }

        [Fact]
        public async Task MedicalRecordAuditLog_WhenDeleted_ThrowsInvalidOperationException()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient
            {
                PatientId = Guid.NewGuid(),
                MedicalRecordNumber = "MRN-AUDIT-003"
            };
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var auditLog = new MedicalRecordAuditLog
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                AccessedByUserId = "Doctor_User_789",
                Action = "ExportedChart",
                CorrelationId = "req-corr-222"
            };
            db.MedicalRecordAuditLogs.Add(auditLog);
            await db.SaveChangesAsync();

            // Act: Attempt to delete the immutable audit record
            db.MedicalRecordAuditLogs.Remove(auditLog);

            Func<Task> act = async () => await db.SaveChangesAsync();

            // Assert: Must throw HIPAA violation exception
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*HIPAA Audit Trail Violation*");
        }
    }
}
