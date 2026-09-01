using CurexMind.API.Abstractions;
using Microsoft.AspNetCore.Http;

namespace CurexMind.API.Errors
{
    public static class ClinicErrors
    {
        public static readonly Error NotFound = new(
            "Clinic.NotFound",
            "The specified clinic branch was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error DuplicateName = new(
            "Clinic.DuplicateName",
            "A clinic branch with this name already exists.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error CannotDeleteBranchWithActiveDoctors = new(
            "Clinic.HasActiveDoctors",
            "Cannot delete clinic branch that still has assigned doctors or staff members.",
            StatusCodes.Status400BadRequest
        );
    }
}
