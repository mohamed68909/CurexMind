using CurexMind.API.Contracts.Inpatient;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class InpatientAdmissionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public InpatientAdmissionIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanAdmitPatient_AndOccupancyMapReflectsOccupiedBed()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var bedId = CustomWebApplicationFactory.InpatientBed1Id;
            var doctorId = CustomWebApplicationFactory.DoctorId;

            var admitReq = new AdmitPatientRequest(
                PatientId: patientId,
                BedId: bedId,
                AdmittingDoctorId: doctorId,
                Department: "Cardiology Inpatient Ward",
                AdmissionDiagnosis: "Acute decompensated heart failure requiring IV diuresis",
                EstimatedStayDays: 4,
                Notes: "Admitted from Cardiology Outpatient Clinic"
            );

            // Act 1: Admit Patient
            var admitRes = await doctorClient.PostAsJsonAsync("/api/inpatient/admissions", admitReq);

            // Assert 1
            admitRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var stay = await admitRes.Content.ReadFromJsonAsync<InpatientStayResponse>();
            stay.Should().NotBeNull();
            stay!.PatientId.Should().Be(patientId);
            stay.BedNumber.Should().Be("Bed-A");
            stay.Status.Should().Be(StayStatus.Active);

            // Act 2: Query Ward/Bed Occupancy Map
            var mapRes = await doctorClient.GetAsync("/api/inpatient/wards/occupancy-map");
            mapRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var wards = await mapRes.Content.ReadFromJsonAsync<List<WardBedMapResponse>>();
            wards.Should().NotBeNull();
            wards!.Should().NotBeEmpty();

            var ward = wards.First(w => w.ClinicId == CustomWebApplicationFactory.TestClinicId);
            ward.OccupiedBeds.Should().BeGreaterOrEqualTo(1);
        }
    }
}
