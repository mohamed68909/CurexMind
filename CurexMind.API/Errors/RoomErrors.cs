using CurexMind.API.Abstractions;
using Microsoft.AspNetCore.Http;

namespace CurexMind.API.Errors
{
    public static class RoomErrors
    {
        public static readonly Error NotFound = new(
            "Room.NotFound",
            "The specified room was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error DuplicateNumberInClinic = new(
            "Room.DuplicateRoomNumber",
            "A room with this room number already exists in the clinic branch.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error ClinicNotFound = new(
            "Room.ClinicNotFound",
            "The assigned clinic branch was not found.",
            StatusCodes.Status404NotFound
        );
    }
}
