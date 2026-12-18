using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CurexMind.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase3To18HospitalEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_NationalId",
                table: "Patients");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4D447E8A-B35A-4DAE-BCE3-4552BF828693");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8757DDE1-DA74-4A92-9EEB-46C4A35AC090");

            // Preserved existing Clinics to avoid FK violation with Reviews
            /*
            migrationBuilder.DeleteData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333004"));

            migrationBuilder.DeleteData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333005"));

            migrationBuilder.DeleteData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333006"));

            migrationBuilder.DeleteData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333007"));
            */

            migrationBuilder.AddColumn<string>(
                name: "AdmissionDiagnosis",
                table: "Stays",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AdmittingDoctorId",
                table: "Stays",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BedId",
                table: "Stays",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EstimatedStayDays",
                table: "Stays",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Patients",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NationalId",
                table: "Patients",
                type: "nvarchar(14)",
                maxLength: 14,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Patients",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AddColumn<int>(
                name: "BloodType",
                table: "Patients",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Patients",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Governorate",
                table: "Patients",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedicalRecordNumber",
                table: "Patients",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Occupation",
                table: "Patients",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PassportNumber",
                table: "Patients",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Doctors",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Certifications",
                table: "Doctors",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ConsultationDurationMinutes",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "LicenseNumber",
                table: "Doctors",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Qualifications",
                table: "Doctors",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SubSpecialty",
                table: "Doctors",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Clinics",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Clinics",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "ClosingTime",
                table: "Clinics",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Clinics",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Clinics",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DeletedById",
                table: "Clinics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedOn",
                table: "Clinics",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Clinics",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Clinics",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "OpeningTime",
                table: "Clinics",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Clinics",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "Clinics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById1",
                table: "Clinics",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Clinics",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkingDays",
                table: "Clinics",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClinicId",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "AspNetRoles",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDefault",
                table: "AspNetRoles",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AspNetRoles",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "BiomedicalAssets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetTag = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EquipmentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DepartmentLocation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    LastMaintenanceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextMaintenanceDueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastCalibrationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextCalibrationDueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiomedicalAssets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiomedicalAssets_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CashDrawerShifts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceptionistUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    OpenedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OpeningBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalCashCollected = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalCardCollected = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalRefunds = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualClosingCash = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashDrawerShifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashDrawerShifts_AspNetUsers_ReceptionistUserId",
                        column: x => x.ReceptionistUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CashDrawerShifts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ChronicCarePlans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: false),
                    PrimaryDoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TargetBiometricGoals = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ReviewFrequencyMonths = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NextReviewDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ActionPlanNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChronicCarePlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChronicCarePlans_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ChronicCarePlans_Doctors_PrimaryDoctorId",
                        column: x => x.PrimaryDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChronicCarePlans_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClinicalEncounters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EncounterDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    HistoryOfPresentIllness = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    PhysicalExamination = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    DiagnosisNotes = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    PrimaryDiagnosisCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PrimaryDiagnosisName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FollowUpDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FollowUpInstructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsSignedOff = table.Column<bool>(type: "bit", nullable: false),
                    SignedOffAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SignedOffByDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicalEncounters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClinicalEncounters_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicalEncounters_AspNetUsers_SignedOffByDoctorId",
                        column: x => x.SignedOffByDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicalEncounters_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClinicalEncounters_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicalEncounters_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicalEncounters_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClinicalHandoverSbars",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportingStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReceivingStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    HandoverTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Situation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Background = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Assessment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Recommendation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicalHandoverSbars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClinicalHandoverSbars_AspNetUsers_ReceivingStaffUserId",
                        column: x => x.ReceivingStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicalHandoverSbars_AspNetUsers_ReportingStaffUserId",
                        column: x => x.ReportingStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicalHandoverSbars_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClinicalHandoverSbars_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClinicalProblems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Icd10Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DiagnosedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DiagnosingDoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClinicalNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicalProblems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClinicalProblems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClinicalProblems_Doctors_DiagnosingDoctorId",
                        column: x => x.DiagnosingDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicalProblems_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClinicalTrialProtocols",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProtocolCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Phase = table.Column<int>(type: "int", nullable: false),
                    PrincipalInvestigatorDoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TargetEnrollment = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EligibilityCriteriaJson = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicalTrialProtocols", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClinicalTrialProtocols_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClinicalTrialProtocols_Doctors_PrincipalInvestigatorDoctorId",
                        column: x => x.PrincipalInvestigatorDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CssdSterilizationCycles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CycleNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AutoclaveMachineId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Method = table.Column<int>(type: "int", nullable: false),
                    SterilizationTemperatureC = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    SterilizationPressurePsi = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    CycleStartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CycleEndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CycleResult = table.Column<int>(type: "int", nullable: false),
                    BiologicalIndicatorPassed = table.Column<bool>(type: "bit", nullable: false),
                    ChemicalIndicatorPassed = table.Column<bool>(type: "bit", nullable: false),
                    OperatorStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SterilePacksCount = table.Column<int>(type: "int", nullable: false),
                    SterileExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CssdSterilizationCycles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CssdSterilizationCycles_AspNetUsers_OperatorStaffUserId",
                        column: x => x.OperatorStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CssdSterilizationCycles_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DischargeSummaries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StayId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DischargeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DischargeType = table.Column<int>(type: "int", nullable: false),
                    FinalDiagnosis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PrimaryIcd10Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    HospitalCourse = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    DischargeMedications = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    FollowUpInstructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    MedicalClearance = table.Column<int>(type: "int", nullable: false),
                    FinancialClearance = table.Column<int>(type: "int", nullable: false),
                    NursingClearance = table.Column<int>(type: "int", nullable: false),
                    DischargedByDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DischargeSummaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DischargeSummaries_AspNetUsers_DischargedByDoctorId",
                        column: x => x.DischargedByDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DischargeSummaries_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DischargeSummaries_Stays_StayId",
                        column: x => x.StayId,
                        principalTable: "Stays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DoctorLeaves",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorLeaves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorLeaves_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoctorLeaves_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DoctorSchedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    SlotDurationMinutes = table.Column<int>(type: "int", nullable: false, defaultValue: 15),
                    MaxPatientsPerDay = table.Column<int>(type: "int", nullable: false, defaultValue: 30),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorSchedules_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoctorSchedules_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorSchedules_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyContacts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Relationship = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AlternativePhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyContacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyContacts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmergencyContacts_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyVisits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmergencyAccessionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsUnidentifiedPatient = table.Column<bool>(type: "bit", nullable: false),
                    TraumaAlias = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ArrivalTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ArrivalMode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AssignedDoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssignedNurseUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedBayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BayType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CurrentEsiLevel = table.Column<int>(type: "int", nullable: true),
                    DispositionType = table.Column<int>(type: "int", nullable: true),
                    DispositionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DispositionNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyVisits_AspNetUsers_AssignedNurseUserId",
                        column: x => x.AssignedNurseUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmergencyVisits_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmergencyVisits_Doctors_AssignedDoctorId",
                        column: x => x.AssignedDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmergencyVisits_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HaiSurveillanceRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InfectionType = table.Column<int>(type: "int", nullable: false),
                    DiagnosedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PathogenIdentified = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AntibiogramSensitivity = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DepartmentWard = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DeviceDaysCount = table.Column<int>(type: "int", nullable: false),
                    IsInfectionControlled = table.Column<bool>(type: "bit", nullable: false),
                    InfectionControlNurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HaiSurveillanceRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HaiSurveillanceRecords_AspNetUsers_InfectionControlNurseId",
                        column: x => x.InfectionControlNurseId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HaiSurveillanceRecords_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_HaiSurveillanceRecords_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InpatientRoundNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StayId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShiftName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PainScore = table.Column<int>(type: "int", nullable: false),
                    DietStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MobilityStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IvLinesCatheters = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ProgressNotes = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    NurseStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InpatientRoundNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InpatientRoundNotes_AspNetUsers_NurseStaffId",
                        column: x => x.NurseStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InpatientRoundNotes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InpatientRoundNotes_Stays_StayId",
                        column: x => x.StayId,
                        principalTable: "Stays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InsuranceCompanies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PayerCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TaxNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsuranceCompanies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InsuranceCompanies_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InventoryItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    UnitOfMeasure = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReorderLevelQuantity = table.Column<int>(type: "int", nullable: false),
                    SafetyStockQuantity = table.Column<int>(type: "int", nullable: false),
                    StandardCostEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InventoryWarehouses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LocationType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryWarehouses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryWarehouses_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecordAuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccessedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AccessedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AccessReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecordAuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalRecordAuditLogs_AspNetUsers_AccessedByUserId",
                        column: x => x.AccessedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalRecordAuditLogs_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicalRecordAuditLogs_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MedicationCatalogItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TradeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GenericName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AtcCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DosageForm = table.Column<int>(type: "int", nullable: false),
                    Strength = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Route = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ScheduleClass = table.Column<int>(type: "int", nullable: false),
                    UnitPriceEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReorderThreshold = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicationCatalogItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicationCatalogItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PatientAllergies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Allergen = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AllergenType = table.Column<int>(type: "int", nullable: false),
                    Severity = table.Column<int>(type: "int", nullable: false),
                    Reaction = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DiagnosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientAllergies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientAllergies_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientAllergies_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientCdssAlerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RuleType = table.Column<int>(type: "int", nullable: false),
                    Severity = table.Column<int>(type: "int", nullable: false),
                    AlertMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ClinicalRecommendation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    TriggeredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsAcknowledged = table.Column<bool>(type: "bit", nullable: false),
                    AcknowledgedByDoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AcknowledgedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OverrideReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientCdssAlerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientCdssAlerts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientCdssAlerts_Doctors_AcknowledgedByDoctorId",
                        column: x => x.AcknowledgedByDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientCdssAlerts_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientConditions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConditionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ICD10Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DiagnosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientConditions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientConditions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    StoredFileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    StoragePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    UploadedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientDocuments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientDocuments_AspNetUsers_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientDocuments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientDuplicateMatches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrimaryPatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CandidatePatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    MatchReasons = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ResolvedByStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientDuplicateMatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientDuplicateMatches_AspNetUsers_ResolvedByStaffUserId",
                        column: x => x.ResolvedByStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientDuplicateMatches_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientDuplicateMatches_Patients_CandidatePatientId",
                        column: x => x.CandidatePatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientDuplicateMatches_Patients_PrimaryPatientId",
                        column: x => x.PrimaryPatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientMergeAudits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourcePatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetPatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MergedByStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MergedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MergedEntitiesSummary = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    IsUnmerged = table.Column<bool>(type: "bit", nullable: false),
                    UnmergedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientMergeAudits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientMergeAudits_AspNetUsers_MergedByStaffUserId",
                        column: x => x.MergedByStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientMergeAudits_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientMergeAudits_Patients_TargetPatientId",
                        column: x => x.TargetPatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientProxyAccesses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProxyUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Relationship = table.Column<int>(type: "int", nullable: false),
                    HasAccessToRecords = table.Column<bool>(type: "bit", nullable: false),
                    HasAccessToAppointments = table.Column<bool>(type: "bit", nullable: false),
                    HasAccessToBilling = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    GrantedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientProxyAccesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientProxyAccesses_AspNetUsers_ProxyUserId",
                        column: x => x.ProxyUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientProxyAccesses_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientProxyAccesses_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientQueueEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    QueueNumber = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    QueueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckInTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CalledTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConsultationStartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConsultationEndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientQueueEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientQueueEntries_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientQueueEntries_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientQueueEntries_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientQueueEntries_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientQueueEntries_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientReceipts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmountPaidEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    TransactionReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CollectedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceiptNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientReceipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientReceipts_AspNetUsers_CollectedByUserId",
                        column: x => x.CollectedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientReceipts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientReceipts_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientReceipts_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientRiskAlerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlertType = table.Column<int>(type: "int", nullable: false),
                    Severity = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RecordedByStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedByStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ResolutionNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientRiskAlerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientRiskAlerts_AspNetUsers_RecordedByStaffId",
                        column: x => x.RecordedByStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientRiskAlerts_AspNetUsers_ResolvedByStaffId",
                        column: x => x.ResolvedByStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientRiskAlerts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientRiskAlerts_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientSafetyIncidents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IncidentNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IncidentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Severity = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReportedByStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    ImmediateActionTaken = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsSentinelEvent = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientSafetyIncidents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientSafetyIncidents_AspNetUsers_ReportedByStaffUserId",
                        column: x => x.ReportedByStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientSafetyIncidents_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientSafetyIncidents_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PortalSecureMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SenderType = table.Column<int>(type: "int", nullable: false),
                    SenderUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MessageBody = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortalSecureMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PortalSecureMessages_AspNetUsers_SenderUserId",
                        column: x => x.SenderUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PortalSecureMessages_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PortalSecureMessages_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PortalSecureMessages_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PoNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SupplierContact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalEstimatedCostEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_AspNetUsers_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QualityAuditRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuditType = table.Column<int>(type: "int", nullable: false),
                    AuditDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepartmentLocation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TotalObservationsCount = table.Column<int>(type: "int", nullable: false),
                    CompliantObservationsCount = table.Column<int>(type: "int", nullable: false),
                    CompliancePercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    AuditorStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FindingsAndRecommendations = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityAuditRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityAuditRecords_AspNetUsers_AuditorStaffUserId",
                        column: x => x.AuditorStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityAuditRecords_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Rooms_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RpmTelemetryReadings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviceType = table.Column<int>(type: "int", nullable: false),
                    DeviceSerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrimaryValue = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    SecondaryValue = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    UnitOfMeasure = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AlertSeverity = table.Column<int>(type: "int", nullable: false),
                    AlertMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsAcknowledgedByClinician = table.Column<bool>(type: "bit", nullable: false),
                    AcknowledgedByStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AcknowledgedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RpmTelemetryReadings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RpmTelemetryReadings_AspNetUsers_AcknowledgedByStaffUserId",
                        column: x => x.AcknowledgedByStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RpmTelemetryReadings_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RpmTelemetryReadings_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VitalSignsRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RecordedByStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SystolicBP = table.Column<int>(type: "int", nullable: false),
                    DiastolicBP = table.Column<int>(type: "int", nullable: false),
                    HeartRate = table.Column<int>(type: "int", nullable: false),
                    RespiratoryRate = table.Column<int>(type: "int", nullable: true),
                    TemperatureCelsius = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    OxygenSaturation = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    HeightCm = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    WeightKg = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    BloodGlucoseMgDl = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VitalSignsRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VitalSignsRecords_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VitalSignsRecords_AspNetUsers_RecordedByStaffId",
                        column: x => x.RecordedByStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VitalSignsRecords_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VitalSignsRecords_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BiomedicalMaintenanceLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BiomedicalAssetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaintenanceType = table.Column<int>(type: "int", nullable: false),
                    ServiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TechnicianName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VendorName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CalibrationCertificateNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PassedSafetyInspection = table.Column<bool>(type: "bit", nullable: false),
                    WorkNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CostEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiomedicalMaintenanceLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiomedicalMaintenanceLogs_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BiomedicalMaintenanceLogs_BiomedicalAssets_BiomedicalAssetId",
                        column: x => x.BiomedicalAssetId,
                        principalTable: "BiomedicalAssets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DiagnosticOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrderType = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ClinicalIndication = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    OrderedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiagnosticOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiagnosticOrders_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DiagnosticOrders_ClinicalEncounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "ClinicalEncounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiagnosticOrders_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiagnosticOrders_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EncounterAddendums",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncounterAddendums", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncounterAddendums_AspNetUsers_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EncounterAddendums_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EncounterAddendums_ClinicalEncounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "ClinicalEncounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EncounterSoapNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Subjective = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Objective = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Assessment = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Plan = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncounterSoapNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncounterSoapNotes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EncounterSoapNotes_ClinicalEncounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "ClinicalEncounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsCancelled = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prescriptions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Prescriptions_ClinicalEncounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "ClinicalEncounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrialStudyArms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrialProtocolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArmName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TreatmentIntervention = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrialStudyArms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrialStudyArms_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TrialStudyArms_ClinicalTrialProtocols_TrialProtocolId",
                        column: x => x.TrialProtocolId,
                        principalTable: "ClinicalTrialProtocols",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyCodeActivations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmergencyVisitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodeType = table.Column<int>(type: "int", nullable: false),
                    ActivatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActivatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ResuscitationLeaderDoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CprCyclesCount = table.Column<int>(type: "int", nullable: false),
                    DefibrillationShocksCount = table.Column<int>(type: "int", nullable: false),
                    EpinephrineDosesCount = table.Column<int>(type: "int", nullable: false),
                    AchievedRosc = table.Column<bool>(type: "bit", nullable: false),
                    RoscTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OutcomeNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyCodeActivations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyCodeActivations_AspNetUsers_ActivatedByUserId",
                        column: x => x.ActivatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmergencyCodeActivations_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmergencyCodeActivations_Doctors_ResuscitationLeaderDoctorId",
                        column: x => x.ResuscitationLeaderDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmergencyCodeActivations_EmergencyVisits_EmergencyVisitId",
                        column: x => x.EmergencyVisitId,
                        principalTable: "EmergencyVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyStatOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmergencyVisitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrderType = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    OrderedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsStat = table.Column<bool>(type: "bit", nullable: false),
                    IsExecuted = table.Column<bool>(type: "bit", nullable: false),
                    ExecutedByNurseUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExecutionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyStatOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyStatOrders_AspNetUsers_ExecutedByNurseUserId",
                        column: x => x.ExecutedByNurseUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmergencyStatOrders_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmergencyStatOrders_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmergencyStatOrders_EmergencyVisits_EmergencyVisitId",
                        column: x => x.EmergencyVisitId,
                        principalTable: "EmergencyVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyTriageAssessments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmergencyVisitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TriageNurseUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssessedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsiLevel = table.Column<int>(type: "int", nullable: false),
                    TemperatureCelsius = table.Column<double>(type: "float", nullable: true),
                    HeartRateBpm = table.Column<int>(type: "int", nullable: true),
                    BloodPressureSystolic = table.Column<int>(type: "int", nullable: true),
                    BloodPressureDiastolic = table.Column<int>(type: "int", nullable: true),
                    RespiratoryRate = table.Column<int>(type: "int", nullable: true),
                    OxygenSaturationSpo2 = table.Column<double>(type: "float", nullable: true),
                    GlasgowComaScaleGcs = table.Column<int>(type: "int", nullable: true),
                    PainScore0to10 = table.Column<int>(type: "int", nullable: true),
                    HasHighRiskRedFlags = table.Column<bool>(type: "bit", nullable: false),
                    TriageNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyTriageAssessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyTriageAssessments_AspNetUsers_TriageNurseUserId",
                        column: x => x.TriageNurseUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmergencyTriageAssessments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmergencyTriageAssessments_EmergencyVisits_EmergencyVisitId",
                        column: x => x.EmergencyVisitId,
                        principalTable: "EmergencyVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InsurancePlans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InsuranceCompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlanName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NetworkTier = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CoveragePercentage = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FixedCoPayEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AnnualDeductibleEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaxAnnualBenefitEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RequiresPriorAuthForSurgery = table.Column<bool>(type: "bit", nullable: false),
                    RequiresPriorAuthForRadiology = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsurancePlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InsurancePlans_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InsurancePlans_InsuranceCompanies_InsuranceCompanyId",
                        column: x => x.InsuranceCompanyId,
                        principalTable: "InsuranceCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InventoryStockBatches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuantityOnHand = table.Column<int>(type: "int", nullable: false),
                    UnitPriceEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryStockBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryStockBatches_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InventoryStockBatches_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryStockBatches_InventoryWarehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "InventoryWarehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockMovementLedgers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MovementType = table.Column<int>(type: "int", nullable: false),
                    QuantityChanged = table.Column<int>(type: "int", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PerformedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MovedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockMovementLedgers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockMovementLedgers_AspNetUsers_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockMovementLedgers_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockMovementLedgers_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockMovementLedgers_InventoryWarehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "InventoryWarehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicationInventoryBatches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicationCatalogItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuantityReceived = table.Column<int>(type: "int", nullable: false),
                    QuantityAvailable = table.Column<int>(type: "int", nullable: false),
                    UnitCostEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicationInventoryBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicationInventoryBatches_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicationInventoryBatches_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicationInventoryBatches_MedicationCatalogItems_MedicationCatalogItemId",
                        column: x => x.MedicationCatalogItemId,
                        principalTable: "MedicationCatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QueueTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SequentialNumber = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    QueueEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstimatedWaitMinutes = table.Column<int>(type: "int", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PrintableSlipText = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QueueTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QueueTokens_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QueueTokens_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QueueTokens_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QueueTokens_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QueueTokens_PatientQueueEntries_QueueEntryId",
                        column: x => x.QueueEntryId,
                        principalTable: "PatientQueueEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QueueTokens_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CorrectivePreventiveActions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    TargetCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResponsiblePersonName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsImplemented = table.Column<bool>(type: "bit", nullable: false),
                    ImplementedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerificationNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CorrectivePreventiveActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CorrectivePreventiveActions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CorrectivePreventiveActions_PatientSafetyIncidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "PatientSafetyIncidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IncidentRootCauseAnalyses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Methodology = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PrimaryRootCause = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ContributingFactors = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    InvestigatedByStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentRootCauseAnalyses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentRootCauseAnalyses_AspNetUsers_InvestigatedByStaffUserId",
                        column: x => x.InvestigatedByStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentRootCauseAnalyses_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_IncidentRootCauseAnalyses_PatientSafetyIncidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "PatientSafetyIncidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuantityOrdered = table.Column<int>(type: "int", nullable: false),
                    QuantityReceived = table.Column<int>(type: "int", nullable: false),
                    UnitCostEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_PurchaseOrders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Beds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BedNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DailyRateEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Beds_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Beds_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SurgeryBookings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeadSurgeonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnesthesiologistId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ScheduledStartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ScheduledEndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcedureName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    SurgeryType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurgeryBookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurgeryBookings_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SurgeryBookings_Doctors_AnesthesiologistId",
                        column: x => x.AnesthesiologistId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurgeryBookings_Doctors_LeadSurgeonId",
                        column: x => x.LeadSurgeonId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurgeryBookings_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurgeryBookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiagnosticOrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiagnosticOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TestCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TestName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ResultSummary = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiagnosticOrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiagnosticOrderItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DiagnosticOrderItems_DiagnosticOrders_DiagnosticOrderId",
                        column: x => x.DiagnosticOrderId,
                        principalTable: "DiagnosticOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LabSpecimens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccessionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiagnosticOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SpecimenType = table.Column<int>(type: "int", nullable: false),
                    CollectionTube = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CollectedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CollectedByStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceivedByStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<int>(type: "int", nullable: false),
                    RejectionNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabSpecimens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabSpecimens_AspNetUsers_CollectedByStaffId",
                        column: x => x.CollectedByStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabSpecimens_AspNetUsers_ReceivedByStaffId",
                        column: x => x.ReceivedByStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabSpecimens_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LabSpecimens_DiagnosticOrders_DiagnosticOrderId",
                        column: x => x.DiagnosticOrderId,
                        principalTable: "DiagnosticOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabSpecimens_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RadiologyStudies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccessionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiagnosticOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModalityType = table.Column<int>(type: "int", nullable: false),
                    StudyDescription = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    RoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ScheduledAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StudyInstanceUid = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SeriesCount = table.Column<int>(type: "int", nullable: false),
                    InstanceCount = table.Column<int>(type: "int", nullable: false),
                    RadiationDoseDlp = table.Column<double>(type: "float", nullable: true),
                    DicomViewerUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PerformedByRadiographerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AcquiredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RadiologyStudies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RadiologyStudies_AspNetUsers_PerformedByRadiographerId",
                        column: x => x.PerformedByRadiographerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RadiologyStudies_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RadiologyStudies_DiagnosticOrders_DiagnosticOrderId",
                        column: x => x.DiagnosticOrderId,
                        principalTable: "DiagnosticOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RadiologyStudies_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RadiologyStudies_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspDrugPreAuths",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RestrictedDrugName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RequestedByDoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClinicalIndication = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MicrobiologyCultureResult = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedBySpecialistId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ApprovedDurationDays = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspDrugPreAuths", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspDrugPreAuths_AspNetUsers_ReviewedBySpecialistId",
                        column: x => x.ReviewedBySpecialistId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspDrugPreAuths_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AspDrugPreAuths_Doctors_RequestedByDoctorId",
                        column: x => x.RequestedByDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspDrugPreAuths_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspDrugPreAuths_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ControlledSubstanceLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicationCatalogItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuantityDispensed = table.Column<int>(type: "int", nullable: false),
                    OrderingDoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DispensingPharmacistId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    WitnessStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DispensedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlledSubstanceLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ControlledSubstanceLogs_AspNetUsers_DispensingPharmacistId",
                        column: x => x.DispensingPharmacistId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlledSubstanceLogs_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ControlledSubstanceLogs_AspNetUsers_WitnessStaffId",
                        column: x => x.WitnessStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlledSubstanceLogs_Doctors_OrderingDoctorId",
                        column: x => x.OrderingDoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlledSubstanceLogs_MedicationCatalogItems_MedicationCatalogItemId",
                        column: x => x.MedicationCatalogItemId,
                        principalTable: "MedicationCatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlledSubstanceLogs_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlledSubstanceLogs_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionDispenseOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PharmacistUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    WitnessUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DispenseStatus = table.Column<int>(type: "int", nullable: false),
                    TotalCostEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DispensedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DispenseNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionDispenseOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseOrders_AspNetUsers_PharmacistUserId",
                        column: x => x.PharmacistUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseOrders_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseOrders_AspNetUsers_WitnessUserId",
                        column: x => x.WitnessUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseOrders_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseOrders_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Form = table.Column<int>(type: "int", nullable: false),
                    Strength = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Frequency = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Route = table.Column<int>(type: "int", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AllergyWarning = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrescriptionItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PrescriptionItems_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TelemedicineSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ScheduledStartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualStartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    RoomUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MeetingToken = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InformedConsentObtained = table.Column<bool>(type: "bit", nullable: false),
                    ConsentTimestamp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DoctorConsultationNotes = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    PrescriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsBilled = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelemedicineSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TelemedicineSessions_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TelemedicineSessions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TelemedicineSessions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TelemedicineSessions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TelemedicineSessions_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrialSubjectEnrollments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrialProtocolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StudyArmId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ConsentObtained = table.Column<bool>(type: "bit", nullable: false),
                    ConsentTimestamp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnrolledAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrialSubjectEnrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrialSubjectEnrollments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TrialSubjectEnrollments_ClinicalTrialProtocols_TrialProtocolId",
                        column: x => x.TrialProtocolId,
                        principalTable: "ClinicalTrialProtocols",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrialSubjectEnrollments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrialSubjectEnrollments_TrialStudyArms_StudyArmId",
                        column: x => x.StudyArmId,
                        principalTable: "TrialStudyArms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientInsurancePolicies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InsurancePlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PolicyNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MemberId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccumulatedDeductiblePaidEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientInsurancePolicies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientInsurancePolicies_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInsurancePolicies_InsurancePlans_InsurancePlanId",
                        column: x => x.InsurancePlanId,
                        principalTable: "InsurancePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientInsurancePolicies_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BedTransferLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StayId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromBedId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ToBedId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransferReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TransferredByStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BedTransferLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BedTransferLogs_AspNetUsers_TransferredByStaffId",
                        column: x => x.TransferredByStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BedTransferLogs_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BedTransferLogs_Beds_FromBedId",
                        column: x => x.FromBedId,
                        principalTable: "Beds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BedTransferLogs_Beds_ToBedId",
                        column: x => x.ToBedId,
                        principalTable: "Beds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BedTransferLogs_Stays_StayId",
                        column: x => x.StayId,
                        principalTable: "Stays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BillingChargeItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmergencyVisitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StayId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SurgeryBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Category = table.Column<int>(type: "int", nullable: false),
                    ServiceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPriceEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalAmountEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ChargedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsBilled = table.Column<bool>(type: "bit", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillingChargeItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillingChargeItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BillingChargeItems_ClinicalEncounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "ClinicalEncounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillingChargeItems_EmergencyVisits_EmergencyVisitId",
                        column: x => x.EmergencyVisitId,
                        principalTable: "EmergencyVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillingChargeItems_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillingChargeItems_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillingChargeItems_Stays_StayId",
                        column: x => x.StayId,
                        principalTable: "Stays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillingChargeItems_SurgeryBookings_SurgeryBookingId",
                        column: x => x.SurgeryBookingId,
                        principalTable: "SurgeryBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IntraOpLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurgeryBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IncisionTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClosureTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstimatedBloodLossMl = table.Column<int>(type: "int", nullable: false),
                    UrineOutputMl = table.Column<int>(type: "int", nullable: false),
                    FluidsAdministeredMl = table.Column<int>(type: "int", nullable: false),
                    SurgicalFindings = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Complications = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ScrubNurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CirculatingNurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IntraOpLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IntraOpLogs_AspNetUsers_CirculatingNurseId",
                        column: x => x.CirculatingNurseId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IntraOpLogs_AspNetUsers_ScrubNurseId",
                        column: x => x.ScrubNurseId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IntraOpLogs_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_IntraOpLogs_SurgeryBookings_SurgeryBookingId",
                        column: x => x.SurgeryBookingId,
                        principalTable: "SurgeryBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OperativeReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurgeryBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreOpDiagnosis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PostOpDiagnosis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProcedureDescription = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    DvtProphylaxisOrders = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PostOpAnalgesiaOrders = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    WoundCareOrders = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DietOrders = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ActivityOrders = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReportedByDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperativeReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperativeReports_AspNetUsers_ReportedByDoctorId",
                        column: x => x.ReportedByDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperativeReports_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OperativeReports_SurgeryBookings_SurgeryBookingId",
                        column: x => x.SurgeryBookingId,
                        principalTable: "SurgeryBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PacuRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurgeryBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdmissionTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DischargeTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActivityScore = table.Column<int>(type: "int", nullable: false),
                    RespirationScore = table.Column<int>(type: "int", nullable: false),
                    CirculationScore = table.Column<int>(type: "int", nullable: false),
                    ConsciousnessScore = table.Column<int>(type: "int", nullable: false),
                    O2SaturationScore = table.Column<int>(type: "int", nullable: false),
                    DischargeDestination = table.Column<int>(type: "int", nullable: false),
                    NurseNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PacuNurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PacuRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PacuRecords_AspNetUsers_PacuNurseId",
                        column: x => x.PacuNurseId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PacuRecords_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PacuRecords_SurgeryBookings_SurgeryBookingId",
                        column: x => x.SurgeryBookingId,
                        principalTable: "SurgeryBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PreOpEvaluations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurgeryBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AsaScore = table.Column<int>(type: "int", nullable: false),
                    MallampatiScore = table.Column<int>(type: "int", nullable: false),
                    NpoStatusHours = table.Column<int>(type: "int", nullable: false),
                    AirwayNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AnesthesiaPlan = table.Column<int>(type: "int", nullable: false),
                    CardiacPulmonaryRisk = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsClearedForSurgery = table.Column<bool>(type: "bit", nullable: false),
                    PreOpNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    EvaluatedByDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EvaluatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreOpEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreOpEvaluations_AspNetUsers_EvaluatedByDoctorId",
                        column: x => x.EvaluatedByDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreOpEvaluations_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PreOpEvaluations_SurgeryBookings_SurgeryBookingId",
                        column: x => x.SurgeryBookingId,
                        principalTable: "SurgeryBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SurgicalConsumableItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurgeryBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    LotSerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QuantityUsed = table.Column<int>(type: "int", nullable: false),
                    UnitCostEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SterilityVerified = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurgicalConsumableItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurgicalConsumableItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SurgicalConsumableItems_SurgeryBookings_SurgeryBookingId",
                        column: x => x.SurgeryBookingId,
                        principalTable: "SurgeryBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SurgicalSafetyChecklists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SurgeryBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SignInCompleted = table.Column<bool>(type: "bit", nullable: false),
                    SignInCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SignInNurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SignInNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TimeOutCompleted = table.Column<bool>(type: "bit", nullable: false),
                    TimeOutCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeOutNurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AntibioticProphylaxisGiven = table.Column<bool>(type: "bit", nullable: false),
                    TimeOutNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SignOutCompleted = table.Column<bool>(type: "bit", nullable: false),
                    SignOutCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SignOutNurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SpongesNeedleCountsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    SpecimensLabeled = table.Column<bool>(type: "bit", nullable: false),
                    SignOutNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurgicalSafetyChecklists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurgicalSafetyChecklists_AspNetUsers_SignInNurseId",
                        column: x => x.SignInNurseId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurgicalSafetyChecklists_AspNetUsers_SignOutNurseId",
                        column: x => x.SignOutNurseId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurgicalSafetyChecklists_AspNetUsers_TimeOutNurseId",
                        column: x => x.TimeOutNurseId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurgicalSafetyChecklists_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SurgicalSafetyChecklists_SurgeryBookings_SurgeryBookingId",
                        column: x => x.SurgeryBookingId,
                        principalTable: "SurgeryBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LabTestParameterResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LabSpecimenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiagnosticOrderItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ParameterCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ParameterName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NumericValue = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    TextValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReferenceRangeLow = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    ReferenceRangeHigh = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    CriticalLow = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    CriticalHigh = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Flag = table.Column<int>(type: "int", nullable: false),
                    PreviousValue = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    PreviousResultDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeltaChangePercent = table.Column<double>(type: "float", nullable: true),
                    IsDeltaFlagged = table.Column<bool>(type: "bit", nullable: false),
                    PerformedByTechId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PerformedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabTestParameterResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabTestParameterResults_AspNetUsers_PerformedByTechId",
                        column: x => x.PerformedByTechId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabTestParameterResults_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LabTestParameterResults_DiagnosticOrderItems_DiagnosticOrderItemId",
                        column: x => x.DiagnosticOrderItemId,
                        principalTable: "DiagnosticOrderItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabTestParameterResults_LabSpecimens_LabSpecimenId",
                        column: x => x.LabSpecimenId,
                        principalTable: "LabSpecimens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LabVerificationReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LabSpecimenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VerifiedByDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PathologistComments = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    HasPanicValues = table.Column<bool>(type: "bit", nullable: false),
                    IsPanicAlertNotified = table.Column<bool>(type: "bit", nullable: false),
                    PanicAcknowledgedByDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PanicAcknowledgedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PanicAcknowledgeNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabVerificationReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabVerificationReports_AspNetUsers_PanicAcknowledgedByDoctorId",
                        column: x => x.PanicAcknowledgedByDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabVerificationReports_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LabVerificationReports_AspNetUsers_VerifiedByDoctorId",
                        column: x => x.VerifiedByDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabVerificationReports_LabSpecimens_LabSpecimenId",
                        column: x => x.LabSpecimenId,
                        principalTable: "LabSpecimens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RadiologyCriticalAlerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RadiologyStudyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CriticalFinding = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    AlertedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AcknowledgedByDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AcknowledgedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcknowledgeNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RadiologyCriticalAlerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RadiologyCriticalAlerts_AspNetUsers_AcknowledgedByDoctorId",
                        column: x => x.AcknowledgedByDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RadiologyCriticalAlerts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RadiologyCriticalAlerts_RadiologyStudies_RadiologyStudyId",
                        column: x => x.RadiologyStudyId,
                        principalTable: "RadiologyStudies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RadiologyReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RadiologyStudyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicalIndication = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Technique = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ComparisonStudy = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Findings = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Impression = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    RadsClassificationType = table.Column<int>(type: "int", nullable: false),
                    RadsScore = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsCriticalFinding = table.Column<bool>(type: "bit", nullable: false),
                    CriticalFindingDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReportedByRadiologistId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RadiologyReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RadiologyReports_AspNetUsers_ReportedByRadiologistId",
                        column: x => x.ReportedByRadiologistId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RadiologyReports_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RadiologyReports_RadiologyStudies_RadiologyStudyId",
                        column: x => x.RadiologyStudyId,
                        principalTable: "RadiologyStudies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InpatientMarItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StayId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MedicationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Route = table.Column<int>(type: "int", nullable: false),
                    ScheduledTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdministeredTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdministeredByNurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InpatientMarItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InpatientMarItems_AspNetUsers_AdministeredByNurseId",
                        column: x => x.AdministeredByNurseId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InpatientMarItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InpatientMarItems_PrescriptionItems_PrescriptionItemId",
                        column: x => x.PrescriptionItemId,
                        principalTable: "PrescriptionItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InpatientMarItems_Stays_StayId",
                        column: x => x.StayId,
                        principalTable: "Stays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionDispenseItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionDispenseOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MedicationCatalogItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    QuantityDispensed = table.Column<int>(type: "int", nullable: false),
                    UnitPriceEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    InstructionsArabic = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InstructionsEnglish = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionDispenseItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseItems_MedicationCatalogItems_MedicationCatalogItemId",
                        column: x => x.MedicationCatalogItemId,
                        principalTable: "MedicationCatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseItems_MedicationInventoryBatches_BatchId",
                        column: x => x.BatchId,
                        principalTable: "MedicationInventoryBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseItems_PrescriptionDispenseOrders_PrescriptionDispenseOrderId",
                        column: x => x.PrescriptionDispenseOrderId,
                        principalTable: "PrescriptionDispenseOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrescriptionDispenseItems_PrescriptionItems_PrescriptionItemId",
                        column: x => x.PrescriptionItemId,
                        principalTable: "PrescriptionItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BioSpecimenSamples",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpecimenBarcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrialSubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SpecimenType = table.Column<int>(type: "int", nullable: false),
                    VolumeMl = table.Column<decimal>(type: "decimal(8,3)", precision: 8, scale: 3, nullable: false),
                    FreezerIdentifier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RackNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BoxNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GridCoordinate = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StorageTemperatureCelsius = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CollectedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckedOutByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CheckedOutAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckoutReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BioSpecimenSamples", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BioSpecimenSamples_AspNetUsers_CheckedOutByUserId",
                        column: x => x.CheckedOutByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BioSpecimenSamples_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BioSpecimenSamples_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BioSpecimenSamples_TrialSubjectEnrollments_TrialSubjectId",
                        column: x => x.TrialSubjectId,
                        principalTable: "TrialSubjectEnrollments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrialAdverseEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrialProtocolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrialSubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportedByStaffUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EventDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Severity = table.Column<int>(type: "int", nullable: false),
                    Causality = table.Column<int>(type: "int", nullable: false),
                    IsSeriousAdverseEvent = table.Column<bool>(type: "bit", nullable: false),
                    SaeExpeditedReported = table.Column<bool>(type: "bit", nullable: false),
                    ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrialAdverseEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrialAdverseEvents_AspNetUsers_ReportedByStaffUserId",
                        column: x => x.ReportedByStaffUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrialAdverseEvents_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TrialAdverseEvents_ClinicalTrialProtocols_TrialProtocolId",
                        column: x => x.TrialProtocolId,
                        principalTable: "ClinicalTrialProtocols",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrialAdverseEvents_TrialSubjectEnrollments_TrialSubjectId",
                        column: x => x.TrialSubjectId,
                        principalTable: "TrialSubjectEnrollments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicalClaims",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientInsurancePolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmergencyVisitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PrimaryIcd10Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PrimaryDiagnosis = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    SecondaryIcd10Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TotalClaimAmountEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ApprovedAmountEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PatientShareEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    InsuranceShareEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DenialReasonCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DenialNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AppealNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdjudicatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalClaims_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicalClaims_ClinicalEncounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "ClinicalEncounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalClaims_EmergencyVisits_EmergencyVisitId",
                        column: x => x.EmergencyVisitId,
                        principalTable: "EmergencyVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalClaims_PatientInsurancePolicies_PatientInsurancePolicyId",
                        column: x => x.PatientInsurancePolicyId,
                        principalTable: "PatientInsurancePolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalClaims_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RadiologyReportAddenda",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RadiologyReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddendumText = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    AuthoredByRadiologistId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AuthoredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RadiologyReportAddenda", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RadiologyReportAddenda_AspNetUsers_AuthoredByRadiologistId",
                        column: x => x.AuthoredByRadiologistId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RadiologyReportAddenda_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RadiologyReportAddenda_RadiologyReports_RadiologyReportId",
                        column: x => x.RadiologyReportId,
                        principalTable: "RadiologyReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MedicalClaimItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicalClaimId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    ServiceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPriceEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalAmountEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ApprovedAmountEGP = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsCovered = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalClaimItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalClaimItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicalClaimItems_MedicalClaims_MedicalClaimId",
                        column: x => x.MedicalClaimId,
                        principalTable: "MedicalClaims",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Discriminator", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "4D447E8A-B35A-4DAE-BCE3-4552BF828693", "E9FD0D85-6770-4A99-B3A2-69158B9EF3D7", "ApplicationRole", false, false, "Patient", "PATIENT" },
                    { "8757DDE1-DA74-4A92-9EEB-46C4A35AC090", "F167EA47-FC22-4A47-81F9-1E21C11DB217", "ApplicationRole", false, false, "Admin", "ADMIN" },
                    { "A1B2C3D4-E5F6-47A8-B9C0-9D0E1F2A3B4C", "B2C3D4E5-F6A7-48B9-C0D1-0E1F2A3B4C5D", "ApplicationRole", false, false, "Manager", "MANAGER" },
                    { "A2B3C4D5-E6F7-48A9-9B0C-1D2E3F4A5B6C", "B3C4D5E6-F7A8-49B0-AC1D-2E3F4A5B6C7D", "ApplicationRole", false, false, "Doctor", "DOCTOR" },
                    { "A3B4C5D6-E7F8-49A0-B1C2-3D4E5F6A7B8C", "B4C5D6E7-F8A9-40B1-C2D3-4E5F6A7B8C9D", "ApplicationRole", false, false, "LabTechnician", "LABTECHNICIAN" },
                    { "C5D6E7F8-A9B0-41C2-8D3E-4F5A6B7C8D9E", "D7E8F9A0-B1C2-43D4-9E5F-6A7B8C9D0E1F", "ApplicationRole", false, false, "Receptionist", "RECEPTIONIST" },
                    { "C6D7E8F9-A0B1-42C3-D4E5-5F6A7B8C9D0E", "D8E9F0A1-B2C3-44D5-E6F7-6A7B8C9D0E1F", "ApplicationRole", false, false, "Pharmacist", "PHARMACIST" },
                    { "E1F2A3B4-C5D6-47E8-89F0-1A2B3C4D5E6F", "F2A3B4C5-D6E7-48F9-90A1-2B3C4D5E6F7A", "ApplicationRole", false, false, "Nurse", "NURSE" },
                    { "E9F0A1B2-C3D4-45E6-F7A8-7B8C9D0E1F2A", "F0A1B2C3-D4E5-46F7-A8B9-8C9D0E1F2A3B", "ApplicationRole", false, false, "Accountant", "ACCOUNTANT" }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4E14506C-D3C0-4AE3-8616-5EB95A764358",
                column: "ClinicId",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5F24506C-D3C0-4AE3-8616-5EB95A764359",
                column: "ClinicId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333002"),
                columns: new[] { "ClosingTime", "CreatedById", "CreatedOn", "DeletedById", "DeletedOn", "Email", "IsDeleted", "OpeningTime", "PhoneNumber", "UpdatedById", "UpdatedById1", "UpdatedOn", "WorkingDays" },
                values: new object[] { new TimeSpan(0, 21, 0, 0, 0), "system", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "downtown@curexmind.com", false, new TimeSpan(0, 9, 0, 0, 0), "01022223333", null, null, null, "Saturday,Sunday,Monday,Tuesday,Wednesday,Thursday" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333003"),
                columns: new[] { "ClosingTime", "CreatedById", "CreatedOn", "DeletedById", "DeletedOn", "Email", "IsDeleted", "OpeningTime", "PhoneNumber", "UpdatedById", "UpdatedById1", "UpdatedOn", "WorkingDays" },
                values: new object[] { new TimeSpan(0, 21, 0, 0, 0), "system", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "uptown@curexmind.com", false, new TimeSpan(0, 9, 0, 0, 0), "01033334444", null, null, null, "Saturday,Sunday,Monday,Tuesday,Wednesday,Thursday" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "ClosingTime", "CreatedById", "CreatedOn", "DeletedById", "DeletedOn", "Email", "IsDeleted", "OpeningTime", "PhoneNumber", "UpdatedById", "UpdatedById1", "UpdatedOn", "WorkingDays" },
                values: new object[] { new TimeSpan(0, 22, 0, 0, 0), "system", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "main@curexmind.com", false, new TimeSpan(0, 8, 0, 0, 0), "01011112222", null, null, null, "Saturday,Sunday,Monday,Tuesday,Wednesday,Thursday" });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Certifications", "ConsultationDurationMinutes", "Gender", "LicenseNumber", "Qualifications", "SubSpecialty" },
                values: new object[] { "Board Certified Cardiologist (FACC)", 30, 1, "DOC-LIC-2025-001", "MD in Cardiology, Cairo University", "Interventional Cardiology" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "Address", "BloodType", "City", "Governorate", "MedicalRecordNumber", "Occupation", "PassportNumber" },
                values: new object[] { "15 Tahrir Square, Cairo", 7, "Cairo", "Cairo", "MRN-202509-00001", null, null });

            migrationBuilder.UpdateData(
                table: "Stays",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                columns: new[] { "AdmissionDiagnosis", "AdmittingDoctorId", "BedId", "EstimatedStayDays" },
                values: new object[] { null, null, null, 3 });

            migrationBuilder.CreateIndex(
                name: "IX_Stays_AdmittingDoctorId",
                table: "Stays",
                column: "AdmittingDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Stays_BedId",
                table: "Stays",
                column: "BedId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_MRN",
                table: "Patients",
                column: "MedicalRecordNumber",
                unique: true,
                filter: "[MedicalRecordNumber] IS NOT NULL AND [MedicalRecordNumber] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_NationalId",
                table: "Patients",
                column: "NationalId",
                unique: true,
                filter: "[NationalId] IS NOT NULL AND [NationalId] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_PassportNumber",
                table: "Patients",
                column: "PassportNumber",
                unique: true,
                filter: "[PassportNumber] IS NOT NULL AND [PassportNumber] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorLicenseNumber",
                table: "Doctors",
                column: "LicenseNumber",
                unique: true,
                filter: "[LicenseNumber] IS NOT NULL AND [LicenseNumber] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_Clinics_UpdatedById1",
                table: "Clinics",
                column: "UpdatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ClinicId",
                table: "AspNetUsers",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_AspDrugPreAuths_PatientId_Status",
                table: "AspDrugPreAuths",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_AspDrugPreAuths_PrescriptionId",
                table: "AspDrugPreAuths",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_AspDrugPreAuths_RequestedByDoctorId",
                table: "AspDrugPreAuths",
                column: "RequestedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_AspDrugPreAuths_ReviewedBySpecialistId",
                table: "AspDrugPreAuths",
                column: "ReviewedBySpecialistId");

            migrationBuilder.CreateIndex(
                name: "IX_AspDrugPreAuths_UpdatedById",
                table: "AspDrugPreAuths",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Beds_RoomId_BedNumber",
                table: "Beds",
                columns: new[] { "RoomId", "BedNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Beds_UpdatedById",
                table: "Beds",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BedTransferLogs_FromBedId",
                table: "BedTransferLogs",
                column: "FromBedId");

            migrationBuilder.CreateIndex(
                name: "IX_BedTransferLogs_StayId",
                table: "BedTransferLogs",
                column: "StayId");

            migrationBuilder.CreateIndex(
                name: "IX_BedTransferLogs_ToBedId",
                table: "BedTransferLogs",
                column: "ToBedId");

            migrationBuilder.CreateIndex(
                name: "IX_BedTransferLogs_TransferredByStaffId",
                table: "BedTransferLogs",
                column: "TransferredByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_BedTransferLogs_UpdatedById",
                table: "BedTransferLogs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BillingChargeItems_EmergencyVisitId",
                table: "BillingChargeItems",
                column: "EmergencyVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_BillingChargeItems_EncounterId",
                table: "BillingChargeItems",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_BillingChargeItems_InvoiceId",
                table: "BillingChargeItems",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_BillingChargeItems_PatientId_IsBilled",
                table: "BillingChargeItems",
                columns: new[] { "PatientId", "IsBilled" });

            migrationBuilder.CreateIndex(
                name: "IX_BillingChargeItems_StayId",
                table: "BillingChargeItems",
                column: "StayId");

            migrationBuilder.CreateIndex(
                name: "IX_BillingChargeItems_SurgeryBookingId",
                table: "BillingChargeItems",
                column: "SurgeryBookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BillingChargeItems_UpdatedById",
                table: "BillingChargeItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BiomedicalAssets_AssetTag",
                table: "BiomedicalAssets",
                column: "AssetTag",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BiomedicalAssets_Status",
                table: "BiomedicalAssets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_BiomedicalAssets_UpdatedById",
                table: "BiomedicalAssets",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BiomedicalMaintenanceLogs_BiomedicalAssetId",
                table: "BiomedicalMaintenanceLogs",
                column: "BiomedicalAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_BiomedicalMaintenanceLogs_ServiceDate",
                table: "BiomedicalMaintenanceLogs",
                column: "ServiceDate");

            migrationBuilder.CreateIndex(
                name: "IX_BiomedicalMaintenanceLogs_UpdatedById",
                table: "BiomedicalMaintenanceLogs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BioSpecimenSamples_CheckedOutByUserId",
                table: "BioSpecimenSamples",
                column: "CheckedOutByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BioSpecimenSamples_PatientId",
                table: "BioSpecimenSamples",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_BioSpecimenSamples_SpecimenBarcode",
                table: "BioSpecimenSamples",
                column: "SpecimenBarcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BioSpecimenSamples_Status",
                table: "BioSpecimenSamples",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_BioSpecimenSamples_TrialSubjectId",
                table: "BioSpecimenSamples",
                column: "TrialSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_BioSpecimenSamples_UpdatedById",
                table: "BioSpecimenSamples",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CashDrawerShift_User_Status",
                table: "CashDrawerShifts",
                columns: new[] { "ReceptionistUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_CashDrawerShifts_UpdatedById",
                table: "CashDrawerShifts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ChronicCarePlans_PatientId_Condition",
                table: "ChronicCarePlans",
                columns: new[] { "PatientId", "Condition" });

            migrationBuilder.CreateIndex(
                name: "IX_ChronicCarePlans_PrimaryDoctorId",
                table: "ChronicCarePlans",
                column: "PrimaryDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_ChronicCarePlans_UpdatedById",
                table: "ChronicCarePlans",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalEncounter_Doctor_Date",
                table: "ClinicalEncounters",
                columns: new[] { "DoctorId", "EncounterDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalEncounter_Patient_Date",
                table: "ClinicalEncounters",
                columns: new[] { "PatientId", "EncounterDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalEncounters_AppointmentId",
                table: "ClinicalEncounters",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalEncounters_ClinicId",
                table: "ClinicalEncounters",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalEncounters_SignedOffByDoctorId",
                table: "ClinicalEncounters",
                column: "SignedOffByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalEncounters_UpdatedById",
                table: "ClinicalEncounters",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalHandoverSbars_PatientId_HandoverTime",
                table: "ClinicalHandoverSbars",
                columns: new[] { "PatientId", "HandoverTime" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalHandoverSbars_ReceivingStaffUserId",
                table: "ClinicalHandoverSbars",
                column: "ReceivingStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalHandoverSbars_ReportingStaffUserId",
                table: "ClinicalHandoverSbars",
                column: "ReportingStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalHandoverSbars_UpdatedById",
                table: "ClinicalHandoverSbars",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalProblems_DiagnosingDoctorId",
                table: "ClinicalProblems",
                column: "DiagnosingDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalProblems_Icd10Code",
                table: "ClinicalProblems",
                column: "Icd10Code");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalProblems_PatientId_Status",
                table: "ClinicalProblems",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalProblems_UpdatedById",
                table: "ClinicalProblems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalTrialProtocols_PrincipalInvestigatorDoctorId",
                table: "ClinicalTrialProtocols",
                column: "PrincipalInvestigatorDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalTrialProtocols_ProtocolCode",
                table: "ClinicalTrialProtocols",
                column: "ProtocolCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalTrialProtocols_Status",
                table: "ClinicalTrialProtocols",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalTrialProtocols_UpdatedById",
                table: "ClinicalTrialProtocols",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ControlledSubstanceLogs_DispensingPharmacistId",
                table: "ControlledSubstanceLogs",
                column: "DispensingPharmacistId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlledSubstanceLogs_MedicationCatalogItemId_DispensedAt",
                table: "ControlledSubstanceLogs",
                columns: new[] { "MedicationCatalogItemId", "DispensedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ControlledSubstanceLogs_OrderingDoctorId",
                table: "ControlledSubstanceLogs",
                column: "OrderingDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlledSubstanceLogs_PatientId",
                table: "ControlledSubstanceLogs",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlledSubstanceLogs_PrescriptionId",
                table: "ControlledSubstanceLogs",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlledSubstanceLogs_UpdatedById",
                table: "ControlledSubstanceLogs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ControlledSubstanceLogs_WitnessStaffId",
                table: "ControlledSubstanceLogs",
                column: "WitnessStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectivePreventiveActions_IncidentId",
                table: "CorrectivePreventiveActions",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectivePreventiveActions_IsImplemented",
                table: "CorrectivePreventiveActions",
                column: "IsImplemented");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectivePreventiveActions_UpdatedById",
                table: "CorrectivePreventiveActions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CssdSterilizationCycles_CycleNumber",
                table: "CssdSterilizationCycles",
                column: "CycleNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CssdSterilizationCycles_CycleResult",
                table: "CssdSterilizationCycles",
                column: "CycleResult");

            migrationBuilder.CreateIndex(
                name: "IX_CssdSterilizationCycles_OperatorStaffUserId",
                table: "CssdSterilizationCycles",
                column: "OperatorStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CssdSterilizationCycles_UpdatedById",
                table: "CssdSterilizationCycles",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticOrderItems_DiagnosticOrderId",
                table: "DiagnosticOrderItems",
                column: "DiagnosticOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticOrderItems_UpdatedById",
                table: "DiagnosticOrderItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticOrder_Number",
                table: "DiagnosticOrders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticOrder_Patient_Date",
                table: "DiagnosticOrders",
                columns: new[] { "PatientId", "OrderedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticOrders_DoctorId",
                table: "DiagnosticOrders",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticOrders_EncounterId",
                table: "DiagnosticOrders",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticOrders_UpdatedById",
                table: "DiagnosticOrders",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DischargeSummaries_DischargedByDoctorId",
                table: "DischargeSummaries",
                column: "DischargedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DischargeSummaries_StayId",
                table: "DischargeSummaries",
                column: "StayId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DischargeSummaries_UpdatedById",
                table: "DischargeSummaries",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorLeave_Dates",
                table: "DoctorLeaves",
                columns: new[] { "DoctorId", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_DoctorLeaves_UpdatedById",
                table: "DoctorLeaves",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSchedule_Lookup",
                table: "DoctorSchedules",
                columns: new[] { "DoctorId", "ClinicId", "DayOfWeek" });

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSchedules_ClinicId",
                table: "DoctorSchedules",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSchedules_UpdatedById",
                table: "DoctorSchedules",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyCodeActivations_ActivatedByUserId",
                table: "EmergencyCodeActivations",
                column: "ActivatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyCodeActivations_EmergencyVisitId_ActivatedAt",
                table: "EmergencyCodeActivations",
                columns: new[] { "EmergencyVisitId", "ActivatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyCodeActivations_ResuscitationLeaderDoctorId",
                table: "EmergencyCodeActivations",
                column: "ResuscitationLeaderDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyCodeActivations_UpdatedById",
                table: "EmergencyCodeActivations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyContact_PatientId",
                table: "EmergencyContacts",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyContacts_UpdatedById",
                table: "EmergencyContacts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyStatOrders_DoctorId",
                table: "EmergencyStatOrders",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyStatOrders_EmergencyVisitId_IsExecuted",
                table: "EmergencyStatOrders",
                columns: new[] { "EmergencyVisitId", "IsExecuted" });

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyStatOrders_ExecutedByNurseUserId",
                table: "EmergencyStatOrders",
                column: "ExecutedByNurseUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyStatOrders_UpdatedById",
                table: "EmergencyStatOrders",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyTriageAssessments_EmergencyVisitId_AssessedAt",
                table: "EmergencyTriageAssessments",
                columns: new[] { "EmergencyVisitId", "AssessedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyTriageAssessments_TriageNurseUserId",
                table: "EmergencyTriageAssessments",
                column: "TriageNurseUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyTriageAssessments_UpdatedById",
                table: "EmergencyTriageAssessments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_AssignedDoctorId",
                table: "EmergencyVisits",
                column: "AssignedDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_AssignedNurseUserId",
                table: "EmergencyVisits",
                column: "AssignedNurseUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_CurrentEsiLevel_Status",
                table: "EmergencyVisits",
                columns: new[] { "CurrentEsiLevel", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_EmergencyAccessionNumber",
                table: "EmergencyVisits",
                column: "EmergencyAccessionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_PatientId",
                table: "EmergencyVisits",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_Status_ArrivalTime",
                table: "EmergencyVisits",
                columns: new[] { "Status", "ArrivalTime" });

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_UpdatedById",
                table: "EmergencyVisits",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterAddendums_DoctorId",
                table: "EncounterAddendums",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterAddendums_EncounterId",
                table: "EncounterAddendums",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterAddendums_UpdatedById",
                table: "EncounterAddendums",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterSoapNotes_EncounterId",
                table: "EncounterSoapNotes",
                column: "EncounterId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EncounterSoapNotes_UpdatedById",
                table: "EncounterSoapNotes",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HaiSurveillanceRecords_InfectionControlNurseId",
                table: "HaiSurveillanceRecords",
                column: "InfectionControlNurseId");

            migrationBuilder.CreateIndex(
                name: "IX_HaiSurveillanceRecords_PatientId_InfectionType",
                table: "HaiSurveillanceRecords",
                columns: new[] { "PatientId", "InfectionType" });

            migrationBuilder.CreateIndex(
                name: "IX_HaiSurveillanceRecords_UpdatedById",
                table: "HaiSurveillanceRecords",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentRootCauseAnalyses_IncidentId",
                table: "IncidentRootCauseAnalyses",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentRootCauseAnalyses_InvestigatedByStaffUserId",
                table: "IncidentRootCauseAnalyses",
                column: "InvestigatedByStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentRootCauseAnalyses_UpdatedById",
                table: "IncidentRootCauseAnalyses",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InpatientMarItems_AdministeredByNurseId",
                table: "InpatientMarItems",
                column: "AdministeredByNurseId");

            migrationBuilder.CreateIndex(
                name: "IX_InpatientMarItems_PrescriptionItemId",
                table: "InpatientMarItems",
                column: "PrescriptionItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InpatientMarItems_StayId_ScheduledTime",
                table: "InpatientMarItems",
                columns: new[] { "StayId", "ScheduledTime" });

            migrationBuilder.CreateIndex(
                name: "IX_InpatientMarItems_UpdatedById",
                table: "InpatientMarItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InpatientRoundNotes_NurseStaffId",
                table: "InpatientRoundNotes",
                column: "NurseStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_InpatientRoundNotes_StayId_RecordedAt",
                table: "InpatientRoundNotes",
                columns: new[] { "StayId", "RecordedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_InpatientRoundNotes_UpdatedById",
                table: "InpatientRoundNotes",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCompanies_CompanyName",
                table: "InsuranceCompanies",
                column: "CompanyName");

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCompanies_PayerCode",
                table: "InsuranceCompanies",
                column: "PayerCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCompanies_UpdatedById",
                table: "InsuranceCompanies",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InsurancePlans_InsuranceCompanyId",
                table: "InsurancePlans",
                column: "InsuranceCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_InsurancePlans_UpdatedById",
                table: "InsurancePlans",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_IntraOpLogs_CirculatingNurseId",
                table: "IntraOpLogs",
                column: "CirculatingNurseId");

            migrationBuilder.CreateIndex(
                name: "IX_IntraOpLogs_ScrubNurseId",
                table: "IntraOpLogs",
                column: "ScrubNurseId");

            migrationBuilder.CreateIndex(
                name: "IX_IntraOpLogs_SurgeryBookingId",
                table: "IntraOpLogs",
                column: "SurgeryBookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IntraOpLogs_UpdatedById",
                table: "IntraOpLogs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_Category",
                table: "InventoryItems",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_ItemCode",
                table: "InventoryItems",
                column: "ItemCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_UpdatedById",
                table: "InventoryItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockBatches_ExpiryDate",
                table: "InventoryStockBatches",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockBatches_InventoryItemId",
                table: "InventoryStockBatches",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockBatches_UpdatedById",
                table: "InventoryStockBatches",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockBatches_WarehouseId_InventoryItemId_BatchNumber",
                table: "InventoryStockBatches",
                columns: new[] { "WarehouseId", "InventoryItemId", "BatchNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryWarehouses_Code",
                table: "InventoryWarehouses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryWarehouses_UpdatedById",
                table: "InventoryWarehouses",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LabSpecimens_AccessionNumber",
                table: "LabSpecimens",
                column: "AccessionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabSpecimens_CollectedByStaffId",
                table: "LabSpecimens",
                column: "CollectedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_LabSpecimens_DiagnosticOrderId",
                table: "LabSpecimens",
                column: "DiagnosticOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_LabSpecimens_PatientId_Status",
                table: "LabSpecimens",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_LabSpecimens_ReceivedByStaffId",
                table: "LabSpecimens",
                column: "ReceivedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_LabSpecimens_UpdatedById",
                table: "LabSpecimens",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LabTestParameterResults_DiagnosticOrderItemId",
                table: "LabTestParameterResults",
                column: "DiagnosticOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_LabTestParameterResults_LabSpecimenId_ParameterCode",
                table: "LabTestParameterResults",
                columns: new[] { "LabSpecimenId", "ParameterCode" });

            migrationBuilder.CreateIndex(
                name: "IX_LabTestParameterResults_PerformedByTechId",
                table: "LabTestParameterResults",
                column: "PerformedByTechId");

            migrationBuilder.CreateIndex(
                name: "IX_LabTestParameterResults_UpdatedById",
                table: "LabTestParameterResults",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LabVerificationReports_LabSpecimenId",
                table: "LabVerificationReports",
                column: "LabSpecimenId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabVerificationReports_PanicAcknowledgedByDoctorId",
                table: "LabVerificationReports",
                column: "PanicAcknowledgedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_LabVerificationReports_UpdatedById",
                table: "LabVerificationReports",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LabVerificationReports_VerifiedByDoctorId",
                table: "LabVerificationReports",
                column: "VerifiedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaimItems_MedicalClaimId",
                table: "MedicalClaimItems",
                column: "MedicalClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaimItems_UpdatedById",
                table: "MedicalClaimItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_ClaimNumber",
                table: "MedicalClaims",
                column: "ClaimNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_EmergencyVisitId",
                table: "MedicalClaims",
                column: "EmergencyVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_EncounterId",
                table: "MedicalClaims",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_PatientId",
                table: "MedicalClaims",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_PatientInsurancePolicyId",
                table: "MedicalClaims",
                column: "PatientInsurancePolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_Status_SubmittedAt",
                table: "MedicalClaims",
                columns: new[] { "Status", "SubmittedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalClaims_UpdatedById",
                table: "MedicalClaims",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecordAuditLog_Patient_AccessedAt",
                table: "MedicalRecordAuditLogs",
                columns: new[] { "PatientId", "AccessedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecordAuditLogs_AccessedByUserId",
                table: "MedicalRecordAuditLogs",
                column: "AccessedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecordAuditLogs_UpdatedById",
                table: "MedicalRecordAuditLogs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationCatalogItems_AtcCode",
                table: "MedicationCatalogItems",
                column: "AtcCode");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationCatalogItems_GenericName",
                table: "MedicationCatalogItems",
                column: "GenericName");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationCatalogItems_TradeName",
                table: "MedicationCatalogItems",
                column: "TradeName");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationCatalogItems_UpdatedById",
                table: "MedicationCatalogItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationInventoryBatches_ClinicId",
                table: "MedicationInventoryBatches",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationInventoryBatches_MedicationCatalogItemId_ExpiryDate",
                table: "MedicationInventoryBatches",
                columns: new[] { "MedicationCatalogItemId", "ExpiryDate" });

            migrationBuilder.CreateIndex(
                name: "IX_MedicationInventoryBatches_UpdatedById",
                table: "MedicationInventoryBatches",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OperativeReports_ReportedByDoctorId",
                table: "OperativeReports",
                column: "ReportedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_OperativeReports_SurgeryBookingId",
                table: "OperativeReports",
                column: "SurgeryBookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperativeReports_UpdatedById",
                table: "OperativeReports",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PacuRecords_PacuNurseId",
                table: "PacuRecords",
                column: "PacuNurseId");

            migrationBuilder.CreateIndex(
                name: "IX_PacuRecords_SurgeryBookingId",
                table: "PacuRecords",
                column: "SurgeryBookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PacuRecords_UpdatedById",
                table: "PacuRecords",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAllergies_UpdatedById",
                table: "PatientAllergies",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAllergy_PatientId",
                table: "PatientAllergies",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCdssAlerts_AcknowledgedByDoctorId",
                table: "PatientCdssAlerts",
                column: "AcknowledgedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCdssAlerts_PatientId_IsAcknowledged",
                table: "PatientCdssAlerts",
                columns: new[] { "PatientId", "IsAcknowledged" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientCdssAlerts_RuleType_Severity",
                table: "PatientCdssAlerts",
                columns: new[] { "RuleType", "Severity" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientCdssAlerts_UpdatedById",
                table: "PatientCdssAlerts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCondition_PatientId",
                table: "PatientConditions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientConditions_UpdatedById",
                table: "PatientConditions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDocument_Category",
                table: "PatientDocuments",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDocument_PatientId",
                table: "PatientDocuments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDocuments_UpdatedById",
                table: "PatientDocuments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDocuments_UploadedByUserId",
                table: "PatientDocuments",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDuplicateMatches_CandidatePatientId",
                table: "PatientDuplicateMatches",
                column: "CandidatePatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDuplicateMatches_PrimaryPatientId_CandidatePatientId",
                table: "PatientDuplicateMatches",
                columns: new[] { "PrimaryPatientId", "CandidatePatientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientDuplicateMatches_ResolvedByStaffUserId",
                table: "PatientDuplicateMatches",
                column: "ResolvedByStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDuplicateMatches_Status",
                table: "PatientDuplicateMatches",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDuplicateMatches_UpdatedById",
                table: "PatientDuplicateMatches",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurancePolicies_InsurancePlanId",
                table: "PatientInsurancePolicies",
                column: "InsurancePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurancePolicies_MemberId",
                table: "PatientInsurancePolicies",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurancePolicies_PatientId_IsActive",
                table: "PatientInsurancePolicies",
                columns: new[] { "PatientId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurancePolicies_UpdatedById",
                table: "PatientInsurancePolicies",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMergeAudits_MergedByStaffUserId",
                table: "PatientMergeAudits",
                column: "MergedByStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMergeAudits_SourcePatientId",
                table: "PatientMergeAudits",
                column: "SourcePatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMergeAudits_TargetPatientId",
                table: "PatientMergeAudits",
                column: "TargetPatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMergeAudits_UpdatedById",
                table: "PatientMergeAudits",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientProxyAccesses_PatientId_ProxyUserId_Status",
                table: "PatientProxyAccesses",
                columns: new[] { "PatientId", "ProxyUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientProxyAccesses_ProxyUserId",
                table: "PatientProxyAccesses",
                column: "ProxyUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientProxyAccesses_UpdatedById",
                table: "PatientProxyAccesses",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientQueue_Clinic_Date",
                table: "PatientQueueEntries",
                columns: new[] { "ClinicId", "QueueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientQueue_Doctor_Date_Status",
                table: "PatientQueueEntries",
                columns: new[] { "DoctorId", "QueueDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientQueueEntries_AppointmentId",
                table: "PatientQueueEntries",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientQueueEntries_PatientId",
                table: "PatientQueueEntries",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientQueueEntries_UpdatedById",
                table: "PatientQueueEntries",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientReceipts_CollectedByUserId",
                table: "PatientReceipts",
                column: "CollectedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientReceipts_InvoiceId_PaidAt",
                table: "PatientReceipts",
                columns: new[] { "InvoiceId", "PaidAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientReceipts_PatientId",
                table: "PatientReceipts",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientReceipts_ReceiptNumber",
                table: "PatientReceipts",
                column: "ReceiptNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientReceipts_UpdatedById",
                table: "PatientReceipts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientRiskAlert_Patient_IsActive",
                table: "PatientRiskAlerts",
                columns: new[] { "PatientId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientRiskAlerts_RecordedByStaffId",
                table: "PatientRiskAlerts",
                column: "RecordedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientRiskAlerts_ResolvedByStaffId",
                table: "PatientRiskAlerts",
                column: "ResolvedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientRiskAlerts_UpdatedById",
                table: "PatientRiskAlerts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSafetyIncidents_Category_Severity",
                table: "PatientSafetyIncidents",
                columns: new[] { "Category", "Severity" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientSafetyIncidents_IncidentNumber",
                table: "PatientSafetyIncidents",
                column: "IncidentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientSafetyIncidents_PatientId",
                table: "PatientSafetyIncidents",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSafetyIncidents_ReportedByStaffUserId",
                table: "PatientSafetyIncidents",
                column: "ReportedByStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSafetyIncidents_Status",
                table: "PatientSafetyIncidents",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSafetyIncidents_UpdatedById",
                table: "PatientSafetyIncidents",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PortalSecureMessages_DoctorId",
                table: "PortalSecureMessages",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_PortalSecureMessages_IsRead",
                table: "PortalSecureMessages",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_PortalSecureMessages_PatientId_DoctorId",
                table: "PortalSecureMessages",
                columns: new[] { "PatientId", "DoctorId" });

            migrationBuilder.CreateIndex(
                name: "IX_PortalSecureMessages_SenderUserId",
                table: "PortalSecureMessages",
                column: "SenderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PortalSecureMessages_UpdatedById",
                table: "PortalSecureMessages",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PreOpEvaluations_EvaluatedByDoctorId",
                table: "PreOpEvaluations",
                column: "EvaluatedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_PreOpEvaluations_SurgeryBookingId",
                table: "PreOpEvaluations",
                column: "SurgeryBookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PreOpEvaluations_UpdatedById",
                table: "PreOpEvaluations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseItems_BatchId",
                table: "PrescriptionDispenseItems",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseItems_MedicationCatalogItemId",
                table: "PrescriptionDispenseItems",
                column: "MedicationCatalogItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseItems_PrescriptionDispenseOrderId",
                table: "PrescriptionDispenseItems",
                column: "PrescriptionDispenseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseItems_PrescriptionItemId",
                table: "PrescriptionDispenseItems",
                column: "PrescriptionItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseItems_UpdatedById",
                table: "PrescriptionDispenseItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseOrders_PatientId",
                table: "PrescriptionDispenseOrders",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseOrders_PharmacistUserId",
                table: "PrescriptionDispenseOrders",
                column: "PharmacistUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseOrders_PrescriptionId",
                table: "PrescriptionDispenseOrders",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseOrders_UpdatedById",
                table: "PrescriptionDispenseOrders",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDispenseOrders_WitnessUserId",
                table: "PrescriptionDispenseOrders",
                column: "WitnessUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItems_PrescriptionId",
                table: "PrescriptionItems",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItems_UpdatedById",
                table: "PrescriptionItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Prescription_Number",
                table: "Prescriptions",
                column: "PrescriptionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prescription_Patient_Date",
                table: "Prescriptions",
                columns: new[] { "PatientId", "IssueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_DoctorId",
                table: "Prescriptions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_EncounterId",
                table: "Prescriptions",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_UpdatedById",
                table: "Prescriptions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_InventoryItemId",
                table: "PurchaseOrderItems",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_PurchaseOrderId",
                table: "PurchaseOrderItems",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_UpdatedById",
                table: "PurchaseOrderItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_ApprovedByUserId",
                table: "PurchaseOrders",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_PoNumber",
                table: "PurchaseOrders",
                column: "PoNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_Status",
                table: "PurchaseOrders",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_UpdatedById",
                table: "PurchaseOrders",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_QualityAuditRecords_AuditorStaffUserId",
                table: "QualityAuditRecords",
                column: "AuditorStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityAuditRecords_AuditType_AuditDate",
                table: "QualityAuditRecords",
                columns: new[] { "AuditType", "AuditDate" });

            migrationBuilder.CreateIndex(
                name: "IX_QualityAuditRecords_UpdatedById",
                table: "QualityAuditRecords",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_QueueToken_Clinic_IssuedAt",
                table: "QueueTokens",
                columns: new[] { "ClinicId", "IssuedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_QueueTokens_AppointmentId",
                table: "QueueTokens",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_QueueTokens_DoctorId",
                table: "QueueTokens",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_QueueTokens_PatientId",
                table: "QueueTokens",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_QueueTokens_QueueEntryId",
                table: "QueueTokens",
                column: "QueueEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_QueueTokens_UpdatedById",
                table: "QueueTokens",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyCriticalAlerts_AcknowledgedByDoctorId",
                table: "RadiologyCriticalAlerts",
                column: "AcknowledgedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyCriticalAlerts_RadiologyStudyId",
                table: "RadiologyCriticalAlerts",
                column: "RadiologyStudyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyCriticalAlerts_UpdatedById",
                table: "RadiologyCriticalAlerts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyReportAddenda_AuthoredByRadiologistId",
                table: "RadiologyReportAddenda",
                column: "AuthoredByRadiologistId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyReportAddenda_RadiologyReportId",
                table: "RadiologyReportAddenda",
                column: "RadiologyReportId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyReportAddenda_UpdatedById",
                table: "RadiologyReportAddenda",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyReports_RadiologyStudyId",
                table: "RadiologyReports",
                column: "RadiologyStudyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyReports_ReportedByRadiologistId",
                table: "RadiologyReports",
                column: "ReportedByRadiologistId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyReports_UpdatedById",
                table: "RadiologyReports",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyStudies_AccessionNumber",
                table: "RadiologyStudies",
                column: "AccessionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyStudies_DiagnosticOrderId",
                table: "RadiologyStudies",
                column: "DiagnosticOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyStudies_ModalityType_ScheduledAt",
                table: "RadiologyStudies",
                columns: new[] { "ModalityType", "ScheduledAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyStudies_PatientId_Status",
                table: "RadiologyStudies",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyStudies_PerformedByRadiographerId",
                table: "RadiologyStudies",
                column: "PerformedByRadiographerId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyStudies_RoomId",
                table: "RadiologyStudies",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyStudies_UpdatedById",
                table: "RadiologyStudies",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Clinic_RoomNumber",
                table: "Rooms",
                columns: new[] { "ClinicId", "RoomNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_UpdatedById",
                table: "Rooms",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RpmTelemetryReadings_AcknowledgedByStaffUserId",
                table: "RpmTelemetryReadings",
                column: "AcknowledgedByStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RpmTelemetryReadings_AlertSeverity_IsAcknowledgedByClinician",
                table: "RpmTelemetryReadings",
                columns: new[] { "AlertSeverity", "IsAcknowledgedByClinician" });

            migrationBuilder.CreateIndex(
                name: "IX_RpmTelemetryReadings_PatientId_RecordedAt",
                table: "RpmTelemetryReadings",
                columns: new[] { "PatientId", "RecordedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RpmTelemetryReadings_UpdatedById",
                table: "RpmTelemetryReadings",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovementLedgers_InventoryItemId",
                table: "StockMovementLedgers",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovementLedgers_MovedAt",
                table: "StockMovementLedgers",
                column: "MovedAt");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovementLedgers_PerformedByUserId",
                table: "StockMovementLedgers",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovementLedgers_UpdatedById",
                table: "StockMovementLedgers",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovementLedgers_WarehouseId_InventoryItemId",
                table: "StockMovementLedgers",
                columns: new[] { "WarehouseId", "InventoryItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_SurgeryBookings_AnesthesiologistId",
                table: "SurgeryBookings",
                column: "AnesthesiologistId");

            migrationBuilder.CreateIndex(
                name: "IX_SurgeryBookings_LeadSurgeonId_ScheduledStartTime_ScheduledEndTime",
                table: "SurgeryBookings",
                columns: new[] { "LeadSurgeonId", "ScheduledStartTime", "ScheduledEndTime" });

            migrationBuilder.CreateIndex(
                name: "IX_SurgeryBookings_PatientId",
                table: "SurgeryBookings",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_SurgeryBookings_RoomId_ScheduledStartTime_ScheduledEndTime",
                table: "SurgeryBookings",
                columns: new[] { "RoomId", "ScheduledStartTime", "ScheduledEndTime" });

            migrationBuilder.CreateIndex(
                name: "IX_SurgeryBookings_UpdatedById",
                table: "SurgeryBookings",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalConsumableItems_SurgeryBookingId",
                table: "SurgicalConsumableItems",
                column: "SurgeryBookingId");

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalConsumableItems_UpdatedById",
                table: "SurgicalConsumableItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalSafetyChecklists_SignInNurseId",
                table: "SurgicalSafetyChecklists",
                column: "SignInNurseId");

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalSafetyChecklists_SignOutNurseId",
                table: "SurgicalSafetyChecklists",
                column: "SignOutNurseId");

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalSafetyChecklists_SurgeryBookingId",
                table: "SurgicalSafetyChecklists",
                column: "SurgeryBookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalSafetyChecklists_TimeOutNurseId",
                table: "SurgicalSafetyChecklists",
                column: "TimeOutNurseId");

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalSafetyChecklists_UpdatedById",
                table: "SurgicalSafetyChecklists",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TelemedicineSessions_AppointmentId",
                table: "TelemedicineSessions",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TelemedicineSessions_DoctorId_ScheduledStartTime",
                table: "TelemedicineSessions",
                columns: new[] { "DoctorId", "ScheduledStartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_TelemedicineSessions_PatientId_Status",
                table: "TelemedicineSessions",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_TelemedicineSessions_PrescriptionId",
                table: "TelemedicineSessions",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_TelemedicineSessions_SessionCode",
                table: "TelemedicineSessions",
                column: "SessionCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TelemedicineSessions_UpdatedById",
                table: "TelemedicineSessions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TrialAdverseEvents_IsSeriousAdverseEvent",
                table: "TrialAdverseEvents",
                column: "IsSeriousAdverseEvent");

            migrationBuilder.CreateIndex(
                name: "IX_TrialAdverseEvents_ReportedByStaffUserId",
                table: "TrialAdverseEvents",
                column: "ReportedByStaffUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TrialAdverseEvents_TrialProtocolId",
                table: "TrialAdverseEvents",
                column: "TrialProtocolId");

            migrationBuilder.CreateIndex(
                name: "IX_TrialAdverseEvents_TrialSubjectId",
                table: "TrialAdverseEvents",
                column: "TrialSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TrialAdverseEvents_UpdatedById",
                table: "TrialAdverseEvents",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TrialStudyArms_TrialProtocolId",
                table: "TrialStudyArms",
                column: "TrialProtocolId");

            migrationBuilder.CreateIndex(
                name: "IX_TrialStudyArms_UpdatedById",
                table: "TrialStudyArms",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TrialSubjectEnrollments_PatientId",
                table: "TrialSubjectEnrollments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_TrialSubjectEnrollments_StudyArmId",
                table: "TrialSubjectEnrollments",
                column: "StudyArmId");

            migrationBuilder.CreateIndex(
                name: "IX_TrialSubjectEnrollments_SubjectCode",
                table: "TrialSubjectEnrollments",
                column: "SubjectCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrialSubjectEnrollments_TrialProtocolId_PatientId",
                table: "TrialSubjectEnrollments",
                columns: new[] { "TrialProtocolId", "PatientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrialSubjectEnrollments_UpdatedById",
                table: "TrialSubjectEnrollments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_VitalSigns_PatientId",
                table: "VitalSignsRecords",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_VitalSigns_RecordedAt",
                table: "VitalSignsRecords",
                column: "RecordedAt");

            migrationBuilder.CreateIndex(
                name: "IX_VitalSignsRecords_AppointmentId",
                table: "VitalSignsRecords",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_VitalSignsRecords_RecordedByStaffId",
                table: "VitalSignsRecords",
                column: "RecordedByStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_VitalSignsRecords_UpdatedById",
                table: "VitalSignsRecords",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Clinics_ClinicId",
                table: "AspNetUsers",
                column: "ClinicId",
                principalTable: "Clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clinics_AspNetUsers_UpdatedById1",
                table: "Clinics",
                column: "UpdatedById1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Stays_Beds_BedId",
                table: "Stays",
                column: "BedId",
                principalTable: "Beds",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Stays_Doctors_AdmittingDoctorId",
                table: "Stays",
                column: "AdmittingDoctorId",
                principalTable: "Doctors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Clinics_ClinicId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Clinics_AspNetUsers_UpdatedById1",
                table: "Clinics");

            migrationBuilder.DropForeignKey(
                name: "FK_Stays_Beds_BedId",
                table: "Stays");

            migrationBuilder.DropForeignKey(
                name: "FK_Stays_Doctors_AdmittingDoctorId",
                table: "Stays");

            migrationBuilder.DropTable(
                name: "AspDrugPreAuths");

            migrationBuilder.DropTable(
                name: "BedTransferLogs");

            migrationBuilder.DropTable(
                name: "BillingChargeItems");

            migrationBuilder.DropTable(
                name: "BiomedicalMaintenanceLogs");

            migrationBuilder.DropTable(
                name: "BioSpecimenSamples");

            migrationBuilder.DropTable(
                name: "CashDrawerShifts");

            migrationBuilder.DropTable(
                name: "ChronicCarePlans");

            migrationBuilder.DropTable(
                name: "ClinicalHandoverSbars");

            migrationBuilder.DropTable(
                name: "ClinicalProblems");

            migrationBuilder.DropTable(
                name: "ControlledSubstanceLogs");

            migrationBuilder.DropTable(
                name: "CorrectivePreventiveActions");

            migrationBuilder.DropTable(
                name: "CssdSterilizationCycles");

            migrationBuilder.DropTable(
                name: "DischargeSummaries");

            migrationBuilder.DropTable(
                name: "DoctorLeaves");

            migrationBuilder.DropTable(
                name: "DoctorSchedules");

            migrationBuilder.DropTable(
                name: "EmergencyCodeActivations");

            migrationBuilder.DropTable(
                name: "EmergencyContacts");

            migrationBuilder.DropTable(
                name: "EmergencyStatOrders");

            migrationBuilder.DropTable(
                name: "EmergencyTriageAssessments");

            migrationBuilder.DropTable(
                name: "EncounterAddendums");

            migrationBuilder.DropTable(
                name: "EncounterSoapNotes");

            migrationBuilder.DropTable(
                name: "HaiSurveillanceRecords");

            migrationBuilder.DropTable(
                name: "IncidentRootCauseAnalyses");

            migrationBuilder.DropTable(
                name: "InpatientMarItems");

            migrationBuilder.DropTable(
                name: "InpatientRoundNotes");

            migrationBuilder.DropTable(
                name: "IntraOpLogs");

            migrationBuilder.DropTable(
                name: "InventoryStockBatches");

            migrationBuilder.DropTable(
                name: "LabTestParameterResults");

            migrationBuilder.DropTable(
                name: "LabVerificationReports");

            migrationBuilder.DropTable(
                name: "MedicalClaimItems");

            migrationBuilder.DropTable(
                name: "MedicalRecordAuditLogs");

            migrationBuilder.DropTable(
                name: "OperativeReports");

            migrationBuilder.DropTable(
                name: "PacuRecords");

            migrationBuilder.DropTable(
                name: "PatientAllergies");

            migrationBuilder.DropTable(
                name: "PatientCdssAlerts");

            migrationBuilder.DropTable(
                name: "PatientConditions");

            migrationBuilder.DropTable(
                name: "PatientDocuments");

            migrationBuilder.DropTable(
                name: "PatientDuplicateMatches");

            migrationBuilder.DropTable(
                name: "PatientMergeAudits");

            migrationBuilder.DropTable(
                name: "PatientProxyAccesses");

            migrationBuilder.DropTable(
                name: "PatientReceipts");

            migrationBuilder.DropTable(
                name: "PatientRiskAlerts");

            migrationBuilder.DropTable(
                name: "PortalSecureMessages");

            migrationBuilder.DropTable(
                name: "PreOpEvaluations");

            migrationBuilder.DropTable(
                name: "PrescriptionDispenseItems");

            migrationBuilder.DropTable(
                name: "PurchaseOrderItems");

            migrationBuilder.DropTable(
                name: "QualityAuditRecords");

            migrationBuilder.DropTable(
                name: "QueueTokens");

            migrationBuilder.DropTable(
                name: "RadiologyCriticalAlerts");

            migrationBuilder.DropTable(
                name: "RadiologyReportAddenda");

            migrationBuilder.DropTable(
                name: "RpmTelemetryReadings");

            migrationBuilder.DropTable(
                name: "StockMovementLedgers");

            migrationBuilder.DropTable(
                name: "SurgicalConsumableItems");

            migrationBuilder.DropTable(
                name: "SurgicalSafetyChecklists");

            migrationBuilder.DropTable(
                name: "TelemedicineSessions");

            migrationBuilder.DropTable(
                name: "TrialAdverseEvents");

            migrationBuilder.DropTable(
                name: "VitalSignsRecords");

            migrationBuilder.DropTable(
                name: "Beds");

            migrationBuilder.DropTable(
                name: "BiomedicalAssets");

            migrationBuilder.DropTable(
                name: "PatientSafetyIncidents");

            migrationBuilder.DropTable(
                name: "DiagnosticOrderItems");

            migrationBuilder.DropTable(
                name: "LabSpecimens");

            migrationBuilder.DropTable(
                name: "MedicalClaims");

            migrationBuilder.DropTable(
                name: "MedicationInventoryBatches");

            migrationBuilder.DropTable(
                name: "PrescriptionDispenseOrders");

            migrationBuilder.DropTable(
                name: "PrescriptionItems");

            migrationBuilder.DropTable(
                name: "PurchaseOrders");

            migrationBuilder.DropTable(
                name: "PatientQueueEntries");

            migrationBuilder.DropTable(
                name: "RadiologyReports");

            migrationBuilder.DropTable(
                name: "InventoryItems");

            migrationBuilder.DropTable(
                name: "InventoryWarehouses");

            migrationBuilder.DropTable(
                name: "SurgeryBookings");

            migrationBuilder.DropTable(
                name: "TrialSubjectEnrollments");

            migrationBuilder.DropTable(
                name: "EmergencyVisits");

            migrationBuilder.DropTable(
                name: "PatientInsurancePolicies");

            migrationBuilder.DropTable(
                name: "MedicationCatalogItems");

            migrationBuilder.DropTable(
                name: "Prescriptions");

            migrationBuilder.DropTable(
                name: "RadiologyStudies");

            migrationBuilder.DropTable(
                name: "TrialStudyArms");

            migrationBuilder.DropTable(
                name: "InsurancePlans");

            migrationBuilder.DropTable(
                name: "DiagnosticOrders");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "ClinicalTrialProtocols");

            migrationBuilder.DropTable(
                name: "InsuranceCompanies");

            migrationBuilder.DropTable(
                name: "ClinicalEncounters");

            migrationBuilder.DropIndex(
                name: "IX_Stays_AdmittingDoctorId",
                table: "Stays");

            migrationBuilder.DropIndex(
                name: "IX_Stays_BedId",
                table: "Stays");

            migrationBuilder.DropIndex(
                name: "IX_Patient_MRN",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Patient_NationalId",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Patient_PassportNumber",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_DoctorLicenseNumber",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Clinics_UpdatedById1",
                table: "Clinics");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_ClinicId",
                table: "AspNetUsers");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "A1B2C3D4-E5F6-47A8-B9C0-9D0E1F2A3B4C");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "A2B3C4D5-E6F7-48A9-9B0C-1D2E3F4A5B6C");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "A3B4C5D6-E7F8-49A0-B1C2-3D4E5F6A7B8C");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "C5D6E7F8-A9B0-41C2-8D3E-4F5A6B7C8D9E");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "C6D7E8F9-A0B1-42C3-D4E5-5F6A7B8C9D0E");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "E1F2A3B4-C5D6-47E8-89F0-1A2B3C4D5E6F");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "E9F0A1B2-C3D4-45E6-F7A8-7B8C9D0E1F2A");

            migrationBuilder.DropColumn(
                name: "AdmissionDiagnosis",
                table: "Stays");

            migrationBuilder.DropColumn(
                name: "AdmittingDoctorId",
                table: "Stays");

            migrationBuilder.DropColumn(
                name: "BedId",
                table: "Stays");

            migrationBuilder.DropColumn(
                name: "EstimatedStayDays",
                table: "Stays");

            migrationBuilder.DropColumn(
                name: "BloodType",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Governorate",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "MedicalRecordNumber",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Occupation",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "PassportNumber",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Certifications",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "ConsultationDurationMinutes",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "LicenseNumber",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Qualifications",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "SubSpecialty",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "ClosingTime",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "DeletedById",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "DeletedOn",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "OpeningTime",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "UpdatedById1",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "WorkingDays",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "ClinicId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AspNetRoles");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Patients",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NationalId",
                table: "Patients",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(14)",
                oldMaxLength: 14,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Patients",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Doctors",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Clinics",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Clinics",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDefault",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            // Clinics already exist in database
            /*
            migrationBuilder.InsertData(
                table: "Clinics",
                columns: new[] { "Id", "CreatedDate", "Description", "IsActive", "Location", "Name" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333004"), new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eastside clinic for dermatology and orthopedics.", true, "321 Eastside Blvd, Cityville", "Eastside Clinic" },
                    { new Guid("33333333-3333-3333-3333-333333333005"), new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "West End clinic offering gynecology and ENT services.", true, "654 West End St, Cityville", "West End Clinic" },
                    { new Guid("33333333-3333-3333-3333-333333333006"), new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Riverside clinic focusing on ophthalmology and psychiatry.", true, "987 Riverside Dr, Cityville", "Riverside Clinic" },
                    { new Guid("33333333-3333-3333-3333-333333333007"), new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Greenfield clinic offering comprehensive medical care.", true, "159 Greenfield Ln, Cityville", "Greenfield Clinic" }
                });
            */

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "Address",
                value: "d");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_NationalId",
                table: "Patients",
                column: "NationalId",
                unique: true);
        }
    }
}
