using CurexMind.API.Contracts.Inventory;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class BiomedicalAssetCalibrationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public BiomedicalAssetCalibrationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Manager_CanRegisterBiomedicalAsset_AndLogCalibrationService()
        {
            // Arrange
            var mgrClient = _factory.CreateManagerClient();

            // 1. Create Biomedical Asset: Biphasic Defibrillator
            var assetReq = new CreateBiomedicalAssetRequest(
                AssetTag: $"DEFIB-{Guid.NewGuid().ToString()[..6].ToUpper()}",
                EquipmentName: "Biphasic Monitor/Defibrillator",
                Model: "Zoll R Series Plus",
                SerialNumber: "SN-ZOLL-99281",
                Manufacturer: "Zoll Medical",
                DepartmentLocation: "Emergency Resuscitation Bay 1",
                NextMaintenanceDueDate: DateTime.UtcNow.AddMonths(6),
                NextCalibrationDueDate: DateTime.UtcNow.AddMonths(12)
            );

            var createRes = await mgrClient.PostAsJsonAsync("/api/inventory/biomedical/assets", assetReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var asset = await createRes.Content.ReadFromJsonAsync<BiomedicalAssetResponse>();
            asset.Should().NotBeNull();
            asset!.Status.Should().Be(BiomedicalEquipmentStatus.Operational);

            // 2. Log Periodic Calibration Inspection
            var logReq = new CreateBiomedicalMaintenanceLogRequest(
                MaintenanceType: BiomedicalMaintenanceType.Calibration,
                TechnicianName: "Eng. Tarek Mahmoud",
                VendorName: "BioMed Calibration Technologies Egypt",
                CalibrationCertificateNumber: "CAL-CERT-2026-8819",
                PassedSafetyInspection: true,
                WorkNotes: "Joules energy delivery verified across 50J-200J. Electrical leakage test compliant with IEC 60601.",
                CostEGP: 1200.0m,
                NextScheduledServiceDate: DateTime.UtcNow.AddYears(1)
            );

            var logRes = await mgrClient.PostAsJsonAsync($"/api/inventory/biomedical/assets/{asset.Id}/maintenance-logs", logReq);
            logRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var log = await logRes.Content.ReadFromJsonAsync<BiomedicalMaintenanceLogResponse>();
            log.Should().NotBeNull();
            log!.PassedSafetyInspection.Should().BeTrue();
            log.CalibrationCertificateNumber.Should().Be("CAL-CERT-2026-8819");
        }
    }
}
