using CurexMind.API.Contracts.EMPI;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class EmpiDuplicateDetectionAndMergeIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public EmpiDuplicateDetectionAndMergeIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Manager_CanDetectDuplicatePatients_AndExecuteCompleteRecordMerge()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var mgrClient = _factory.CreateManagerClient();
            var nationalId1 = $"295{Random.Shared.Next(100000000, 999999999):D9}01"[..14];
            var nationalId2 = $"295{Random.Shared.Next(100000000, 999999999):D9}02"[..14];
            var phone1 = $"010{Random.Shared.Next(10000000, 99999999)}";
            var phone2 = $"011{Random.Shared.Next(10000000, 99999999)}";

            // 1. Create Patient 1 (Primary)
            var email1 = $"hassan_p1_{Guid.NewGuid():N}@test.curexmind.local";
            using var form1 = new MultipartFormDataContent();
            form1.Add(new StringContent("Hassan Mohamed Ibrahim"), nameof(PatientRequestDto.FullName));
            form1.Add(new StringContent(email1), nameof(PatientRequestDto.UserName));
            form1.Add(new StringContent(email1), nameof(PatientRequestDto.Email));
            form1.Add(new StringContent(phone1), nameof(PatientRequestDto.PhoneNumber));
            form1.Add(new StringContent(nationalId1), nameof(PatientRequestDto.NationalId));
            form1.Add(new StringContent(((int)Gender.Male).ToString()), nameof(PatientRequestDto.Gender));
            form1.Add(new StringContent(((int)BloodType.A_Positive).ToString()), nameof(PatientRequestDto.BloodType));
            form1.Add(new StringContent(((int)SocialStatus.Single).ToString()), nameof(PatientRequestDto.SocialStatus));
            form1.Add(new StringContent(new DateTime(1995, 5, 15).ToString("O")), nameof(PatientRequestDto.DateOfBirth));

            var p1Res = await adminClient.PostAsync("/api/patients", form1);
            p1Res.StatusCode.Should().Be(HttpStatusCode.Created);
            var p1 = await p1Res.Content.ReadFromJsonAsync<PatientCreateResponseDto>();
            p1.Should().NotBeNull();

            // 2. Create Patient 2 (Duplicate Candidate with identical Name and DOB)
            var email2 = $"hassan_p2_{Guid.NewGuid():N}@test.curexmind.local";
            using var form2 = new MultipartFormDataContent();
            form2.Add(new StringContent("Hassan Mohamed Ibrahim"), nameof(PatientRequestDto.FullName));
            form2.Add(new StringContent(email2), nameof(PatientRequestDto.UserName));
            form2.Add(new StringContent(email2), nameof(PatientRequestDto.Email));
            form2.Add(new StringContent(phone2), nameof(PatientRequestDto.PhoneNumber));
            form2.Add(new StringContent(nationalId2), nameof(PatientRequestDto.NationalId));
            form2.Add(new StringContent(((int)Gender.Male).ToString()), nameof(PatientRequestDto.Gender));
            form2.Add(new StringContent(((int)BloodType.A_Positive).ToString()), nameof(PatientRequestDto.BloodType));
            form2.Add(new StringContent(((int)SocialStatus.Single).ToString()), nameof(PatientRequestDto.SocialStatus));
            form2.Add(new StringContent(new DateTime(1995, 5, 15).ToString("O")), nameof(PatientRequestDto.DateOfBirth));

            var p2Res = await adminClient.PostAsync("/api/patients", form2);
            p2Res.StatusCode.Should().Be(HttpStatusCode.Created);
            var p2 = await p2Res.Content.ReadFromJsonAsync<PatientCreateResponseDto>();
            p2.Should().NotBeNull();

            // 3. Scan for EMPI Duplicates
            var scanRes = await mgrClient.GetAsync("/api/empi/duplicates");
            scanRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var duplicates = await scanRes.Content.ReadFromJsonAsync<List<PotentialDuplicateResponse>>();
            duplicates.Should().NotBeNull();
            duplicates.Should().Contain(d =>
                (d.PrimaryPatientId == p1!.PatientId && d.CandidatePatientId == p2!.PatientId) ||
                (d.PrimaryPatientId == p2!.PatientId && d.CandidatePatientId == p1!.PatientId));

            // 4. Merge Duplicate Patient 2 into Master Patient 1
            var mergeReq = new MergePatientRequest(
                SourcePatientId: p2!.PatientId,
                TargetPatientId: p1!.PatientId,
                ClinicalReason: "Confirmed duplicate registration created during emergency walk-in. Reconciled under primary MRN."
            );

            var mergeRes = await mgrClient.PostAsJsonAsync("/api/empi/merge", mergeReq);
            mergeRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var merge = await mergeRes.Content.ReadFromJsonAsync<MergePatientResponse>();
            merge.Should().NotBeNull();
            merge!.SourcePatientId.Should().Be(p2.PatientId);
            merge.TargetPatientId.Should().Be(p1.PatientId);
            merge.MergedEntitiesSummary.Should().Contain("Reason: Confirmed duplicate registration");
        }
    }
}
