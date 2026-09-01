using CurexMind.API.Contracts.Quality;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class AntimicrobialStewardshipAspIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public AntimicrobialStewardshipAspIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndIdSpecialist_CanRequestAndReviewRestrictedAntibioticPreAuth()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var mgrClient = _factory.CreateManagerClient(); // Manager has Quality.ManageAsp
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Doctor requests restricted antibiotic pre-authorization: Meropenem 1g IV q8h
            var req = new RequestAspPreAuthRequest(
                PatientId: patientId,
                PrescriptionId: null,
                RestrictedDrugName: "Meropenem 1g IV q8h",
                RequestedByDoctorId: CustomWebApplicationFactory.DoctorDoctorId,
                ClinicalIndication: "Severe intra-abdominal sepsis with ESBL E. coli confirmed on peritoneal fluid culture.",
                MicrobiologyCultureResult: "Peritoneal fluid culture: Extended-Spectrum Beta-Lactamase (ESBL) producing Escherichia coli. Resistant to Ceftriaxone & Ciprofloxacin. Sensitive to Meropenem & Amikacin.",
                RequestedDurationDays: 7
            );

            var reqRes = await docClient.PostAsJsonAsync("/api/quality/asp/pre-auths", req);
            reqRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var preAuth = await reqRes.Content.ReadFromJsonAsync<AspPreAuthResponse>();
            preAuth.Should().NotBeNull();
            preAuth!.RestrictedDrugName.Should().Be("Meropenem 1g IV q8h");
            preAuth.Status.Should().Be(AspRestrictionStatus.PendingApproval);

            // 2. Infectious Disease Specialist reviews and approves ASP Pre-Auth
            var reviewReq = new ReviewAspPreAuthRequest(
                IsApproved: true,
                ApprovedDurationDays: 7,
                ReviewNotes: "Appropriate indication for ESBL peritonitis. Approved for 7 days course. Recommend therapeutic drug monitoring and de-escalation upon clinical improvement."
            );

            var reviewRes = await mgrClient.PostAsJsonAsync($"/api/quality/asp/pre-auths/{preAuth.Id}/review", reviewReq);
            reviewRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var reviewedPreAuth = await reviewRes.Content.ReadFromJsonAsync<AspPreAuthResponse>();
            reviewedPreAuth.Should().NotBeNull();
            reviewedPreAuth!.Status.Should().Be(AspRestrictionStatus.Approved);
            reviewedPreAuth.ApprovedDurationDays.Should().Be(7);
            reviewedPreAuth.ReviewNotes.Should().Contain("Approved for 7 days course");
        }
    }
}
