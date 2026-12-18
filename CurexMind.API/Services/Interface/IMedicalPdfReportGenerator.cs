using CurexMind.API.Abstractions;

namespace CurexMind.API.Services.Interface
{
    public interface IMedicalPdfReportGenerator
    {
        Task<Result<byte[]>> GeneratePrescriptionPdfAsync(Guid prescriptionId, CancellationToken cancellationToken = default);
        Task<Result<byte[]>> GenerateEncounterMedicalReportPdfAsync(Guid encounterId, CancellationToken cancellationToken = default);
    }
}
