using CurexMind.API.Abstractions;
using Microsoft.AspNetCore.Http;

namespace CurexMind.API.Errors
{
    public static class StaffErrors
    {
        public static readonly Error NotFound = new(
            "Staff.NotFound",
            "The specified staff member was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error InvalidRole = new(
            "Staff.InvalidRole",
            "The specified role is invalid for staff members.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error DuplicateEmail = new(
            "Staff.DuplicateEmail",
            "A staff member with this email already exists.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error DuplicatePhoneNumber = new(
            "Staff.DuplicatePhoneNumber",
            "A staff member with this phone number already exists.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error ClinicNotFound = new(
            "Staff.ClinicNotFound",
            "The assigned clinic branch was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error CannotDeactivateSelf = new(
            "Staff.CannotDeactivateSelf",
            "You cannot deactivate your own account.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error AdminPrivilegeRequired = new(
            "Staff.AdminPrivilegeRequired",
            "Only administrators can create, assign, or modify Admin accounts.",
            StatusCodes.Status403Forbidden
        );
    }
}
