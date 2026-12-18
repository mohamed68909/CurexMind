using CurexMind.API.Entities;
using CurexMind.API.Helpers;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class FieldLevelEncryptionTests
    {
        [Fact]
        public void AesEncryptionService_Encrypt_ProducesEncryptedOutputWithPrefix()
        {
            // Arrange
            var service = new AesEncryptionService();
            var rawNationalId = "29812345678901";

            // Act
            var encrypted = service.Encrypt(rawNationalId);

            // Assert
            encrypted.Should().NotBeNull();
            encrypted.Should().StartWith("ENC:");
            encrypted.Should().NotBe(rawNationalId);
        }

        [Fact]
        public void AesEncryptionService_Decrypt_RestoresOriginalPlainText()
        {
            // Arrange
            var service = new AesEncryptionService();
            var sensitiveData = "Confidential Medical Diagnosis: Type 2 Diabetes with Neuropathy";

            // Act
            var encrypted = service.Encrypt(sensitiveData);
            var decrypted = service.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(sensitiveData);
        }

        [Fact]
        public void AesEncryptionService_Decrypt_WhenLegacyPlainText_ReturnsOriginalText()
        {
            // Arrange
            var service = new AesEncryptionService();
            var legacyPlainText = "PlainUnencryptedNationalId123456";

            // Act
            var decrypted = service.Decrypt(legacyPlainText);

            // Assert
            decrypted.Should().Be(legacyPlainText);
        }

        [Fact]
        public async Task EfCore_PatientNationalIdAndAddress_AreEncryptedTransparently()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient
            {
                PatientId = Guid.NewGuid(),
                MedicalRecordNumber = "MRN-TEST-9999",
                NationalId = "29901011234567",
                Address = "123 Confidential Street, Cairo",
                Notes = "Secret Patient Medical History Note"
            };

            // Act - Save to Database
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            // Query from Database
            var retrieved = await db.Patients.FirstOrDefaultAsync(p => p.PatientId == patient.PatientId);

            // Assert
            retrieved.Should().NotBeNull();
            retrieved!.NationalId.Should().Be("29901011234567");
            retrieved.Address.Should().Be("123 Confidential Street, Cairo");
            retrieved.Notes.Should().Be("Secret Patient Medical History Note");
        }
    }
}
