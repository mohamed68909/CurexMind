using CurexMind.API.Entities;
using CurexMind.API.Helpers;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class ArabicPatientSearchTests
    {
        [Theory]
        [InlineData("أَحْمَدُ عَلِيّ", "احمد علي")]
        [InlineData("إبراهيم مُحَمَّد", "ابراهيم محمد")]
        [InlineData("فاطمة الزهراء", "فاطمه الزهراء")]
        [InlineData("منى يحيى", "مني يحيي")]
        public void NormalizeArabic_NormalizesDiacriticsAndCharacterVariations(string rawInput, string expectedNormalized)
        {
            var result = ArabicSearchHelper.NormalizeArabic(rawInput);
            result.Should().Be(expectedNormalized);
        }

        [Fact]
        public async Task FastSearchPatientsAsync_MatchesDiacriticsAndSpellingVariations()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = "أحمد علي إبراهيم",
                PhoneNumber = "01012345678"
            };
            var patient = new Patient
            {
                PatientId = Guid.NewGuid(),
                MedicalRecordNumber = "MRN-AR-001",
                User = user
            };

            db.Users.Add(user);
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var service = new ReceptionistWorkflowService(db, null!, NullLogger<ReceptionistWorkflowService>.Instance);

            // Act - Search using different Alef/Yaa spelling without Tashkeel
            var searchResult = await service.FastSearchPatientsAsync("احمد على ابراهيم", CancellationToken.None);

            // Assert
            searchResult.IsSuccess.Should().BeTrue();
            searchResult.Value.Should().ContainSingle(p => p.MedicalRecordNumber == "MRN-AR-001");
            searchResult.Value[0].MatchScore.Should().BeGreaterThanOrEqualTo(0.85);
        }

        [Fact]
        public async Task FastSearchPatientsAsync_MatchesPhoneWithCountryCodeOrLeadingZeros()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = "محمود حسن",
                PhoneNumber = "01123456789"
            };
            var patient = new Patient
            {
                PatientId = Guid.NewGuid(),
                MedicalRecordNumber = "MRN-AR-002",
                User = user
            };

            db.Users.Add(user);
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var service = new ReceptionistWorkflowService(db, null!, NullLogger<ReceptionistWorkflowService>.Instance);

            // Act - Search with international prefix +20
            var searchResult = await service.FastSearchPatientsAsync("+201123456789", CancellationToken.None);

            // Assert
            searchResult.IsSuccess.Should().BeTrue();
            searchResult.Value.Should().ContainSingle(p => p.MedicalRecordNumber == "MRN-AR-002");
            searchResult.Value[0].MatchType.Should().Be("ExactPhone");
        }
    }
}
