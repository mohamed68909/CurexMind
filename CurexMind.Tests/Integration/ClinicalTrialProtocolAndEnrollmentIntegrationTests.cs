using CurexMind.API.Contracts.ClinicalTrials;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ClinicalTrialProtocolAndEnrollmentIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ClinicalTrialProtocolAndEnrollmentIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ClinicalTeam_CanCreateProtocol_AddArms_EnrollSubject_AndRandomizeArm()
        {
            // Arrange
            var mgrClient = _factory.CreateManagerClient();
            var docClient = _factory.CreateDoctorClient();
            var doctorId = CustomWebApplicationFactory.DoctorDoctorId;
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Create Phase III Clinical Trial Protocol
            var protoReq = new CreateProtocolRequest(
                Title: "Efficacy and Safety of GLP-1 / GIP Dual Co-Agonist in Type 2 Diabetes",
                Phase: TrialPhase.PhaseIII,
                PrincipalInvestigatorDoctorId: doctorId,
                TargetEnrollment: 150,
                StartDate: DateTime.UtcNow,
                EndDate: DateTime.UtcNow.AddYears(2),
                EligibilityCriteriaJson: "{\"MinAge\": 18, \"MaxAge\": 75, \"HbA1cMin\": 7.5, \"HbA1cMax\": 10.5}"
            );

            var protoRes = await mgrClient.PostAsJsonAsync("/api/trials/protocols", protoReq);
            protoRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var proto = await protoRes.Content.ReadFromJsonAsync<ProtocolResponse>();
            proto.Should().NotBeNull();
            proto!.ProtocolCode.Should().StartWith("CT-");
            proto.Phase.Should().Be(TrialPhase.PhaseIII);
            proto.Status.Should().Be(TrialStatus.Recruiting);

            // 2. Add Study Arms (Control Arm vs Active Investigational Arm)
            var arm1Req = new AddStudyArmRequest(
                ArmName: "Control Arm - Standard Metformin 1000mg BID",
                Description: "Placebo dual-agonist + standard of care",
                TreatmentIntervention: "Oral Metformin 1000mg twice daily with meals"
            );
            var arm1Res = await mgrClient.PostAsJsonAsync($"/api/trials/protocols/{proto.Id}/arms", arm1Req);
            arm1Res.StatusCode.Should().Be(HttpStatusCode.Created);
            var arm1 = await arm1Res.Content.ReadFromJsonAsync<StudyArmResponse>();

            var arm2Req = new AddStudyArmRequest(
                ArmName: "Intervention Arm - GLP-1/GIP 15mg Weekly SubQ",
                Description: "Investigational dual-agonist peptide",
                TreatmentIntervention: "Subcutaneous 15mg once weekly"
            );
            var arm2Res = await mgrClient.PostAsJsonAsync($"/api/trials/protocols/{proto.Id}/arms", arm2Req);
            arm2Res.StatusCode.Should().Be(HttpStatusCode.Created);
            var arm2 = await arm2Res.Content.ReadFromJsonAsync<StudyArmResponse>();

            // 3. Doctor enrolls patient with electronic informed consent
            var enrollReq = new EnrollSubjectRequest(
                TrialProtocolId: proto.Id,
                PatientId: patientId,
                ConsentObtained: true
            );
            var enrollRes = await docClient.PostAsJsonAsync("/api/trials/subjects/enroll", enrollReq);
            enrollRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var subject = await enrollRes.Content.ReadFromJsonAsync<SubjectEnrollmentResponse>();
            subject.Should().NotBeNull();
            subject!.SubjectCode.Should().StartWith("SUBJ-");
            subject.Status.Should().Be(SubjectEnrollmentStatus.Enrolled);
            subject.ConsentObtained.Should().BeTrue();
            subject.ConsentTimestamp.Should().NotBeNull();

            // 4. Randomize Subject to Study Arm
            var randRes = await docClient.PostAsync($"/api/trials/subjects/{subject.Id}/randomize", null);
            randRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var randomized = await randRes.Content.ReadFromJsonAsync<SubjectEnrollmentResponse>();
            randomized.Should().NotBeNull();
            randomized!.Status.Should().Be(SubjectEnrollmentStatus.Randomized);
            randomized.StudyArmId.Should().NotBeNull();
            randomized.StudyArmName.Should().NotBeNullOrEmpty();

            // 5. Fetch subjects for protocol
            var getSubjectsRes = await mgrClient.GetAsync($"/api/trials/protocols/{proto.Id}/subjects");
            getSubjectsRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var subjectsList = await getSubjectsRes.Content.ReadFromJsonAsync<List<SubjectEnrollmentResponse>>();
            subjectsList.Should().Contain(s => s.Id == subject.Id && s.StudyArmId == randomized.StudyArmId);
        }
    }
}
