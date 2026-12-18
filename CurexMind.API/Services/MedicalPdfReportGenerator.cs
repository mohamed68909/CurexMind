using CurexMind.API.Abstractions;
using CurexMind.API.Data;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CurexMind.API.Services
{
    public class MedicalPdfReportGenerator : IMedicalPdfReportGenerator
    {
        private readonly ApplicationDbContext _context;

        static MedicalPdfReportGenerator()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public MedicalPdfReportGenerator(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<byte[]>> GeneratePrescriptionPdfAsync(Guid prescriptionId, CancellationToken cancellationToken = default)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.Id == prescriptionId, cancellationToken);

            if (prescription == null)
            {
                return Result.Failure<byte[]>(DoctorWorkflowErrors.PrescriptionNotFound);
            }

            var patientName = prescription.Patient?.User?.FullName;
            if (string.IsNullOrWhiteSpace(patientName))
            {
                patientName = prescription.Patient?.MedicalRecordNumber ?? "Patient";
            }

            var doctorName = prescription.Doctor?.FullName;
            if (string.IsNullOrWhiteSpace(doctorName))
            {
                doctorName = prescription.Doctor?.User?.FullName ?? "Staff Physician";
            }

            var specialty = prescription.Doctor?.Specialization ?? "General Practice";
            var clinicName = prescription.Doctor?.Clinic?.Name ?? "CurexMind Medical Center";
            var clinicLocation = prescription.Doctor?.Clinic?.Location ?? "Main Medical Complex";
            var mrn = prescription.Patient?.MedicalRecordNumber ?? "MRN-N/A";

            var allergies = await _context.Set<PatientAllergy>()
                .Where(a => a.PatientId == prescription.PatientId)
                .Select(a => a.Allergen)
                .ToListAsync(cancellationToken);

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

                    // Header
                    page.Header().Column(headerCol =>
                    {
                        headerCol.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text(clinicName).FontSize(14).Bold().FontColor(Colors.Teal.Darken3);
                                c.Item().Text(clinicLocation).FontSize(8).FontColor(Colors.Grey.Medium);
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().AlignRight().Text($"Dr. {doctorName}").FontSize(11).Bold().FontColor(Colors.Teal.Darken2);
                                c.Item().AlignRight().Text($"Specialist: {specialty}").FontSize(8).FontColor(Colors.Grey.Darken1);
                            });
                        });

                        headerCol.Item().PaddingTop(5).LineHorizontal(1.5f).LineColor(Colors.Teal.Darken3);
                    });

                    // Content
                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // Patient Banner Card
                        col.Item().Background(Colors.Grey.Lighten4).Padding(8).Row(pRow =>
                        {
                            pRow.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Patient: {patientName}").Bold().FontSize(10);
                                c.Item().Text($"MRN: {mrn} | Date: {prescription.IssueDate:yyyy-MM-dd}").FontSize(8);
                            });

                            pRow.RelativeItem().AlignRight().Column(c =>
                            {
                                c.Item().Text($"Rx No: {prescription.PrescriptionNumber}").Bold().FontSize(9);
                                c.Item().Text($"Status: Active Prescribed").FontSize(8).FontColor(Colors.Green.Darken2);
                            });
                        });

                        // Allergies Warning Alert Banner
                        if (allergies.Any())
                        {
                            col.Item().PaddingTop(6).Background(Colors.Red.Lighten5).Border(1).BorderColor(Colors.Red.Lighten2).Padding(6).Row(aRow =>
                            {
                                aRow.AutoItem().Text("⚠ ALLERGIES: ").Bold().FontColor(Colors.Red.Darken2).FontSize(8);
                                aRow.RelativeItem().Text(string.Join(", ", allergies)).Bold().FontColor(Colors.Red.Darken3).FontSize(8);
                            });
                        }

                        // Distinct Rx Symbol
                        col.Item().PaddingTop(10).Text("℞").FontSize(22).Bold().FontColor(Colors.Teal.Darken3);

                        // Medications Table
                        col.Item().PaddingTop(4).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(20); // #
                                columns.RelativeColumn(3); // Medication & Strength
                                columns.RelativeColumn(2); // Frequency & Route
                                columns.RelativeColumn(3); // Instructions
                            });

                            table.Header(h =>
                            {
                                h.Cell().Background(Colors.Teal.Lighten4).Padding(4).Text("#").Bold().FontSize(8);
                                h.Cell().Background(Colors.Teal.Lighten4).Padding(4).Text("Medication").Bold().FontSize(8);
                                h.Cell().Background(Colors.Teal.Lighten4).Padding(4).Text("Regimen").Bold().FontSize(8);
                                h.Cell().Background(Colors.Teal.Lighten4).Padding(4).Text("Instructions").Bold().FontSize(8);
                            });

                            int idx = 1;
                            foreach (var item in prescription.Items)
                            {
                                var bg = idx % 2 == 0 ? Colors.Grey.Lighten5 : Colors.White;

                                table.Cell().Background(bg).Padding(4).Text(idx.ToString()).FontSize(8);
                                table.Cell().Background(bg).Padding(4).Column(mc =>
                                {
                                    mc.Item().Text(item.MedicationName).Bold().FontSize(9);
                                    mc.Item().Text($"{item.Form} - {item.Strength} (Qty: {item.Quantity})").FontSize(7).FontColor(Colors.Grey.Darken2);
                                });
                                table.Cell().Background(bg).Padding(4).Text($"{item.Frequency} [{item.Route}] for {item.DurationDays}d").FontSize(8);
                                table.Cell().Background(bg).Padding(4).Text(item.Instructions ?? "As directed").FontSize(8);

                                idx++;
                            }
                        });

                        if (!string.IsNullOrWhiteSpace(prescription.Notes))
                        {
                            col.Item().PaddingTop(10).Text($"Doctor Notes: {prescription.Notes}").FontSize(8).Italic();
                        }
                    });

                    // Footer with Doctor Signature and QR stub
                    page.Footer().Column(fCol =>
                    {
                        fCol.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        fCol.Item().PaddingTop(5).Row(fRow =>
                        {
                            fRow.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Verified Electronic Prescription (CurexMind EMR)").FontSize(7).FontColor(Colors.Grey.Darken1);
                                c.Item().Text("Please present this document to the licensed hospital pharmacy.").FontSize(7).FontColor(Colors.Grey.Darken1);
                            });

                            fRow.RelativeItem().AlignRight().Column(c =>
                            {
                                c.Item().Text("Physician Signature:").FontSize(8).Bold();
                                c.Item().Text($"Dr. {doctorName}").FontSize(8).Underline().FontColor(Colors.Teal.Darken2);
                            });
                        });
                    });
                });
            }).GeneratePdf();

            return Result.Success(pdfBytes);
        }

        public async Task<Result<byte[]>> GenerateEncounterMedicalReportPdfAsync(Guid encounterId, CancellationToken cancellationToken = default)
        {
            var encounter = await _context.ClinicalEncounters
                .Include(e => e.Patient)
                .Include(e => e.Doctor)
                .Include(e => e.Prescriptions).ThenInclude(p => p.Items)
                .Include(e => e.DiagnosticOrders).ThenInclude(o => o.Items)
                .Include(e => e.SoapNote)
                .FirstOrDefaultAsync(e => e.Id == encounterId, cancellationToken);

            if (encounter == null)
            {
                return Result.Failure<byte[]>(DoctorWorkflowErrors.EncounterNotFound);
            }

            var patientName = encounter.Patient?.User?.FullName;
            if (string.IsNullOrWhiteSpace(patientName))
            {
                patientName = encounter.Patient?.MedicalRecordNumber ?? "Patient";
            }

            var doctorName = encounter.Doctor?.FullName;
            if (string.IsNullOrWhiteSpace(doctorName))
            {
                doctorName = encounter.Doctor?.User?.FullName ?? "Staff Doctor";
            }

            var clinicName = encounter.Doctor?.Clinic?.Name ?? "CurexMind Health System";
            var mrn = encounter.Patient?.MedicalRecordNumber ?? "MRN-N/A";

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

                    // Header
                    page.Header().Column(headerCol =>
                    {
                        headerCol.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text(clinicName).FontSize(16).Bold().FontColor(Colors.Blue.Darken3);
                                c.Item().Text("Official Clinical Consultation Summary Report").FontSize(10).FontColor(Colors.Grey.Darken2);
                            });

                            row.RelativeItem().AlignRight().Column(c =>
                            {
                                c.Item().Text($"Report Date: {DateTime.UtcNow:yyyy-MM-dd}").FontSize(9);
                                c.Item().Text($"Consultation Date: {encounter.EncounterDate:yyyy-MM-dd}").FontSize(9);
                            });
                        });

                        headerCol.Item().PaddingTop(8).LineHorizontal(1.5f).LineColor(Colors.Blue.Darken3);
                    });

                    // Content
                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // Patient & Doctor Information Panel
                        col.Item().Background(Colors.Grey.Lighten4).Padding(10).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Patient Name: {patientName}").Bold();
                                c.Item().Text($"MRN: {mrn}");
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Attending Physician: Dr. {doctorName}").Bold();
                                c.Item().Text($"Specialty: {encounter.Doctor?.Specialization ?? "General"}");
                            });
                        });

                        // Section 1: Chief Complaint & Clinical Findings
                        col.Item().PaddingTop(12).Text("1. Clinical Assessment & History").Bold().FontSize(11).FontColor(Colors.Blue.Darken3);
                        col.Item().PaddingTop(3).Text($"Chief Complaint: {encounter.ChiefComplaint}").Bold();
                        if (!string.IsNullOrWhiteSpace(encounter.HistoryOfPresentIllness))
                        {
                            col.Item().PaddingTop(2).Text($"History of Present Illness (HPI): {encounter.HistoryOfPresentIllness}").FontSize(9);
                        }
                        if (!string.IsNullOrWhiteSpace(encounter.PhysicalExamination))
                        {
                            col.Item().PaddingTop(2).Text($"Physical Examination: {encounter.PhysicalExamination}").FontSize(9);
                        }

                        // Section 2: Diagnosis
                        col.Item().PaddingTop(12).Text("2. Primary Diagnosis (ICD-10)").Bold().FontSize(11).FontColor(Colors.Blue.Darken3);
                        col.Item().PaddingTop(3).Background(Colors.Blue.Lighten5).Padding(6).Row(dRow =>
                        {
                            dRow.AutoItem().Text($"ICD-10 Code: {encounter.PrimaryDiagnosisCode ?? "N/A"}").Bold();
                            dRow.RelativeItem().PaddingLeft(10).Text($"Diagnosis: {encounter.PrimaryDiagnosisName ?? "General Medical Examination"}");
                        });

                        // Section 3: Diagnostic Investigations
                        var diagnosticItems = encounter.DiagnosticOrders.SelectMany(o => o.Items).ToList();
                        if (diagnosticItems.Any())
                        {
                            col.Item().PaddingTop(12).Text("3. Diagnostic Investigations Ordered").Bold().FontSize(11).FontColor(Colors.Blue.Darken3);
                            col.Item().PaddingTop(3).Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(3);
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(2);
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Test Name").Bold().FontSize(8);
                                    h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Code").Bold().FontSize(8);
                                    h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Status").Bold().FontSize(8);
                                });

                                foreach (var dItem in diagnosticItems)
                                {
                                    table.Cell().Padding(4).Text(dItem.TestName).FontSize(8);
                                    table.Cell().Padding(4).Text(string.IsNullOrWhiteSpace(dItem.TestCode) ? "N/A" : dItem.TestCode).FontSize(8);
                                    table.Cell().Padding(4).Text(dItem.Status.ToString()).FontSize(8);
                                }
                            });
                        }

                        // Section 4: Treatment Plan & Prescribed Medications
                        var prescriptionItems = encounter.Prescriptions.SelectMany(p => p.Items).ToList();
                        if (prescriptionItems.Any())
                        {
                            col.Item().PaddingTop(12).Text("4. Prescribed Medication Regimen").Bold().FontSize(11).FontColor(Colors.Blue.Darken3);
                            col.Item().PaddingTop(3).Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(3);
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(3);
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Medication").Bold().FontSize(8);
                                    h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Dosage & Regimen").Bold().FontSize(8);
                                    h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Instructions").Bold().FontSize(8);
                                });

                                foreach (var rxItem in prescriptionItems)
                                {
                                    table.Cell().Padding(4).Text(rxItem.MedicationName).Bold().FontSize(8);
                                    table.Cell().Padding(4).Text($"{rxItem.Strength} - {rxItem.Frequency}").FontSize(8);
                                    table.Cell().Padding(4).Text(rxItem.Instructions ?? "As directed").FontSize(8);
                                }
                            });
                        }

                        // Section 5: Follow-Up
                        if (!string.IsNullOrWhiteSpace(encounter.FollowUpInstructions))
                        {
                            col.Item().PaddingTop(12).Text("5. Follow-Up & Discharge Instructions").Bold().FontSize(11).FontColor(Colors.Blue.Darken3);
                            col.Item().PaddingTop(3).Text(encounter.FollowUpInstructions).FontSize(9);
                        }
                    });

                    // Footer
                    page.Footer().Column(fCol =>
                    {
                        fCol.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        fCol.Item().PaddingTop(5).Row(fRow =>
                        {
                            fRow.RelativeItem().Text("Confidential Medical Document - Generated by CurexMind Healthcare Platform").FontSize(7).FontColor(Colors.Grey.Darken1);
                            fRow.RelativeItem().AlignRight().Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                                x.Span(" of ");
                                x.TotalPages();
                            });
                        });
                    });
                });
            }).GeneratePdf();

            return Result.Success(pdfBytes);
        }
    }
}
