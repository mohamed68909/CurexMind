using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class ClinicalTrialProtocol : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string ProtocolCode { get; set; } = string.Empty; // e.g. CT-2026-00101
        public string Title { get; set; } = string.Empty;
        public TrialPhase Phase { get; set; } = TrialPhase.PhaseIII;

        public Guid PrincipalInvestigatorDoctorId { get; set; }
        public Doctor? PrincipalInvestigatorDoctor { get; set; }

        public TrialStatus Status { get; set; } = TrialStatus.Recruiting;
        public int TargetEnrollment { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }
        public string EligibilityCriteriaJson { get; set; } = string.Empty;

        public ICollection<TrialStudyArm> StudyArms { get; set; } = new List<TrialStudyArm>();
        public ICollection<TrialSubjectEnrollment> Subjects { get; set; } = new List<TrialSubjectEnrollment>();
        public ICollection<TrialAdverseEvent> AdverseEvents { get; set; } = new List<TrialAdverseEvent>();
    }

    public class TrialStudyArm : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid TrialProtocolId { get; set; }
        public ClinicalTrialProtocol? TrialProtocol { get; set; }

        public string ArmName { get; set; } = string.Empty; // e.g. "Arm A - Active Drug 50mg"
        public string Description { get; set; } = string.Empty;
        public string TreatmentIntervention { get; set; } = string.Empty;
    }

    public class TrialSubjectEnrollment : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid TrialProtocolId { get; set; }
        public ClinicalTrialProtocol? TrialProtocol { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string SubjectCode { get; set; } = string.Empty; // e.g. "SUBJ-00101"

        public Guid? StudyArmId { get; set; }
        public TrialStudyArm? StudyArm { get; set; }

        public SubjectEnrollmentStatus Status { get; set; } = SubjectEnrollmentStatus.Enrolled;
        public bool ConsentObtained { get; set; }
        public DateTime? ConsentTimestamp { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    }
}
