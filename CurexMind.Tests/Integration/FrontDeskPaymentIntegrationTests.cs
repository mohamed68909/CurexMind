using CurexMind.API.Contracts.ReceptionistWorkflow;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class FrontDeskPaymentIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public FrontDeskPaymentIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanCollectConsultationFee_AndGenerateReceipt()
        {
            // Arrange
            var receptionistClient = _factory.CreateReceptionistClient();
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;
            var doctorId = CustomWebApplicationFactory.DoctorId;

            // 1. Quick register to get a consultation invoice
            var walkInReq = new QuickWalkInPatientRequest(
                FullName: "Billing Test Patient",
                PhoneNumber: "01122334455",
                Gender: Gender.Female,
                DateOfBirth: new DateTime(1985, 3, 15),
                TargetClinicId: clinicId,
                TargetDoctorId: doctorId
            );

            var regRes = await receptionistClient.PostAsJsonAsync("/api/receptionist/patients/quick-register", walkInReq);
            regRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var reg = await regRes.Content.ReadFromJsonAsync<QuickWalkInResponse>();
            reg.Should().NotBeNull();
            reg!.ConsultationInvoiceId.Should().NotBeNull();

            // 2. Open Cash Drawer Shift
            var openShiftReq = new OpenCashDrawerShiftRequest(OpeningBalance: 500m, Notes: "Morning Shift");
            await receptionistClient.PostAsJsonAsync("/api/receptionist/shifts/open", openShiftReq);

            // 3. Collect Payment via Cash
            var payReq = new CollectFrontDeskFeeRequest(
                InvoiceId: reg.ConsultationInvoiceId!.Value,
                Amount: 500m,
                PaymentMethod: PaymentMethod.Cash,
                Notes: "Paid full consultation fee"
            );

            var payRes = await receptionistClient.PostAsJsonAsync("/api/receptionist/payments/collect-fee", payReq);

            // Assert
            payRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var receipt = await payRes.Content.ReadFromJsonAsync<FrontDeskReceiptResponse>();
            receipt.Should().NotBeNull();
            receipt!.AmountPaid.Should().Be(500m);
            receipt.PaymentMethod.Should().Be(PaymentMethod.Cash);
            receipt.RemainingBalance.Should().Be(0m);
            receipt.PrintableReceipt.Should().Contain("CUREXMIND PAYMENT RECEIPT");
            receipt.PrintableReceipt.Should().Contain("Billing Test Patient");
        }
    }
}
