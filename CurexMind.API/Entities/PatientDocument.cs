using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PatientDocument : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public DocumentCategory Category { get; set; } = DocumentCategory.Other;

        public string FileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string StoragePath { get; set; } = string.Empty;

        public string? UploadedByUserId { get; set; }
        public ApplicationUser? UploadedByUser { get; set; }

        public string? Notes { get; set; }
    }
}
