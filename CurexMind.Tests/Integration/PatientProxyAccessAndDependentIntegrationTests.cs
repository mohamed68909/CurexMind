using CurexMind.API.Contracts.EMPI;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class PatientProxyAccessAndDependentIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PatientProxyAccessAndDependentIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Patient_CanGrantAndRevokeFamilyProxyAccess()
        {
            // Arrange
            var patClient = _factory.CreatePatientClient(CustomWebApplicationFactory.PatientAPatientId);
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var proxyUserId = CustomWebApplicationFactory.DoctorUserId; // using existing test user ID

            // 1. Grant Proxy Access to Parent/Spouse
            var grantReq = new GrantProxyAccessRequest(
                PatientId: patientId,
                ProxyUserId: proxyUserId,
                Relationship: ProxyRelationshipType.Parent,
                HasAccessToRecords: true,
                HasAccessToAppointments: true,
                HasAccessToBilling: true,
                ExpiresAt: DateTime.UtcNow.AddYears(1)
            );

            var grantRes = await patClient.PostAsJsonAsync("/api/portal/proxy/grant", grantReq);
            grantRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var proxy = await grantRes.Content.ReadFromJsonAsync<ProxyAccessResponse>();
            proxy.Should().NotBeNull();
            proxy!.Relationship.Should().Be(ProxyRelationshipType.Parent);
            proxy.Status.Should().Be(ProxyAccessStatus.Active);
            proxy.HasAccessToRecords.Should().BeTrue();

            // 2. View Proxy Accesses for Patient
            var getRes = await patClient.GetAsync($"/api/portal/proxy/patient/{patientId}");
            getRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var list = await getRes.Content.ReadFromJsonAsync<List<ProxyAccessResponse>>();
            list.Should().Contain(p => p.Id == proxy.Id);

            // 3. Revoke Proxy Access
            var revokeRes = await patClient.PostAsync($"/api/portal/proxy/{proxy.Id}/revoke", null);
            revokeRes.StatusCode.Should().Be(HttpStatusCode.OK);

            // 4. Verify status updated to Revoked
            var verifyRes = await patClient.GetAsync($"/api/portal/proxy/patient/{patientId}");
            var verifyList = await verifyRes.Content.ReadFromJsonAsync<List<ProxyAccessResponse>>();
            verifyList!.First(p => p.Id == proxy.Id).Status.Should().Be(ProxyAccessStatus.Revoked);
        }
    }
}
