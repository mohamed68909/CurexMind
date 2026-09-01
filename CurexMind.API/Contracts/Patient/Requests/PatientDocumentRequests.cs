using CurexMind.API.Enums;
using Microsoft.AspNetCore.Http;

namespace CurexMind.API.Contracts.Patient.Requests
{
    public record UploadPatientDocumentRequest(
        string Title,
        DocumentCategory Category,
        IFormFile File,
        string? Notes = null
    );

    public record PatientDocumentResponse(
        Guid Id,
        Guid PatientId,
        string Title,
        DocumentCategory Category,
        string FileName,
        string ContentType,
        long FileSizeBytes,
        string? UploadedByUserId,
        string? UploadedByUserName,
        DateTime UploadedAt,
        string? Notes
    );
}
