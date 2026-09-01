using CurexMind.API.Contracts.ReceptionistWorkflow;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class CashDrawerShiftIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public CashDrawerShiftIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanManageCashDrawerShiftLifecycle_AndCalculateVariance()
        {
            // Arrange
            var receptionistId = Guid.NewGuid().ToString();
            var receptionistClient = _factory.CreateReceptionistClient(receptionistId, "receptionist.shift@test.curexmind.local");

            // 1. Open Shift with Opening Balance of 1,000 EGP
            var openReq = new OpenCashDrawerShiftRequest(OpeningBalance: 1000m, Notes: "Starting morning shift with float");
            var openRes = await receptionistClient.PostAsJsonAsync("/api/receptionist/shifts/open", openReq);
            openRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var openedShift = await openRes.Content.ReadFromJsonAsync<CashDrawerShiftResponse>();
            openedShift.Should().NotBeNull();
            openedShift!.Status.Should().Be(ShiftStatus.Open);
            openedShift.OpeningBalance.Should().Be(1000m);

            // 2. Query Current Shift
            var currentRes = await receptionistClient.GetAsync("/api/receptionist/shifts/current");
            currentRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var currentShift = await currentRes.Content.ReadFromJsonAsync<CashDrawerShiftResponse>();
            currentShift!.Id.Should().Be(openedShift.Id);

            // 3. Close Shift with Actual Cash of 1,020 EGP (+20 EGP overage)
            var closeReq = new CloseCashDrawerShiftRequest(ActualClosingCash: 1020m, Notes: "Cash counted: 20 EGP surplus");
            var closeRes = await receptionistClient.PostAsJsonAsync("/api/receptionist/shifts/close", closeReq);
            closeRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var closedShift = await closeRes.Content.ReadFromJsonAsync<CashDrawerShiftResponse>();
            closedShift.Should().NotBeNull();
            closedShift!.Status.Should().Be(ShiftStatus.Closed);
            closedShift.ExpectedClosingCash.Should().Be(1000m);
            closedShift.ActualClosingCash.Should().Be(1020m);
            closedShift.VarianceAmount.Should().Be(20m);
        }
    }
}
