using CurexMind.API.Contracts.EMPI;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class PatientPortalSecureMessagingIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PatientPortalSecureMessagingIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task PatientAndDoctor_CanExchangeSecurePortalMessages_AndTrackReadReceipts()
        {
            // Arrange
            var patClient = _factory.CreatePatientClient(
                CustomWebApplicationFactory.PatientAPatientId,
                CustomWebApplicationFactory.PatientAUserId,
                "patienta@test.curexmind.local");
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorDoctorId;

            // 1. Patient sends secure message to Doctor
            var msgReq = new SendPortalMessageRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                SenderType: PortalMessageSenderType.Patient,
                Subject: "Question regarding Metformin dosage with meals",
                MessageBody: "Dear Dr. Tarek, should I take the 500mg Metformin tablet immediately before breakfast or after eating? Thank you."
            );

            var sendRes = await patClient.PostAsJsonAsync("/api/portal/messages", msgReq);
            sendRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var msg = await sendRes.Content.ReadFromJsonAsync<PortalMessageResponse>();
            msg.Should().NotBeNull();
            msg!.Subject.Should().Be("Question regarding Metformin dosage with meals");
            msg.IsRead.Should().BeFalse();

            // 2. Doctor views patient messages
            var getRes = await docClient.GetAsync($"/api/portal/messages/patient/{patientId}");
            getRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var messages = await getRes.Content.ReadFromJsonAsync<List<PortalMessageResponse>>();
            messages.Should().Contain(m => m.Id == msg.Id);

            // 3. Doctor marks message as read
            var readRes = await docClient.PostAsync($"/api/portal/messages/{msg.Id}/read", null);
            readRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var readMsg = await readRes.Content.ReadFromJsonAsync<PortalMessageResponse>();
            readMsg.Should().NotBeNull();
            readMsg!.IsRead.Should().BeTrue();
            readMsg.ReadAt.Should().NotBeNull();

            // 4. Doctor sends reply to Patient
            var replyReq = new SendPortalMessageRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                SenderType: PortalMessageSenderType.Doctor,
                Subject: "RE: Question regarding Metformin dosage with meals",
                MessageBody: "Dear Patient, please take Metformin with or immediately after your meal to minimize any stomach upset. Best regards, Dr. Tarek."
            );

            var replyRes = await docClient.PostAsJsonAsync("/api/portal/messages", replyReq);
            replyRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var reply = await replyRes.Content.ReadFromJsonAsync<PortalMessageResponse>();
            reply.Should().NotBeNull();
            reply!.SenderType.Should().Be(PortalMessageSenderType.Doctor);
        }
    }
}
