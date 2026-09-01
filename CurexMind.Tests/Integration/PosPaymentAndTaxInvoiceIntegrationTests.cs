using CurexMind.API.Contracts.Billing;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class PosPaymentAndTaxInvoiceIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PosPaymentAndTaxInvoiceIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanCollectPosPayment_AndPrintOfficialTaxInvoice()
        {
            // Arrange
            var recepClient = _factory.CreateReceptionistClient();
            var invoiceId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var serviceType = new ServiceType
                {
                    Id = Guid.NewGuid(),
                    Name = "General Examination"
                };
                db.ServiceTypes.Add(serviceType);

                var invoice = new Invoice
                {
                    Id = invoiceId,
                    InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMM}-99001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    ServiceTypeId = serviceType.Id,
                    InvoiceDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(7),
                    TotalAmountEGP = 570.0m,
                    DiscountEGP = 0m,
                    FinalAmountEGP = 570.0m,
                    PaidAmountEGP = 0m,
                    Status = InvoiceStatus.Due
                };
                db.Invoices.Add(invoice);
                await db.SaveChangesAsync();
            }

            // 1. Collect POS Partial Payment (Cash: 300 EGP)
            var payReq1 = new CollectInvoicePaymentRequest(
                AmountPaidEGP: 300.0m,
                PaymentMethod: PaymentTenderType.Cash,
                TransactionReference: "POS-CASH-001",
                ReceiptNotes: "Collected at reception desk 1"
            );

            var payRes1 = await recepClient.PostAsJsonAsync($"/api/billing/invoices/{invoiceId}/payments", payReq1);
            payRes1.StatusCode.Should().Be(HttpStatusCode.Created);
            var receipt1 = await payRes1.Content.ReadFromJsonAsync<PatientReceiptResponse>();
            receipt1.Should().NotBeNull();
            receipt1!.ReceiptNumber.Should().StartWith("RCT-");
            receipt1.AmountPaidEGP.Should().Be(300.0m);

            // 2. Collect Remaining Balance via InstaPay / Electronic Wallet (270 EGP)
            var payReq2 = new CollectInvoicePaymentRequest(
                AmountPaidEGP: 270.0m,
                PaymentMethod: PaymentTenderType.ElectronicWallet,
                TransactionReference: "INSTAPAY-TX-883921",
                ReceiptNotes: "InstaPay confirmed via QR terminal"
            );

            var payRes2 = await recepClient.PostAsJsonAsync($"/api/billing/invoices/{invoiceId}/payments", payReq2);
            payRes2.StatusCode.Should().Be(HttpStatusCode.Created);
            var receipt2 = await payRes2.Content.ReadFromJsonAsync<PatientReceiptResponse>();
            receipt2.Should().NotBeNull();
            receipt2!.AmountPaidEGP.Should().Be(270.0m);

            // 3. Generate Official Printable Tax Invoice
            var printRes = await recepClient.GetAsync($"/api/billing/invoices/{invoiceId}/tax-invoice/print");
            printRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var printDto = await printRes.Content.ReadFromJsonAsync<TaxInvoicePrintResponse>();
            printDto.Should().NotBeNull();
            printDto!.InvoiceNumber.Should().Be($"INV-{DateTime.UtcNow:yyyyMM}-99001");
            printDto.AmountPaidEGP.Should().Be(570.0m);
            printDto.RemainingBalanceEGP.Should().Be(0.0m);
            printDto.Receipts.Should().HaveCount(2);
            printDto.QrCodeBase64.Should().NotBeNullOrEmpty();
            printDto.PrintableHtmlInvoice.Should().Contain("فاتورة ضريبية إلكترونية معتمدة");
            printDto.PrintableHtmlInvoice.Should().Contain("INSTAPAY-TX-883921");
        }
    }
}
