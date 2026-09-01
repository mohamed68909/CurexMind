using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.ReceptionistWorkflow
{
    public record QuickWalkInPatientRequest(
        string FullName,
        string PhoneNumber,
        Gender Gender,
        DateTime DateOfBirth,
        string? NationalId = null,
        string? PassportNumber = null,
        BloodType BloodType = BloodType.Unknown,
        Guid? TargetClinicId = null,
        Guid? TargetDoctorId = null,
        string? ReasonForVisit = null
    );

    public record QuickWalkInResponse(
        Guid PatientId,
        string MedicalRecordNumber,
        string FullName,
        string PhoneNumber,
        QueueTokenResponse? QueueToken,
        Guid? ConsultationInvoiceId
    );

    public record CheckInAppointmentRequest(
        string? Notes = null
    );

    public record QueueTokenResponse(
        Guid Id,
        string TokenNumber,
        int SequentialNumber,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        Guid DoctorId,
        string DoctorName,
        Guid ClinicId,
        string ClinicName,
        DateTime IssuedAt,
        int EstimatedWaitMinutes,
        string? Barcode,
        string PrintableSlip
    );
}
