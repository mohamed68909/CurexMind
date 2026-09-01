using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class ReceptionistErrors
    {
        public static readonly Error ActiveShiftExists =
            new("CashDrawerShift.ActiveExists", "You already have an open shift. Please close it before opening a new one.");

        public static readonly Error NoActiveShift =
            new("CashDrawerShift.NoneActive", "No open shift found for the current receptionist. Please open a shift first.");

        public static readonly Error ShiftNotFound =
            new("CashDrawerShift.NotFound", "The requested shift record was not found.");

        public static readonly Error ShiftAlreadyClosed =
            new("CashDrawerShift.AlreadyClosed", "The shift has already been closed.");

        public static readonly Error AppointmentNotFound =
            new("Reception.AppointmentNotFound", "The specified appointment was not found.");

        public static readonly Error AppointmentAlreadyCheckedIn =
            new("Reception.AlreadyCheckedIn", "This appointment is already checked in.");

        public static readonly Error InvoiceNotFound =
            new("Reception.InvoiceNotFound", "The specified invoice was not found.");

        public static readonly Error InvoiceAlreadyPaid =
            new("Reception.InvoiceAlreadyPaid", "The invoice has already been fully paid.");

        public static readonly Error PaymentExceedsRemaining =
            new("Reception.PaymentExceedsRemaining", "The payment amount exceeds the remaining invoice balance.");
    }
}
